using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Notifications;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.Notifications.TypeCodeData;
using EM.BusinessLogic.TokenStore;
using EM.BusinessLogic.TokenStore.Enums;
using EM.Entities.Helpers;
using EM.Entities.Notifications;
using EM.Entities.PartnerIntegration;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Z.EntityFramework.Plus;

namespace EM.Entities.Repositories
{
    public class NotificationRepository : SessionInfoRepository, INotificationRepository
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IEquityHolderRepository _equityHolderRepository;
        private readonly IFeatureRepository _featureRepository;
        private readonly IPartnerIntegrationRepository _partnerIntegrationRepository;
        private readonly ISendgrid _sendgrid;
        private readonly ITokenStoreRepository _tokenStore;
        private readonly IBrokerRepository _brokerRepository;
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public NotificationRepository(IOracleContext databaseContext, ISendgrid sendgrid, ITokenStoreRepository tokenStore,
            IEquityHolderRepository equityHolderRepository, ICompanyRepository companyRepository, IFeatureRepository featureRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository, IBrokerRepository brokerRepository)
            : base(databaseContext)
        {
            _companyRepository = companyRepository;
            _equityHolderRepository = equityHolderRepository;
            _featureRepository = featureRepository;
            _partnerIntegrationRepository = partnerIntegrationRepository;
            _sendgrid = sendgrid;
            _tokenStore = tokenStore;
            _brokerRepository = brokerRepository;
        }

        public ISaveResult QueueNotifications(List<int> equityHolderIds, int typeTemplateId, bool isManual, DateTime? sendAfter)
        {
            var result = new SaveResult();
            try
            {
                List<int> queueIds = new List<int>();
                foreach (int equityHolderId in equityHolderIds)
                {
                    int queueId = QueueNewNotification(typeTemplateId, equityHolderId, NotificationQueueState.Queued, null, isManual, sendAfter);
                    queueIds.Add(queueId);
                }

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                log.Error("Unable to queue notifications", ex);
                result.AddError("Unable to queue notifications");
            }
            return result;
        }

        public ISaveResult QuickSendNotification(int equityHolderId, int typeTemplateId, bool isManual, DateTime? sendAfter)
        {
            var result = new SaveResult();
            int queueId = QueueNewNotification(typeTemplateId, equityHolderId, NotificationQueueState.Immediate, null, isManual, sendAfter);
            result.RecordsChanged = context.SaveChanges();

            ProcessNotificationQueueItemsAsync(new List<int> { queueId }).Wait();

            return result;
        }

        private EmailTemplate MapEmailTemplate(NOTIFICATION_TEMPLATE entity)
        {
            var emailTemplate = new EmailTemplate();
            if (entity != null)
            {
                emailTemplate.SubjectTemplate = entity.SUBJECT;
                emailTemplate.BodyTemplate = entity.BODY;
            }
            return emailTemplate;
        }

        #region Render Email Templates
        private RenderedEmail RenderEmailTemplate(EmailTemplate emailTemplate, Dictionary<string, string> replacementDictionary)
        {
            string emailSubject = ProcessTemplate(emailTemplate.SubjectTemplate, replacementDictionary);
            string emailBody = ProcessTemplate(emailTemplate.BodyTemplate, replacementDictionary);

            RenderedEmail renderedEmail = new RenderedEmail()
            {
                Subject = emailSubject,
                Body = emailBody
            };
            return renderedEmail;
        }

        private string ProcessTemplate(string template, Dictionary<string, string> data)
        {
            return Regex.Replace(template, "\\[\\[(.*?)\\]\\]", (match) =>
            {
                if (match.Groups.Count >= 1)
                {
                    var placeholder = match.Groups[1].Value;
                    if (string.IsNullOrWhiteSpace(placeholder))
                    {
                        log.Warn("Placeholder is null or white space.");
                    }
                    else
                    {
                        string key = placeholder.Trim();
                        string defaultValue = null;
                        if (placeholder.Contains("|"))
                        {
                            var indexOfPipe = placeholder.IndexOf('|');
                            key = indexOfPipe > 0 ? placeholder.Substring(0, indexOfPipe) : string.Empty;
                            defaultValue = indexOfPipe < (placeholder.Length - 1) ? placeholder.Substring(indexOfPipe + 1).Trim() : string.Empty;
                        }
                        if (string.IsNullOrWhiteSpace(key) || !data.ContainsKey(key))
                        {
                            log.WarnFormat("Placeholder key not found (Key: {0}).", key ?? "null");
                        }
                        else
                        {
                            var value = data[key];
                            if (string.IsNullOrWhiteSpace(value))
                            {
                                log.InfoFormat("Value found for placeholder is null or white space (Key: {0}).", key ?? "null");
                            }
                            else
                            {
                                return value;
                            }
                        }
                        if (defaultValue != null)
                        {
                            log.InfoFormat("Default value used for placeholder replacement (Key: {0}, Default: {1}).", key ?? "null", defaultValue);
                            return defaultValue;
                        }
                    }
                }
                return match.Value;
            });
        }

        private List<string> GetAllPlaceHolders(EmailTemplate emailTemplate)
        {
            var list = Regex.Matches(emailTemplate.SubjectTemplate + emailTemplate.BodyTemplate, "\\[\\[(.*?)\\]\\]")
                .Cast<Match>().Select(m => m.Groups[1].Value).Distinct().ToList();
            return list;
        }
        #endregion

        private int QueueNewNotification(int typeTemplateId, int equityHolderId, NotificationQueueState queueState, NotificationTrackingState? trackingState, bool isManual, DateTime? sendAfter)
        {
            var queuestatus = context.NOTIFICATION_QUEUE_STATES.FirstOrDefault(x => x.QUEUESTATECODE == queueState.ToString());

            var entity = new NOTIFICATION_QUEUE();
            entity.QUEUEID = context.Database.SqlQuery<decimal>("SELECT SEQ_NOTIFICATION_QUEUEID.NEXTVAL FROM DUAL").FirstOrDefault().ToInt();
            entity.TYPETEMPLATEID = typeTemplateId;
            entity.EQUITYHOLDERID = equityHolderId;
            entity.QUEUESTATEID = queuestatus.QUEUESTATEID;
            entity.QUEUETIMESTAMP = DateTime.Now;
            entity.LASTMODDATETIME = DateTime.Now;
            if (isManual == true)
            {
                entity.MANUAL = "Y";
                entity.SENDAFTER = DateTime.Now;
            }
            else
            {
                entity.MANUAL = "N";
                entity.SENDAFTER = sendAfter;
            }
            context.NOTIFICATION_QUEUE.Add(entity);
            return entity.QUEUEID.ToInt();
        }

        private void AddReplacementDictionaryValuesForEquityHolder(Dictionary<string, string> dictionary, int equityHolderId, int companyId)
        {
            if (dictionary == null)
            {
                dictionary = new Dictionary<string, string>();
            }
            try
            {
                var equityHolder = _equityHolderRepository.FindById(equityHolderId, companyId, DateTime.Today);
                dictionary.Add(nameof(equityHolder.DateOfBirth), (equityHolder != null && equityHolder.DateOfBirth.HasValue) ? equityHolder.DateOfBirth.Value.ToString("d") : string.Empty);
                dictionary.Add(nameof(equityHolder.EmailAddress), equityHolder?.EmailAddress ?? string.Empty);
                dictionary.Add(nameof(equityHolder.EquityHolderCode), equityHolder?.EquityHolderCode ?? string.Empty);
                dictionary.Add(nameof(equityHolder.FirstName), equityHolder?.FirstName ?? string.Empty);
                dictionary.Add(nameof(equityHolder.LastName), equityHolder?.LastName ?? string.Empty);
                dictionary.Add(nameof(equityHolder.MiddleName), equityHolder?.MiddleName ?? string.Empty);
                dictionary.Add(nameof(equityHolder.NickName), equityHolder?.NickName ?? string.Empty);
                dictionary.Add(nameof(equityHolder.OwnerName), equityHolder?.OwnerName ?? string.Empty);
                dictionary.Add(nameof(equityHolder.RetirementEligibilityDate), (equityHolder != null && equityHolder.RetirementEligibilityDate.HasValue) ? equityHolder.RetirementEligibilityDate.Value.ToString("d") : string.Empty);
                dictionary.Add(nameof(equityHolder.ResidentialAddress.AddressLine1), equityHolder?.ResidentialAddress?.AddressLine1 ?? string.Empty);
                dictionary.Add(nameof(equityHolder.ResidentialAddress.AddressLine2), equityHolder?.ResidentialAddress?.AddressLine2 ?? string.Empty);
                dictionary.Add(nameof(equityHolder.ResidentialAddress.AddressLine3), equityHolder?.ResidentialAddress?.AddressLine3 ?? string.Empty);
                dictionary.Add(nameof(equityHolder.ResidentialAddress.AddressLine4), equityHolder?.ResidentialAddress?.AddressLine4 ?? string.Empty);
                dictionary.Add(nameof(equityHolder.ResidentialAddress.City), equityHolder?.ResidentialAddress?.City ?? string.Empty);
                dictionary.Add(nameof(equityHolder.ResidentialAddress.Country), equityHolder?.ResidentialAddress?.Country ?? string.Empty);
                dictionary.Add(nameof(equityHolder.ResidentialAddress.District), equityHolder?.ResidentialAddress?.District ?? string.Empty);
                dictionary.Add(nameof(equityHolder.ResidentialAddress.Fax), equityHolder?.ResidentialAddress?.Fax ?? string.Empty);
                dictionary.Add(nameof(equityHolder.ResidentialAddress.Phone), equityHolder?.ResidentialAddress?.Phone ?? string.Empty);
                dictionary.Add(nameof(equityHolder.ResidentialAddress.PostalCode), equityHolder?.ResidentialAddress?.PostalCode ?? string.Empty);
                dictionary.Add(nameof(equityHolder.ResidentialAddress.State), equityHolder?.ResidentialAddress?.State ?? string.Empty);
                string key;
                string value;
                for (int i = 1; i <= 12; i++)
                {
                    key = "UserCode" + i.ToString();
                    value = null;
                    if (equityHolder != null && equityHolder.EquityHolderBrokerData != null && equityHolder.EquityHolderBrokerData.UserCodes != null)
                    {
                        value = equityHolder.EquityHolderBrokerData.UserCodes.FirstOrDefault(x => x.ObjectKey.Equals(key, StringComparison.InvariantCultureIgnoreCase))?.ValueFromCode;
                    }
                    dictionary.Add(key, value ?? string.Empty);
                }
            }
            catch (Exception ex)
            {
                log.Error("Unable to get participant info", ex);
            }
        }

        private void AddReplacementDictionaryValuesForCompany(Dictionary<string, string> dictionary, int companyId)
        {
            if (dictionary == null)
            {
                dictionary = new Dictionary<string, string>();
            }
            try
            {
                var company = _companyRepository.GetCompanyById(companyId);
                dictionary.Add(nameof(company.CompanyName), company?.CompanyName ?? string.Empty);
                dictionary.Add(nameof(company.CUSIP), company?.CUSIP ?? string.Empty);
                dictionary.Add(nameof(company.FixSettings.FixTickerSymbol), company?.FixSettings?.FixTickerSymbol ?? string.Empty);
            }
            catch (Exception ex)
            {
                log.Error("Unable to get company info", ex);
            }
        }

        private void AddReplacementDictionaryValuesForPartner(List<string> placeHolders, Dictionary<string, string> dictionary, Dictionary<string, string> partnerDictionary)
        {
            if (dictionary == null)
            {
                dictionary = new Dictionary<string, string>();
            }
            try
            {
                if (partnerDictionary != null && partnerDictionary.Any())
                {
                    string[] split;
                    string partnerKey;
                    string key;
                    foreach (var partnerPlaceholder in placeHolders.Where(x => x.StartsWith("Partner:")))
                    {
                        split = partnerPlaceholder.Split(new char[] { ':', '|' }, StringSplitOptions.RemoveEmptyEntries);
                        if ((split != null) && (split.Length >= 2))
                        {
                            key = $"{split[0]}:{split[1]}";
                            partnerKey = split[1].Trim();
                            if (!dictionary.ContainsKey(key))
                            {
                                if (partnerDictionary.ContainsKey(partnerKey))
                                {
                                    dictionary.Add(key, partnerDictionary[partnerKey]);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Unable to get partner info", ex);
            }
        }

        private void AddReplacementDictionaryValuesForHexTokens(List<string> placeHolders, Dictionary<string, string> dictionary, int queueId, DateTime expiration, int maxAttempts)
        {
            if (dictionary == null)
            {
                dictionary = new Dictionary<string, string>();
            }
            try
            {
                int length;
                string key;
                var tokens = new Dictionary<int, string>();
                foreach (var hexToken in placeHolders.Where(x => x.StartsWith("HexToken:")))
                {
                    var split = hexToken.Split(new char[] { ':', '|' });
                    if ((split != null) && (split.Length >= 2) && int.TryParse(split[1].Trim(), out length))
                    {
                        key = $"{split[0]}:{split[1]}";
                        if (!dictionary.ContainsKey(key))
                        {
                            if (!tokens.ContainsKey(length))
                            {
                                tokens.Add(length, GenerateHexToken(queueId, length, expiration, maxAttempts));
                            }
                            dictionary.Add(key, tokens[length]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Unable to get HEX token info", ex);
            }
        }

        private void AddReplacementDictionaryValuesForDigitTokens(List<string> placeHolders, Dictionary<string, string> dictionary, int queueId, DateTime expiration, int maxAttempts)
        {
            if (dictionary == null)
            {
                dictionary = new Dictionary<string, string>();
            }
            try
            {
                int length;
                string key;
                var tokens = new Dictionary<int, string>();
                foreach (var hexToken in placeHolders.Where(x => x.StartsWith("DigitToken:")))
                {
                    var split = hexToken.Split(new char[] { ':', '|' });
                    if ((split != null) && (split.Length >= 2) && int.TryParse(split[1].Trim(), out length))
                    {
                        key = $"{split[0]}:{split[1]}";
                        if (!dictionary.ContainsKey(key))
                        {
                            if (!tokens.ContainsKey(length))
                            {
                                tokens.Add(length, GenerateDigitToken(queueId, length, expiration, maxAttempts));
                            }
                            dictionary.Add(key, tokens[length]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Unable to get digit token info", ex);
            }
        }

        public Dictionary<string, string> GetCertentTrackingIdForOutboundEmail(int queueId)
        {
            string guid = Guid.NewGuid().ToString();

            NOTIFICATION_QUEUE entity = context.NOTIFICATION_QUEUE.FirstOrDefault(n => n.QUEUEID == queueId);

            entity.NOTIFICATIONID = guid;
            entity.LASTMODDATETIME = DateTime.Now;
            context.SaveChanges();

            return new Dictionary<string, string>()
            {
                { "certentNotificationId", guid }
            };
        }

        private async Task ProcessNotificationQueueItemsAsync(List<int> queueIds)
        {
            IEnumerable<Task> tasks = queueIds.Select(q => ProcessNotificationQueueItemAsync(q));
            await Task.WhenAll(tasks);
        }

        public async Task ProcessNotificationQueueItemAsync(int queueId)
        {
            try
            {
                //Retrieve schema properties
                string sendgridSandboxMode = context.EMS_SCHEMA_PROPERTIES.FirstOrDefault(a => a.NAME.ToUpper() == "SENDGRID_SANDBOXMODE")?.VALUE;
                string sendgridApiKey = context.EMS_SCHEMA_PROPERTIES.FirstOrDefault(a => a.NAME.ToUpper() == "SENDGRID_APIKEY")?.VALUE;

                if (string.IsNullOrWhiteSpace(sendgridApiKey))
                {
                    log.Error("Schema properties not configured right for processing queue item");
                }

                //setup translator
                var translator = new NotificationEnumTranslator();
                string notificationQueueStateReadyString = translator.TranslateNotificationQueueState(NotificationQueueState.Ready).ToUpper();
                string notificationQueueStateImmediateString = translator.TranslateNotificationQueueState(NotificationQueueState.Immediate).ToUpper();

                //Need this for double checking reentrance before processing the item
                decimal notificationQueueStateIdReady = context.NOTIFICATION_QUEUE_STATES.Where(n => n.QUEUESTATECODE.ToUpper() == notificationQueueStateReadyString).FirstOrDefault().QUEUESTATEID;
                decimal notificationQueueStateIdImmediate = context.NOTIFICATION_QUEUE_STATES.Where(n => n.QUEUESTATECODE.ToUpper() == notificationQueueStateImmediateString).FirstOrDefault().QUEUESTATEID;

                var entity = context.NOTIFICATION_QUEUE
                    .Include(n => n.EMS_EQUITYHOLDER)
                    .Include(n => n.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE)
                    .FirstOrDefault(n => n.QUEUEID == queueId);

                if (entity != null
                    && entity.EMS_EQUITYHOLDER != null
                    && !string.IsNullOrWhiteSpace(entity.EMS_EQUITYHOLDER.EMAILADDRESS)
                    && entity.NOTIFICATION_TYPE_TEMPLATE != null
                    && entity.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE != null
                    && entity.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE != null
                    && entity.EMS_EQUITYHOLDER.COMPANYID.HasValue
                    && (entity.QUEUESTATEID == notificationQueueStateIdReady || entity.QUEUESTATEID == notificationQueueStateIdImmediate))
                {
                    var companyId = entity.EMS_EQUITYHOLDER.COMPANYID.Value.ToInt();
                    int? partnerId;
                    if (IsFeatureEnabled(entity.TYPETEMPLATEID, entity.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE?.NOTIFICATION_GROUP?.FEATUREID, companyId, out partnerId))
                    {
                        if (partnerId.HasValue)
                        {
                            var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(partnerId.Value);
                            var emailSenderBccAddress = partnerDictionary.TryGetValue("OB_NotifBccEmail", out string bcc) ? bcc : null;
                            if (!string.IsNullOrWhiteSpace(emailSenderBccAddress))
                            {
                                var emailValidator = new EmailAddressAttribute();
                                if (!emailValidator.IsValid(emailSenderBccAddress))
                                {
                                    log.Warn($"Notification BCC email address is not valid and will be omitted (Queue ID: {queueId}).");
                                    emailSenderBccAddress = null;
                                }
                            }
                            var emailSenderFromAddress = partnerDictionary.TryGetValue("OB_NotifSenderEmail", out string email) ? email : null;
                            var emailSenderDisplayName = partnerDictionary.TryGetValue("OB_NotifSenderName", out string name) ? name : null;
                            var digitTokenTtl = partnerDictionary.TryGetValue("OB_NotifTokenDigitTtlMinutes", out string digitTtlString) ? (int.TryParse(digitTtlString, out int digitTtl) ? digitTtl : 10) : 10;
                            var hexTokenTtl = partnerDictionary.TryGetValue("OB_NotifTokenHexTtlDays", out string hexTtlString) ? (int.TryParse(hexTtlString, out int hexTtl) ? hexTtl : 30) : 30;

                            var equityHolderId = entity.EQUITYHOLDERID.ToInt();
                            EmailTemplate emailTemplate = MapEmailTemplate(entity.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE);

                            Dictionary<string, string> replacementDictionary = new Dictionary<string, string>();
                            AddReplacementDictionaryValuesForCompany(replacementDictionary, companyId);
                            AddReplacementDictionaryValuesForEquityHolder(replacementDictionary, equityHolderId, companyId);
                            var placeHolders = GetAllPlaceHolders(emailTemplate);
                            AddReplacementDictionaryValuesForPartner(placeHolders, replacementDictionary, partnerDictionary);
                            AddReplacementDictionaryValuesForHexTokens(placeHolders, replacementDictionary, queueId, DateTime.Today.AddDays(hexTokenTtl), 3);
                            AddReplacementDictionaryValuesForDigitTokens(placeHolders, replacementDictionary, queueId, DateTime.Now.AddMinutes(digitTokenTtl), 3);

                            RenderedEmail renderedEmail = RenderEmailTemplate(emailTemplate, replacementDictionary);

                            Dictionary<string, string> certentIdentifierDictionary = GetCertentTrackingIdForOutboundEmail(queueId);

                            bool result = await _sendgrid.SendEmail(entity.EMS_EQUITYHOLDER.EMAILADDRESS, renderedEmail, certentIdentifierDictionary, sendgridApiKey, emailSenderFromAddress, emailSenderDisplayName, emailSenderBccAddress);

                            if (string.IsNullOrWhiteSpace(sendgridSandboxMode) || sendgridSandboxMode.ToUpper() == "ON")
                            {
                                //DEVNOTE: Adding the email details to log if sandbox mode is set to true. No reference to EM.Entites in EM.Business Logic
                                //This beats the seperation of concerns but limited due to existing design.
                                LogSandBoxEmail(entity.EMS_EQUITYHOLDER.EMAILADDRESS, renderedEmail.Subject, renderedEmail.Body, emailSenderFromAddress, emailSenderBccAddress);
                            }

                            if (result)
                            {
                                LogEmailProviderAcceptance(queueId);
                                return;
                            }
                            else
                            {
                                log.Warn("sendgrid send mail method returned a failure response for queueid: " + queueId);
                            }
                        }
                        else
                        {
                            log.Warn($"Partner not found. Partner is required to send notification (Queue ID: {queueId}).");
                        }
                    }
                    else
                    {
                        log.Warn($"The feature associated to the notification is disabled for the company (Queue ID: {queueId}).");
                    }
                }
                else
                {
                    log.Warn("Required fields to send notification are empty for queue item: " + queueId);
                }
            }
            catch (Exception ex)
            {
                log.Error("Unable to process notification queue item: " + queueId, ex);
            }
            //log failure to queue state 
            LogQueueItemProcessingFailure(queueId);
        }

        public void QueueItemsForProcessing()
        {
            try
            {
                //setup translator
                var translator = new NotificationEnumTranslator();
                var featureTranslator = new FeatureCodeEnumTranslator();
                string notificationQueueStateFailedString = translator.TranslateNotificationQueueState(NotificationQueueState.Failed).ToUpper();
                //TODO: when and if there are more typecodes to be processed, pass in as a parameter
                string notificationTypeCode = translator.TranslateNotificationTypeCode(NotificationTypeCode.OnBoardingIntro);

                decimal notificationQueueStateFailedId = context.NOTIFICATION_QUEUE_STATES.Where(n => n.QUEUESTATECODE.ToUpper() == notificationQueueStateFailedString).FirstOrDefault().QUEUESTATEID;

                //all companies for which notifications are enabled
                IQueryable<NOTIFICATION_AUTOMATION> entities = context.NOTIFICATION_AUTOMATIONS
                    .Include(n => n.NOTIFICATION_SCHEDULE)
                    .Include(n => n.NOTIFICATION_TYPE_TEMPLATE).Where(n => n.ENABLED == "Y");

                foreach (NOTIFICATION_AUTOMATION entity in entities)
                {

                    var brokerRelation = _brokerRepository.GetBrokerRelation(entity.COMPANYID.ToInt());
                    var brokerId = brokerRelation.DefaultBrokerId ?? brokerRelation.FixBrokerId;

                    //if there is a broker associated with company, only then eligible for activation emails 
                    if (brokerId.HasValue)
                    {
                        IsFeatureEnabledResult featureEnabledResult = _featureRepository.IsFeatureEnabled(FeatureCode.Onboarding, entity.COMPANYID.ToInt());

                        if (featureEnabledResult.Enabled == true)
                        {
                            int? partnerId = null;
                            //If feature is a partner feature then the fix broker should be the same as the partner
                            if (featureEnabledResult.IsPartnerFeature)
                            {
                                partnerId = context.PARTINT_PARTNERS.FirstOrDefault(x => x.COMPANYID == brokerId.Value)?.PARTNERID.ToInt();

                                if (!partnerId.HasValue || !featureEnabledResult.PartnerIds.Contains(partnerId.Value))
                                {
                                    continue;
                                }
                            }

                            ICollection<NOTIFICATION_SCHEDULE> notificationSchedules = entity.NOTIFICATION_SCHEDULE;
                            List<DateTime> nextRunTimesForCurrentAutomationSchedules = new List<DateTime>();

                            if (notificationSchedules.Any())
                            {
                                foreach (NOTIFICATION_SCHEDULE notificationSchedule in notificationSchedules)
                                {
                                    DateTime nextRunTimeForScheduleid = GetNextRunTimeOfSchedule(notificationSchedule.SCHEDULEID.ToInt());

                                    //Assuming all next runtimes are in the future
                                    nextRunTimesForCurrentAutomationSchedules.Add(nextRunTimeForScheduleid);
                                }
                            }
                            else
                            {
                                var partnerNotification = context.PARTINT_NOTIFICATIONS.Where(n => n.PARTNERID == partnerId && n.TYPETEMPLATEID == entity.TYPETEMPLATEID).FirstOrDefault();

                                if (partnerNotification != null)
                                {
                                    foreach (PARTINT_NOTIFICATION_SCHEDULE partnerNotificationSchedule in partnerNotification.PARTINT_NOTIFICATION_SCHEDULE)
                                    {
                                        DateTime nextRunTimeForScheduleid = GetNextRunTimeOfSchedule(partnerNotificationSchedule.SCHEDULEID.ToInt());

                                        //Assuming all next runtimes are in the future
                                        nextRunTimesForCurrentAutomationSchedules.Add(nextRunTimeForScheduleid);
                                    }
                                }
                            }

                            if (!nextRunTimesForCurrentAutomationSchedules.Any())
                            {
                                log.Error("Hangfire: company is set for notification automation, but no schedule attached: " + entity.COMPANYID);
                                continue;
                            }
                            //earliest next run time in the list of schedules for the particular automation
                            DateTime nextRunTimeForAutomation = nextRunTimesForCurrentAutomationSchedules.OrderBy(n => n).First();

                            //all qualifying equity holders which belong to current company in loop
                            List<int> qualifyingEquityHolderIds = context.Database.SqlQuery<Onboarding>(
                                @"begin pkg_notification.sp_get_valid_participants(in_companyid => :COMPANYID, in_roleid => :ROLEID,  in_typecode => :TYPECODE, out_recordset => :RECORDSET); end;",
                                new object[] {
                            new OracleParameter("COMPANYID", entity.COMPANYID),
                            new OracleParameter("ROLEID",    null),
                            new OracleParameter("TYPECODE",  notificationTypeCode),
                            new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).Select(o => o.equityholderid).ToList();

                            //pick items that are already in queue whichhaven't failed in state
                            List<int> equityHoldersIdsAlreadySentList = context.NOTIFICATION_QUEUE
                                .Where(n => n.TYPETEMPLATEID == entity.TYPETEMPLATEID && n.QUEUESTATEID != notificationQueueStateFailedId).Select(n => (int)n.EQUITYHOLDERID).ToList();

                            //list of qualifying items that aren't already added to the queue
                            List<int> equityHoldersIds = qualifyingEquityHolderIds.Except(equityHoldersIdsAlreadySentList).ToList();

                            List<int> equityHolderIdsToQueue = new List<int>();

                            //check additional criteria - if participant advisor for broker in context exists, no account number should exist : Task 41659
                            foreach (int equityHolderId in equityHoldersIds)
                            {
                                var participantAdvisor = context.EMS_PARTICIPANT_ADVISORS.Where(p => p.EQUITYHOLDERID == equityHolderId && p.BROKERID == brokerId).FirstOrDefault();
                                if (participantAdvisor == null || participantAdvisor.ACCOUNTNUMBER == null)
                                {
                                    equityHolderIdsToQueue.Add(equityHolderId);
                                }
                            }

                            //queue these notifications to be sent out
                            QueueNotifications(equityHolderIdsToQueue, entity.TYPETEMPLATEID.ToInt(), false, nextRunTimeForAutomation);
                        }
                        else
                        {
                            log.Warn("feature is disabled for notification automationid: " + entity.NOTIFICATIONAUTOMATIONID);
                        }
                    }
                    else
                    {
                        log.Warn("Brokerid is null for notification automationid: " + entity.NOTIFICATIONAUTOMATIONID);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Hangfire: Unable to queue notification items ", ex);
            }

        }

        public bool IsParticipantOnboardingEligible(int companyId, int equityHolderId, int? brokerId, out string message)
        {
            message = null;
            var equityHolder = context.EMS_EQUITYHOLDERS.FirstOrDefault(x => x.COMPANYID == companyId && x.EQUITYHOLDERID == equityHolderId);
            if (equityHolder == null)
            {
                message = "Equity holder not found";
                return false;
            }
            if (!equityHolder.DATEOFBIRTH.HasValue)
            {
                message = "Date of birth is null";
                return false;
            }
            if (string.IsNullOrWhiteSpace(equityHolder.EMAILADDRESS))
            {
                message = "Email address is null or white space";
                return false;
            }
            if (string.IsNullOrWhiteSpace(equityHolder.EQUITYHOLDERCODE))
            {
                message = "Equity holder code is null or white space";
                return false;
            }
            if (string.IsNullOrWhiteSpace(equityHolder.FIRSTNAME))
            {
                message = "First name is null or white space";
                return false;
            }
            if (string.IsNullOrWhiteSpace(equityHolder.LASTNAME))
            {
                message = "Last name is null or white space";
                return false;
            }
            var emailValidator = new EmailAddressAttribute();
            if (!emailValidator.IsValid(equityHolder.EMAILADDRESS))
            {
                message = $"Email address \"{equityHolder.EMAILADDRESS}\" is not valid";
                return false;
            }
            if (!brokerId.HasValue || brokerId.Value <= 0)
            {
                message = "Equity holder account number indeterminable. Broker ID is null or invalid.";
                return false;
            }
            var participantAdvisor = context.EMS_PARTICIPANT_ADVISORS.Where(p => p.EQUITYHOLDERID == equityHolderId && p.BROKERID == brokerId.Value).FirstOrDefault();
            if (participantAdvisor != null && participantAdvisor.ACCOUNTNUMBER != null)
            {
                message = "Equity holder already has an account number";
                return false;
            }
            var residentialAddress = context.EMS_EQUITYHOLDER_LOCATIONS
                .Where(x => x.EQUITYHOLDERID == equityHolderId
                    && x.LOCATIONTYPECODE != null
                    && x.LOCATIONTYPECODE.Trim().ToUpper() == "R"
                    && x.ASOFDATE <= DateTime.Now)
                .OrderByDescending(x => x.ASOFDATE).FirstOrDefault();
            if (residentialAddress == null)
            {
                message = "Residential address not found";
                return false;
            }
            if (string.IsNullOrWhiteSpace(residentialAddress.ADDRESSLINE1))
            {
                message = "Residential address line one is null or white space";
                return false;
            }
            if (string.IsNullOrWhiteSpace(residentialAddress.COUNTRYCODE))
            {
                message = "Residential country code is null or white space";
                return false;
            }
            if (string.IsNullOrWhiteSpace(residentialAddress.POSTALCODE))
            {
                message = "Residential postal code is null or white space";
                return false;
            }
            var sharesOutstanding = context.Database.SqlQuery<decimal>(
                "select pkg_notification.f_get_shares_outstanding(in_companyid => :companyId, in_equityholderid => :equityHolderId) from dual",
                companyId,
                equityHolderId).FirstOrDefault();
            if (sharesOutstanding <= 0)
            {
                message = "Equity holder does not have shares outstanding";
                return false;
            }
            return true;
        }

        private DateTime GetNextRunTimeOfSchedule(int scheduleId)
        {
            try
            {
                var nextRunTime = context.Database.SqlQuery<DateTime?>("select f_ems_get_scheduled_time(:scheduleId ,sysdate ,'S') from dual", scheduleId)
                    .FirstOrDefault();

                if (!nextRunTime.HasValue)
                {
                    throw new NullReferenceException();
                }

                return nextRunTime.Value;
            }
            catch (Exception ex)
            {
                log.Error("Hangfire: Unable to find next runtime of schedule for schedule Id " + scheduleId, ex);
                throw new NullReferenceException();
            }
        }

        private bool IsFeatureEnabled(decimal typeTemplateId, decimal? featureId, int companyId, out int? partnerId)
        {
            partnerId = null;
            var isPartnerTemplate = _partnerIntegrationRepository.TryGetNotificationPartnerId(typeTemplateId.ToInt(), out partnerId);
            if (featureId.HasValue)
            {
                var isFeatureEnabledResult = _featureRepository.IsFeatureEnabled(featureId.Value.ToInt(), companyId);
                bool isFeatureEnabled = isFeatureEnabledResult != null &&
                    isFeatureEnabledResult.Feature != null &&
                    isFeatureEnabledResult.Enabled;

                if (!isFeatureEnabled)
                {
                    log.WarnFormat("Feature not enabled for company (Feature ID: {0}, Company ID: {1}).",
                        isFeatureEnabledResult.Feature.Id, companyId);
                    return false;
                }
                if (isFeatureEnabledResult.IsPartnerFeature)
                {
                    if (!isPartnerTemplate)
                    {
                        log.WarnFormat("Feature is a partner feature but the notification type template is not associated to a partner (Feature ID: {0}, Type Template ID: {1}, Company ID: {2}).",
                           isFeatureEnabledResult.Feature.Id, typeTemplateId, companyId);
                        return false;
                    }
                    if (!isFeatureEnabledResult.PartnerIds.Contains(partnerId.Value))
                    {
                        log.WarnFormat("The partner associated to the notification type template is not associated to the feature (Partner ID: {0}, Feature ID: {1}, Type Template ID: {2}, Company ID: {3}).",
                           partnerId.Value, isFeatureEnabledResult.Feature.Id, typeTemplateId, companyId);
                        return false;
                    }
                }
            }
            return true;
        }

        public void LogEmailProviderAcceptance(int queueId)
        {
            var translator = new NotificationEnumTranslator();

            NOTIFICATION_QUEUE entity = context.NOTIFICATION_QUEUE.Where(n => n.QUEUEID == queueId).FirstOrDefault();
            string notificationQueueStateString = translator.TranslateNotificationQueueState(NotificationQueueState.Sent).ToUpper();
            var notificationQueueStateId = context.NOTIFICATION_QUEUE_STATES.Where(n => n.QUEUESTATECODE.ToUpper() == notificationQueueStateString).FirstOrDefault().QUEUESTATEID;

            entity.QUEUESTATEID = notificationQueueStateId;
            entity.LASTMODDATETIME = DateTime.Now;
            context.SaveChanges();
        }

        public void LogQueueItemProcessingFailure(int queueId)
        {
            var translator = new NotificationEnumTranslator();

            NOTIFICATION_QUEUE entity = context.NOTIFICATION_QUEUE.Where(n => n.QUEUEID == queueId).FirstOrDefault();
            string notificationQueueStateString = translator.TranslateNotificationQueueState(NotificationQueueState.Failed).ToUpper();
            var notificationQueueStateId = context.NOTIFICATION_QUEUE_STATES.Where(n => n.QUEUESTATECODE.ToUpper() == notificationQueueStateString).FirstOrDefault().QUEUESTATEID;

            entity.QUEUESTATEID = notificationQueueStateId;
            entity.LASTMODDATETIME = DateTime.Now;
            context.SaveChanges();
        }

        private string GenerateDigitToken(int queueId, int length, DateTime expiration, int maxAttempts)
        {
            var token = _tokenStore.CreateDigitToken(length, expiration, maxAttempts);
            RelateToken(queueId, token.Id);
            return token.TokenValue;
        }

        private string GenerateHexToken(int queueId, int length, DateTime expiration, int maxAttempts)
        {
            var token = _tokenStore.CreateHexToken(length, expiration, maxAttempts);
            RelateToken(queueId, token.Id);
            return token.TokenValue;
        }

        private void RelateToken(int queueId, int tokenId)
        {
            var queueRecord = context.NOTIFICATION_QUEUE.FirstOrDefault(x => x.QUEUEID == queueId);
            if (queueRecord == null)
            {
                throw new InvalidOperationException($"Notification queue record not found by ID (Queue ID: {queueId}).");
            }
            var notificationTranslator = new NotificationEnumTranslator();
            var groupId = queueRecord.NOTIFICATION_TYPE_TEMPLATE?.NOTIFICATION_TYPE?.NOTIFICATIONGROUPID;
            var revokeTokenIds = Enumerable.Empty<decimal>();
            //var tokenEnumTranslator = new TokenEnumTranslator();
            //var validityCode = tokenEnumTranslator.TranslateTokenValidity(TokenValidity.Indeterminate).Trim();
            if (groupId.HasValue)
            {
                revokeTokenIds = context.NOTIFICATION_TOKENS.Where(x => x.NOTIFICATION_QUEUE != null && x.NOTIFICATION_QUEUE.QUEUEID != queueId
                    && x.NOTIFICATION_QUEUE.EQUITYHOLDERID == queueRecord.EQUITYHOLDERID
                    && x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE != null && x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE != null
                    && x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NOTIFICATIONGROUPID.HasValue
                    && x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NOTIFICATIONGROUPID.Value == groupId.Value
                    //&& x.TOKEN_STORE != null && x.TOKEN_STORE.TOKEN_VALIDITY != null && x.TOKEN_STORE.TOKEN_VALIDITY.TOKENVALIDITYCODE != null
                    //&& x.TOKEN_STORE.TOKEN_VALIDITY.TOKENVALIDITYCODE.Equals(validityCode, StringComparison.InvariantCultureIgnoreCase)
                    ).Select(x => x.TOKENSTOREID).AsEnumerable();
            }
            else
            {
                var typeId = queueRecord.NOTIFICATION_TYPE_TEMPLATE?.TYPEID;
                if (typeId.HasValue)
                {
                    revokeTokenIds = context.NOTIFICATION_TOKENS.Where(x => x.NOTIFICATION_QUEUE != null && x.NOTIFICATION_QUEUE.QUEUEID != queueId
                        && x.NOTIFICATION_QUEUE.EQUITYHOLDERID == queueRecord.EQUITYHOLDERID
                        && x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE != null && x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE != null
                        && x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.TYPEID == typeId.Value
                        //&& x.TOKEN_STORE != null && x.TOKEN_STORE.TOKEN_VALIDITY != null && x.TOKEN_STORE.TOKEN_VALIDITY.TOKENVALIDITYCODE != null
                        //&& x.TOKEN_STORE.TOKEN_VALIDITY.TOKENVALIDITYCODE.Equals(validityCode, StringComparison.InvariantCultureIgnoreCase)
                        ).Select(x => x.TOKENSTOREID).AsEnumerable();
                }
                else
                {
                    throw new InvalidOperationException($"Unable to determine Notification type (Queue ID: {queueId}).");
                }
            }

            var entity = new NOTIFICATION_TOKEN();
            entity.NOTIFICATIONTOKENID = context.Database.SqlQuery<decimal>("select seq_notification_token.nextval from dual").FirstOrDefault();
            entity.QUEUEID = queueId;
            entity.TOKENSTOREID = tokenId;

            context.NOTIFICATION_TOKENS.Add(entity);
            context.SaveChanges();
            _tokenStore.RevokeTokens(revokeTokenIds);
        }

        public void ProcessNotificationQueueItems()
        {
            try
            {
                var translator = new NotificationEnumTranslator();
                string notificationQueueStateString = translator.TranslateNotificationQueueState(NotificationQueueState.Ready).ToUpper();
                var notificationQueueStateId = context.NOTIFICATION_QUEUE_STATES.Where(n => n.QUEUESTATECODE.ToUpper() == notificationQueueStateString).FirstOrDefault().QUEUESTATEID;

                var queueIds = context.NOTIFICATION_QUEUE.Where(n => n.QUEUESTATEID == notificationQueueStateId).Select(n => (int)n.QUEUEID).ToList();

                //RESOLVE: Is Waiting a bad feature for async methods? The async method chain starts at sendgrid method send.
                ProcessNotificationQueueItemsAsync(queueIds).Wait();
            }
            catch (Exception ex)
            {
                log.Error("Hangfire: Unable to Process Notification Queue Items", ex);
            }
        }

        public void ChangeQueueStatusOfItemsReadyToBeProcessed()
        {
            try
            {
                var translator = new NotificationEnumTranslator();
                string QueuedNotificationQueueStateString = translator.TranslateNotificationQueueState(NotificationQueueState.Queued).ToUpper();
                decimal QueuedNotificationQueueStateId = context.NOTIFICATION_QUEUE_STATES.Where(n => n.QUEUESTATECODE.ToUpper() == QueuedNotificationQueueStateString).FirstOrDefault().QUEUESTATEID;
                string ReadyNotificationQueueStateString = translator.TranslateNotificationQueueState(NotificationQueueState.Ready).ToUpper();
                decimal ReadyNotificationQueueStateId = context.NOTIFICATION_QUEUE_STATES.Where(n => n.QUEUESTATECODE.ToUpper() == ReadyNotificationQueueStateString).FirstOrDefault().QUEUESTATEID;


                IQueryable<NOTIFICATION_QUEUE> queueItems = context.NOTIFICATION_QUEUE.Where(n => n.QUEUESTATEID == QueuedNotificationQueueStateId);

                foreach (NOTIFICATION_QUEUE queueItem in queueItems)
                {
                    if (queueItem.SENDAFTER == null || queueItem.SENDAFTER < DateTime.Now)
                    {
                        queueItem.QUEUESTATEID = ReadyNotificationQueueStateId;
                    }
                }

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                log.Error("Hangfire: Unable Change QueueStatus Of Items as Ready to be processed", ex);
            }
        }

        public AutomatedNotificationConfiguration GetAutomatedNotificationsConfiguration(int companyId)
        {
            //DEVNOTE: New notification types should be explicitly registered here
            AutomatedNotificationConfiguration automatedNotificationConfiguration = new AutomatedNotificationConfiguration();

            //setup translator
            var translator = new NotificationEnumTranslator();
            var featureTranslator = new FeatureCodeEnumTranslator();

            string onboardingNotificationTypeCode = translator.TranslateNotificationTypeCode(NotificationTypeCode.OnBoardingIntro);
            string featureCode = featureTranslator.TranslateFeatureCode(FeatureCode.Onboarding);

            IsFeatureEnabledResult isFeatureEnabledResult = _featureRepository.IsFeatureEnabled(featureCode, companyId);

            if (isFeatureEnabledResult.Enabled == true)
            {

                IQueryable<NOTIFICATION_AUTOMATION> entities = context.NOTIFICATION_AUTOMATIONS
                    .Include(n => n.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE)
                    .Where(a => a.COMPANYID == companyId && a.ENABLED == "Y" && a.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE.ToUpper() == onboardingNotificationTypeCode.ToUpper());


                automatedNotificationConfiguration.OnboardingNotificationType = new NotificationConfiguration();
                automatedNotificationConfiguration.OnboardingNotificationType.Label = "Automatic Onboarding notifications for company";
                automatedNotificationConfiguration.OnboardingNotificationType.Value = entities.Count() > 0 ? true : false;
                automatedNotificationConfiguration.OnboardingNotificationType.Description = "Initial onboarding notifications are sent to eligible participants automatically on a fixed schedule";
            }
            else
            {
                log.Info("Tried to access a feature flagged item ");
            }

            return automatedNotificationConfiguration;
        }

        public ISaveResult UpdateAutomatedNotificationsConfiguration(AutomatedNotificationConfiguration automatedNotificationConfiguration, int companyId)
        {
            var result = new SaveResult();

            //setup translator
            var translator = new NotificationEnumTranslator();
            var featureTranslator = new FeatureCodeEnumTranslator();

            string onboardingNotificationTypeCode = translator.TranslateNotificationTypeCode(NotificationTypeCode.OnBoardingIntro);
            string featureCode = featureTranslator.TranslateFeatureCode(FeatureCode.Onboarding);
            IsFeatureEnabledResult isFeatureEnabledResult = _featureRepository.IsFeatureEnabled(featureCode, companyId);

            if (isFeatureEnabledResult.Enabled == true)
            {
                List<NOTIFICATION_AUTOMATION> entities = context.NOTIFICATION_AUTOMATIONS
                    .Include(n => n.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE)
                    .Where(a => a.COMPANYID == companyId && a.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE.ToUpper() == onboardingNotificationTypeCode.ToUpper()).ToList();

                if (entities.Count == 0)
                {
                    NOTIFICATION_TYPE_TEMPLATE notificationTypeTemplate = context.NOTIFICATION_TYPE_TEMPLATES.Where(n => n.NOTIFICATION_TYPE.TYPECODE == onboardingNotificationTypeCode).FirstOrDefault();
                    NOTIFICATION_AUTOMATION entity = new NOTIFICATION_AUTOMATION();
                    entity.COMPANYID = companyId;
                    entity.ENABLED = "Y";
                    entity.TYPETEMPLATEID = notificationTypeTemplate.TYPETEMPLATEID;
                    entity.NOTIFICATIONAUTOMATIONID = context.Database.SqlQuery<decimal>("SELECT SEQ_NOTIFICATION_AUTOMATION.NEXTVAL FROM DUAL").FirstOrDefault().ToInt();
                    context.NOTIFICATION_AUTOMATIONS.Add(entity);
                }
                else
                {
                    if (automatedNotificationConfiguration.OnboardingNotificationType.Value == true)
                    {
                        entities.ForEach(n => n.ENABLED = "Y");
                    }
                    else
                    {
                        entities.ForEach(n => n.ENABLED = "N");
                    }
                }
            }

            context.SaveChanges();
            return result;
        }

        public NotificationTokenAttemptResult AttemptNotificationToken(NotificationToken notificationToken)
        {
            if (notificationToken == null)
            {
                throw new ArgumentNullException(nameof(notificationToken));
            }
            var result = new NotificationTokenAttemptResult();
            var attemptedIds = Enumerable.Empty<decimal>();
            var tokenIds = Enumerable.Empty<decimal>();

            var tokensSnapshot = _tokenStore.GetTokensSnapshot(notificationToken.TokenValue);

            if (!string.IsNullOrWhiteSpace(notificationToken.TokenValue))
            {
                //attemptedIds = _tokenStore.GetActiveTokenIds(notificationToken.TokenValue);
                if (tokensSnapshot.MatchedActiveTokenIds.Any())
                {
                    result.TokenExists = true;
                    attemptedIds = tokensSnapshot.MatchedActiveTokenIds.AsEnumerable();
                    //tokenIds = _tokenStore.GetValidTokenIds(notificationToken.TokenValue);
                    if (tokensSnapshot.MatchedValidTokenIds.Any())
                    {
                        result.TokenValid = true;
                        tokenIds = tokensSnapshot.MatchedValidTokenIds.AsEnumerable();
                    }
                }
                else
                {
                    result.TokenExists = tokensSnapshot.MatchedInactiveTokenIds.Any();
                }
            }
            if (notificationToken.EquityHolderId.HasValue && notificationToken.EquityHolderId.Value > 0)
            {
                var validEquityHolderTokens = GetValidEquityHolderNotificationTokenIds(notificationToken.EquityHolderId.Value, tokensSnapshot, notificationToken.NotificationGroupCode);
                if (validEquityHolderTokens.Any())
                {
                    result.EquityHolderHasValidTokens = true;
                    if (result.TokenValid)
                    {
                        var matchedTokenIds = validEquityHolderTokens.Intersect(tokenIds);
                        if (matchedTokenIds.Any())
                        {
                            if (matchedTokenIds.Count() == 1)
                            {
                                _tokenStore.UseToken(matchedTokenIds.First());
                                result.Successful = true;
                                result.TokenValidity = TokenValidity.Used;
                                return result;
                            }
                            result.Collision = true;
                            log.Warn($"Token collision (Token Store IDs: {string.Join(", ", matchedTokenIds.Select(x => x.ToString()))}).");
                        }
                    }
                }
                attemptedIds = attemptedIds.Union(GetAllEquityHolderNotificationTokenIds(notificationToken.EquityHolderId.Value, tokensSnapshot));
            }
            _tokenStore.IncrementTokenAttempts(attemptedIds);
            if (result.TokenExists)
            {
                tokensSnapshot = _tokenStore.GetTokensSnapshot(notificationToken.TokenValue);
                if (result.TokenValid)
                {
                    //Is still valid after incrementing
                    result.TokenValid = tokensSnapshot.MatchedValidTokenIds.Any();
                }
                result.TokenValidity = tokensSnapshot.TokenValidity;
            }
            return result;
        }

        public void IncrementNotificationTokenAttempts(NotificationToken notificationToken)
        {
            if (notificationToken != null)
            {
                IEnumerable<decimal> attemptedIds = Enumerable.Empty<decimal>();
                var tokensSnapshot = _tokenStore.GetTokensSnapshot(notificationToken.TokenValue);
                if (notificationToken.EquityHolderId.HasValue && notificationToken.EquityHolderId.Value > 0)
                {
                    attemptedIds = GetAllEquityHolderNotificationTokenIds(notificationToken.EquityHolderId.Value, tokensSnapshot);
                }
                if (!string.IsNullOrWhiteSpace(notificationToken.TokenValue))
                {
                    attemptedIds = attemptedIds.Union(tokensSnapshot.MatchedActiveTokenIds.AsEnumerable());
                }
                _tokenStore.IncrementTokenAttempts(attemptedIds);
            }
        }

        public int? GetNotificationGroupFeatureId(NotificationGroupCode notificationGroupCode)
        {
            var translator = new NotificationEnumTranslator();
            var code = translator.TranslateNotificationGroupCode(notificationGroupCode).Trim();
            var entity = context.NOTIFICATION_GROUPS.FirstOrDefault(x => (x.NOTIFICATIONGROUPCODE != null)
                && x.NOTIFICATIONGROUPCODE.Trim().Equals(code, StringComparison.InvariantCultureIgnoreCase)
                && x.FEATUREID.HasValue);
            if (entity != null)
            {
                return entity.FEATUREID.ToInt();
            }
            return null;
        }

        public int? GetTwoFactorTypeTemplateId(NotificationGroupCode notificationGroupCode, int companyId, int? partnerId)
        {
            var translator = new NotificationEnumTranslator();
            var code = translator.TranslateNotificationGroupCode(notificationGroupCode).Trim();
            var typeCode = translator.TranslateNotificationTypeCode(NotificationTypeCode.OnBoardingTwoFactorAuth).Trim();

            //Get all two factor type templates for the group 
            var typeTemplates = context.NOTIFICATION_TYPE_TEMPLATES.Where(x => x.NOTIFICATION_TYPE != null && (x.NOTIFICATION_TYPE.TYPECODE != null)
                && x.NOTIFICATION_TYPE.TYPECODE.Trim().Equals(typeCode, StringComparison.InvariantCultureIgnoreCase)
                && x.NOTIFICATION_TYPE.NOTIFICATION_GROUP != null && (x.NOTIFICATION_TYPE.NOTIFICATION_GROUP.NOTIFICATIONGROUPCODE != null)
                && x.NOTIFICATION_TYPE.NOTIFICATION_GROUP.NOTIFICATIONGROUPCODE.Trim().Equals(code, StringComparison.InvariantCultureIgnoreCase));

            //TODO: Code to return the company type template ID if it exists

            if (partnerId.HasValue)
            {
                //Return the partner type template ID if it exists
                var partnerTypeTemplateIds = context.PARTINT_NOTIFICATIONS.Where(x => x.PARTNERID == partnerId.Value).Select(x => x.NOTIFICATION_TYPE_TEMPLATE.TYPETEMPLATEID);
                var ids = typeTemplates.Select(x => x.TYPETEMPLATEID).Intersect(partnerTypeTemplateIds).Distinct();
                var count = ids.Count();
                if (count > 0)
                {
                    if (count == 1)
                    {
                        return ids.First().ToInt();
                    }
                    throw new InvalidOperationException(
                        string.Format("Multiple notification type template IDs found (Group Code: {0}, Type Code: {1}, Company ID: {2}{3}).",
                            code, typeCode, companyId, partnerId.HasValue ? $", Partner ID: {partnerId.Value}" : string.Empty));
                }
            }
            return null;
        }

        private IEnumerable<decimal> GetAllEquityHolderNotificationTokenIds(int equityHolderId, TokensSnapshot tokensSnapshot)
        {
            if (tokensSnapshot == null)
            {
                throw new ArgumentNullException(nameof(tokensSnapshot));
            }
            return context.NOTIFICATION_TOKENS.Where(x => x.NOTIFICATION_QUEUE != null
                    && x.NOTIFICATION_QUEUE.EQUITYHOLDERID == equityHolderId)
                .Select(x => x.TOKENSTOREID).AsEnumerable().Intersect(tokensSnapshot.ActiveTokenIds.AsEnumerable());
        }

        private IEnumerable<decimal> GetValidEquityHolderNotificationTokenIds(decimal equityHolderId, TokensSnapshot tokensSnapshot, NotificationGroupCode notificationGroupCode)
        {
            var equityHolderTokens = new Dictionary<int, IEnumerable<decimal>>();
            var notificationTranslator = new NotificationEnumTranslator();
            var code = notificationTranslator.TranslateNotificationGroupCode(notificationGroupCode).Trim();
            return context.NOTIFICATION_TOKENS.Where(x => x.NOTIFICATION_QUEUE != null
                    && x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE != null
                    && x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE != null
                    && x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NOTIFICATION_GROUP != null
                    && x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NOTIFICATION_GROUP.NOTIFICATIONGROUPCODE != null
                    && x.NOTIFICATION_QUEUE.EQUITYHOLDERID == equityHolderId
                    && x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NOTIFICATION_GROUP.NOTIFICATIONGROUPCODE.Trim()
                        .Equals(code, StringComparison.InvariantCultureIgnoreCase)
                ).Select(x => x.TOKENSTOREID).AsEnumerable().Intersect(tokensSnapshot.ValidTokenIds.AsEnumerable());

        }

        private void LogSandBoxEmail(string email, string RenderedEmailSubject, string RenderedEmailBody, string emailSenderFromAddress, string emailSenderBccAddress)
        {
            try
            {
                var entity = new NOTIFICATION_EMAILSANDBOX();
                entity.EMAILID = context.Database.SqlQuery<decimal>("SELECT SEQ_NOTIFICATION_EMAILSANDBOX.NEXTVAL FROM DUAL").FirstOrDefault().ToInt();
                entity.SENTAT = DateTime.Now;
                entity.SENTFROM = emailSenderFromAddress;
                entity.SENTTO = email;
                entity.EMAILBCC = emailSenderBccAddress;
                entity.EMAILSUBJECT = RenderedEmailSubject;
                entity.EMAILBODY = RenderedEmailBody;
                context.NOTIFICATION_EMAILSANDBOX.Add(entity);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                log.Error("Unable to log sandbox email", ex);
            }
        }

        #region Notification Status
        public List<NotificationStatus> GetNotificationStatusForCompanyParticipants(int companyId)
        {
            NotificationEnumTranslator translator = new NotificationEnumTranslator();
            string notificationQueueStateQueued = translator.TranslateNotificationQueueState(NotificationQueueState.Queued);

            //ordering the Iqueryable so that the queue items with queue state "Queued" are shown on top"
            IOrderedQueryable<NotificationStatus> entities = context.NOTIFICATION_QUEUE.Where(nq => nq.EMS_EQUITYHOLDER.COMPANYID == companyId)
                .Select(q => new NotificationStatus
                {
                    equityholderid = q.EQUITYHOLDERID,
                    equityholdercode = q.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    firstName = q.EMS_EQUITYHOLDER.FIRSTNAME,
                    lastName = q.EMS_EQUITYHOLDER.LASTNAME,
                    emailaddress = q.EMS_EQUITYHOLDER.EMAILADDRESS,
                    isManualEmail = q.MANUAL,
                    lastModifiedDate = q.LASTMODDATETIME,
                    templateName = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.TEMPLATECODE,
                    notificationType = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NAME,
                    sendAfter = q.SENDAFTER,
                    status = q.NOTIFICATION_QUEUE_STATE.QUEUESTATECODE,
                    queueTimeStamp = q.QUEUETIMESTAMP
                }).OrderByDescending(q => q.status.ToUpper() == notificationQueueStateQueued.ToUpper()).ThenByDescending(n => n.sendAfter);

            return entities.ToList();
        }
        #endregion
    }
}
