using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Notifications;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.Notifications.TypeCodeData;
using EM.BusinessLogic.PartnerIntegration;
using EM.BusinessLogic.TokenStore;
using EM.BusinessLogic.TokenStore.Enums;
using EM.Entities.DataAccess.Interfaces;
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
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Communications.Enums;
using LinqKit;
using Z.EntityFramework.Plus;

namespace EM.Entities.Repositories
{
    public class NotificationRepository : SessionInfoRepository, INotificationRepository
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IEquityHolderRepository _equityHolderRepository;
        private readonly IFeatureRepository _featureRepository;
        private readonly INotificationDal _notificationDal;
        private readonly INotificationQualifierRepository _notificationQualifierRepository;
        private readonly IPartnerIntegrationRepository _partnerIntegrationRepository;
        private readonly ISendgrid _sendgrid;
        private readonly ITokenStoreRepository _tokenStore;
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly NotificationEnumTranslator _notificationEnumTranslator;

        public NotificationRepository(IOracleContext databaseContext, INotificationDal notificationDal, ISendgrid sendgrid, ITokenStoreRepository tokenStore,
            IEquityHolderRepository equityHolderRepository, ICompanyRepository companyRepository, IFeatureRepository featureRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository, INotificationQualifierRepository notificationQualifierRepository,
            NotificationEnumTranslator notificationEnumTranslator)
            : base(databaseContext)
        {
            _companyRepository = companyRepository;
            _equityHolderRepository = equityHolderRepository;
            _featureRepository = featureRepository;
            _notificationDal = notificationDal;
            _notificationQualifierRepository = notificationQualifierRepository;
            _partnerIntegrationRepository = partnerIntegrationRepository;
            _sendgrid = sendgrid;
            _tokenStore = tokenStore;
            _notificationEnumTranslator = notificationEnumTranslator;
        }

        public ISaveResult QueueNotifications(IEnumerable<int> equityHolderIds, decimal typeTemplateId, bool isManual, DateTime? sendAfter)
        {
            var result = new SaveResult();
            try
            {
                foreach (var equityHolderId in equityHolderIds)
                {
                    int queueId = QueueNewNotification(typeTemplateId, equityHolderId, NotificationQueueState.Queued, null, isManual, sendAfter);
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

        public ISaveResult QueueNotifications(IEnumerable<(decimal companyId, decimal equityHolderId)> participantsInfo, Partner partner, NotificationTypeCode notificationTypeCode, bool isManual)
        {
            var result = new SaveResult();

            try
            {
                if (partner == null)
                {
                    log.Error("Notification requires partner not to be null.");
                    result.AddError("Notification requires partner not to be null.");
                    return result;
                }

                // Get typeTemplateId by partner & code
                decimal? typeTemplateId = _notificationDal.GetTypeTemplateId(partner.Id, _notificationEnumTranslator.TranslateNotificationTypeCode(notificationTypeCode));
                if (!typeTemplateId.HasValue)
                {
                    log.Info($"PartnerId {partner.Id} notification type template not found. {Enum.GetName(typeof(NotificationTypeCode), notificationTypeCode)} Notification will not be sent.");
                    return result;
                }

                var automationEnabledCompanies = new HashSet<decimal>(_notificationDal.GetNotificationAutomationEnabledCompanies(typeTemplateId.Value));

                foreach (var participantData in participantsInfo)
                {
                    if (!_partnerIntegrationRepository.HasPartnerRelationShip(participantData.companyId.ToInt(), partner.Id))
                    {
                        log.Warn($"CompanyId {participantData.companyId} does not have relationship with partnerId {partner.Id}. {Enum.GetName(typeof(NotificationTypeCode), notificationTypeCode)} Notification will not be sent.");
                        continue;
                    }
                    if(!automationEnabledCompanies.Contains(participantData.companyId))
                    {
                        log.Info($"Automation for notification type code {Enum.GetName(typeof(NotificationTypeCode), notificationTypeCode)} is not enabled for company ID {participantData.companyId}. Notification will not be sent.");
                        continue;
                    }
                    
                    // Call QueueNotifications
                    int queueId = QueueNewNotification(typeTemplateId.Value, participantData.equityHolderId, NotificationQueueState.Queued, null, isManual, DateTime.Now);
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

        private int QueueNewNotification(decimal typeTemplateId, decimal equityHolderId, NotificationQueueState queueState, NotificationTrackingState? trackingState, bool isManual, DateTime? sendAfter, decimal? transactionId = null)
        {
            var queuestatus = context.NOTIFICATION_QUEUE_STATES.FirstOrDefault(x => x.QUEUESTATECODE == queueState.ToString());

            var entity = new NOTIFICATION_QUEUE();
            entity.QUEUEID = context.Database.SqlQuery<decimal>("SELECT SEQ_NOTIFICATION_QUEUEID.NEXTVAL FROM DUAL").FirstOrDefault().ToInt();
            entity.TYPETEMPLATEID = typeTemplateId;
            entity.EQUITYHOLDERID = equityHolderId;
            entity.QUEUESTATEID = queuestatus.QUEUESTATEID;
            entity.QUEUETIMESTAMP = DateTime.Now;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.TRANSACTIONID = transactionId;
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
                    .Include(n => n.EMS_EQUITYHOLDER.BS__EMS_COMPANY)
                    .Include(n => n.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE)
                    .FirstOrDefault(n => n.QUEUEID == queueId);

                if (entity != null
                    && entity.EMS_EQUITYHOLDER != null
                    && !string.IsNullOrWhiteSpace(entity.EMS_EQUITYHOLDER.EMAILADDRESS)
                    && entity.NOTIFICATION_TYPE_TEMPLATE != null
                    && entity.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE != null
                    && entity.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE != null
                    && entity.EMS_EQUITYHOLDER.BS__EMS_COMPANY != null
                    && (entity.QUEUESTATEID == notificationQueueStateIdReady || entity.QUEUESTATEID == notificationQueueStateIdImmediate))
                {
                    var companyId = entity.EMS_EQUITYHOLDER.COMPANYID.Value.ToInt();
                    Partner partner;
                    if (IsFeatureEnabled(entity.TYPETEMPLATEID, entity.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE?.NOTIFICATION_GROUP?.FEATUREID,
                        entity.EMS_EQUITYHOLDER.BS__EMS_COMPANY.COMPANYID, entity.EMS_EQUITYHOLDER.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER, out partner))
                    {
                        if (partner != null)
                        {
                            var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(partner.Id);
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
            var runTime = DateTime.Now;
            try
            {
                foreach (var (id, companyId, partner, typeTemplateId, lastRun, sendAfter) in GetValidAutomations())
                {
                    try
                    {
                        foreach (var (EquityHolderId, TransactionId) in _notificationQualifierRepository.GetQualifiedEquityHolderIds(companyId, typeTemplateId, lastRun, partner))
                        {
                            QueueNewNotification(typeTemplateId, EquityHolderId, NotificationQueueState.Queued, null, false, sendAfter, TransactionId);
                        }
                        var enitity = _notificationDal.GetNotificationAutomationById(id);
                        if (enitity != null) enitity.LASTRUN = runTime;
                        context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        log.Error($"Hangfire: Unable to queue notification items (Company ID: {companyId}, Type Template ID: {typeTemplateId})", ex);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Hangfire: Unable to queue notification items", ex);
            }
        }

        private IEnumerable<(decimal id, decimal companyId, Partner partner, decimal typeTemplateId, DateTime lastRun, DateTime sendAfter)> GetValidAutomations()
        {
            DateTime? nextRunTime;
            var nextRunTimeCache = new Dictionary<decimal, DateTime?>();
            Partner partner;
            var partnerScheduleIdCache = new Dictionary<int, IDictionary<decimal, IEnumerable<decimal>>>();
            IEnumerable<decimal> scheduleIds;

            foreach (var entity in _notificationDal.GetNotificationAutomationEnabled())
            {
                partner = null;
                if (!IsFeatureEnabled(entity.TYPETEMPLATEID, entity.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE?.NOTIFICATION_GROUP?.FEATUREID, entity.COMPANYID, entity.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER, out partner))
                {
                    log.Warn($"Feature is disabled. Notification automation skipped (Notification Automation ID: {entity.NOTIFICATIONAUTOMATIONID}).");
                    continue;
                }

                scheduleIds = Enumerable.Empty<decimal>();
                if (entity.NOTIFICATION_SCHEDULE != null && entity.NOTIFICATION_SCHEDULE.Any())
                {
                    scheduleIds = entity.NOTIFICATION_SCHEDULE.Select(x => x.SCHEDULEID);
                }
                else if (partner != null)
                {
                    if (!partnerScheduleIdCache.ContainsKey(partner.Id))
                    {
                        //Cache the list of schedule IDs for each partner notification type template ID.
                        //Prevents unnecessary calls to the database.  The total number of schedule IDs for a partner should be relatively small.
                        partnerScheduleIdCache.Add(partner.Id, _notificationDal.GetPartnerNotificationSchedulesIdsForTypeTemplateIds(partner.Id));
                    }
                    if (partnerScheduleIdCache[partner.Id].ContainsKey(entity.TYPETEMPLATEID))
                    {
                        scheduleIds = partnerScheduleIdCache[partner.Id][entity.TYPETEMPLATEID];
                    }
                }

                nextRunTime = null;
                foreach (var scheduleId in scheduleIds)
                {
                    if (!nextRunTimeCache.ContainsKey(scheduleId))
                    {
                        //Cache the next runtime for the schedule ID to prevent unnecessary calls to the DB.
                        nextRunTimeCache.Add(scheduleId, _notificationDal.FEmsGetScheduledTime_FirstOrDefault(scheduleId));
                    }
                    if (!nextRunTime.HasValue || nextRunTime.Value > nextRunTimeCache[scheduleId])
                    {
                        nextRunTime = nextRunTimeCache[scheduleId];
                    }
                }
                if (!nextRunTime.HasValue)
                {
                    log.Warn($"Next run time not found. Notification automation skipped (Notification Automation ID: {entity.NOTIFICATIONAUTOMATIONID}).");
                    continue;
                }

                yield return (entity.NOTIFICATIONAUTOMATIONID, entity.COMPANYID, partner, entity.TYPETEMPLATEID, entity.LASTRUN ?? DateTime.Today, nextRunTime.Value);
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

        private bool IsFeatureEnabled(decimal typeTemplateId, decimal? featureId, decimal companyId, decimal? dedicatedFixBrokerId, out Partner partner)
        {
            var isPartnerTemplate = _partnerIntegrationRepository.TryGetNotificationPartnerId(typeTemplateId, out partner);
            if (featureId.HasValue)
            {
                var isFeatureEnabledResult = _featureRepository.IsFeatureEnabled(featureId.Value, companyId.ToInt());
                bool isFeatureEnabled = isFeatureEnabledResult != null &&
                    isFeatureEnabledResult.Feature != null &&
                    isFeatureEnabledResult.Enabled;

                if (!isFeatureEnabled)
                {
                    log.Warn($"Feature not enabled for company (Feature ID: {isFeatureEnabledResult.Feature.Id}, Company ID: {companyId}).");
                    return false;
                }
                if (isFeatureEnabledResult.IsPartnerFeature)
                {
                    if (!isPartnerTemplate)
                    {
                        log.Warn($"Feature is a partner feature but the notification type template is not associated to a partner (Feature ID: {isFeatureEnabledResult.Feature.Id}, Type Template ID: {typeTemplateId}, Company ID: {companyId}).");
                        return false;
                    }
                    if (!isFeatureEnabledResult.PartnerIds.Contains(partner.Id))
                    {
                        log.Warn($"The partner associated to the notification type template is not associated to the feature (Partner ID: {partner.Id}, Feature ID: {isFeatureEnabledResult.Feature.Id}, Type Template ID: {typeTemplateId}, Company ID: {companyId}).");
                        return false;
                    }
                    if (isFeatureEnabledResult.Feature.RequiresDedicatedFixBroker)
                    {
                        if (!dedicatedFixBrokerId.HasValue)
                        {
                            log.Warn($"Company has no dedicated FIX broker configured which is required by the feature (Feature ID: {isFeatureEnabledResult.Feature.Id}, Type Template ID: {typeTemplateId}, Company ID: {companyId}).");
                            return false;
                        }
                        if (dedicatedFixBrokerId.Value != partner.CompanyId)
                        {
                            log.Warn($"Company's configured dedicated FIX broker does not match the partner (Partner ID: {partner.Id}, Feature ID: {isFeatureEnabledResult.Feature.Id}, Type Template ID: {typeTemplateId}, Company ID: {companyId}).");
                            return false;
                        }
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
            var configuration = new AutomatedNotificationConfiguration();

            var featureTranslator = new FeatureCodeEnumTranslator();
            var onboardingFeatureCode = featureTranslator.TranslateFeatureCode(FeatureCode.Onboarding);
            var isOnboardingFeatureEnabled = _featureRepository.IsFeatureEnabled(onboardingFeatureCode, companyId).Enabled;

            if (isOnboardingFeatureEnabled) {
                var notificationTypeEntities = context.NOTIFICATION_TYPES.AsNoTracking()
                    .Join(context.NOTIFICATION_TYPE_TEMPLATES,
                        nt => nt.TYPEID,
                        ntt => ntt.TYPEID,
                        (nt, ntt) => new
                                     {
                                         NotificationType = nt,
                                         TemplateId = ntt.TEMPLATEID,
                                         TypeTemplateId = ntt.TYPETEMPLATEID
                                     })
                    .LeftJoin(context.NOTIFICATION_AUTOMATIONS,
                        jt => jt.TypeTemplateId,
                        na => na.TYPETEMPLATEID,
                        (jt, na) => new
                                    {
                                        Description = jt.NotificationType.DESCRIPTION,
                                        Name = jt.NotificationType.NAME,
                                        NotificationAutomation = na,
                                        jt.TemplateId,
                                        TypeCode = jt.NotificationType.TYPECODE,
                                        TypeId = jt.NotificationType.TYPEID,
                                        jt.TypeTemplateId
                                    })
                    .Where(n => n.NotificationAutomation == null || n.NotificationAutomation.COMPANYID == companyId)
                    .ToList();

                // TODO change to eliminate foreach loop; use .AddRange with LINQ
                foreach (var entity in notificationTypeEntities) {
                    configuration.OnboardingNotifications
                        .Add(new NotificationConfiguration
                             {
                                 AutomationId = entity.NotificationAutomation?.NOTIFICATIONAUTOMATIONID.ToInt(),
                                 Description = entity.Description,
                                 Label = entity.Name,
                                 TypeId = entity.TypeId.ToInt(),
                                 TypeTemplateId = entity.TypeTemplateId.ToInt(),
                                 Value = entity.NotificationAutomation != null &&
                                         "Y".Equals(entity.NotificationAutomation.ENABLED, StringComparison.OrdinalIgnoreCase)
                             });
                }

                //IQueryable<NOTIFICATION_AUTOMATION> entities = context.NOTIFICATION_AUTOMATIONS
                //    .Include(n => n.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE)
                //    .Where(a => a.COMPANYID == companyId &&
                //                a.ENABLED == "Y" &&
                //                a.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE.ToUpper() == onboardingNotificationTypeCode.ToUpper());
                
                //automatedNotificationConfiguration.OnboardingNotificationType = new NotificationConfiguration();
                //automatedNotificationConfiguration.OnboardingNotificationType.Label = "Automatic Onboarding notifications for company";
                //automatedNotificationConfiguration.OnboardingNotificationType.Value = entities.Count() > 0 ? true : false;
                //automatedNotificationConfiguration.OnboardingNotificationType.Description = "Initial onboarding notifications are sent to eligible participants automatically on a fixed schedule";
            } else {
                log.Info($"Tried to access a feature flagged item for company ID '{companyId}'");
            }

            return configuration;
        }

        private IQueryable<NotificationSetting> GetAutomatedNotificationSettingsQuery(int companyId, bool isReadOnlyQuery = true)
        {
            var baseQuery = isReadOnlyQuery ? context.NOTIFICATION_TYPES.AsNoTracking() : context.NOTIFICATION_TYPES;

            return baseQuery.Join(context.NOTIFICATION_TYPE_TEMPLATES,
                    nt => nt.TYPEID,
                    ntt => ntt.TYPEID,
                    (nt, ntt) => new
                                 {
                                     NotificationType = nt,
                                     TemplateId = ntt.TEMPLATEID,
                                     TypeTemplateId = ntt.TYPETEMPLATEID
                                 })
                .LeftJoin(context.NOTIFICATION_AUTOMATIONS,
                    jt => jt.TypeTemplateId,
                    na => na.TYPETEMPLATEID,
                    (jt, na) => new NotificationSetting
                                {
                                    Description = jt.NotificationType.DESCRIPTION,
                                    Name = jt.NotificationType.NAME,
                                    NotificationAutomation = na,
                                    TemplateId = jt.TemplateId,
                                    TypeCode = jt.NotificationType.TYPECODE,
                                    TypeId = jt.NotificationType.TYPEID,
                                    TypeTemplateId = jt.TypeTemplateId
                                })
                .Where(n => n.NotificationAutomation == null || n.NotificationAutomation.COMPANYID == companyId);
        }

        private IQueryable<NotificationSettingEntities> GetAutomatedNotificationSettingEntities(int companyId, bool isReadOnlyQuery = true)
        {
            var baseQuery = isReadOnlyQuery ? context.NOTIFICATION_TYPES.AsNoTracking() : context.NOTIFICATION_TYPES;

            return baseQuery.Join(context.NOTIFICATION_TYPE_TEMPLATES,
                    nt => nt.TYPEID,
                    ntt => ntt.TYPEID,
                    (nt, ntt) => new
                                 {
                                     NotificationType = nt,
                                     NotificationTypeTemplate = ntt
                                 })
                .LeftJoin(context.NOTIFICATION_AUTOMATIONS,
                    jt => jt.NotificationTypeTemplate.TYPETEMPLATEID,
                    na => na.TYPETEMPLATEID,
                    (jt, na) => new NotificationSettingEntities
                                {
                                    NotificationAutomation = na,
                                    NotificationType = jt.NotificationType,
                                    NotificationTypeTemplate = jt.NotificationTypeTemplate
                                })
                .Where(ne => ne.NotificationAutomation == null || ne.NotificationAutomation.COMPANYID == companyId);
        }

        private class NotificationSettingEntities
        {
            public NOTIFICATION_TYPE NotificationType { get; set; }
            public NOTIFICATION_TYPE_TEMPLATE NotificationTypeTemplate { get; set; }
            public NOTIFICATION_AUTOMATION NotificationAutomation { get; set; }
        }

        private class NotificationSetting
        {
            public string Description { get; set; }
            public string Name { get; set; }
            public NOTIFICATION_AUTOMATION NotificationAutomation { get; set; }
            public decimal? TemplateId { get; set; }
            public string TypeCode { get; set; }
            public decimal TypeId { get; set; }
            public decimal TypeTemplateId { get; set; }
        }

        private static NOTIFICATION_AUTOMATION GetNotificationAutomationEntity(int automationId,
            IEnumerable<NotificationSettingEntities> entities)
        {
            return entities.Where(ne => ne.NotificationAutomation != null &&
                                        ne.NotificationAutomation.NOTIFICATIONAUTOMATIONID == automationId)
                .Select(ne => ne.NotificationAutomation)
                .FirstOrDefault();
        }

        public virtual async Task<ISaveResult> UpdateCompanyAutomatedNotificationSettings(AutomatedNotificationConfiguration configuration,
            int companyId, CancellationToken token)
        {
            var result = new SaveResult();

            var featureTranslator = new FeatureCodeEnumTranslator();
            var onboardingFeatureCode = featureTranslator.TranslateFeatureCode(FeatureCode.Onboarding);
            var isOnboardingFeatureEnabled = _featureRepository.IsFeatureEnabled(onboardingFeatureCode, companyId).Enabled;

            var entities = await GetAutomatedNotificationSettingEntities(companyId, false)
                .ToListAsync(token);

            foreach (var onboardingNotification in configuration.OnboardingNotifications) {
                var entityToUpdate = onboardingNotification.AutomationId.HasValue
                    ? GetNotificationAutomationEntity(onboardingNotification.AutomationId.Value, entities)
                    : null;

                if (entityToUpdate == null) {
                    // Create a new entity
                    var newId = (await context.Database
                        .SqlQuery<decimal>("SELECT SEQ_NOTIFICATION_AUTOMATION.NEXTVAL FROM DUAL")
                        .FirstOrDefaultAsync(token))
                        .ToInt();

                    result.CreatedIds.Add(newId);

                    context.NOTIFICATION_AUTOMATIONS.Add(new NOTIFICATION_AUTOMATION
                                                         {
                                                             COMPANYID = companyId,
                                                             ENABLED = isOnboardingFeatureEnabled && onboardingNotification.Value
                                                                 ? "Y"
                                                                 : "N",
                                                             NOTIFICATIONAUTOMATIONID = newId,
                                                             TYPETEMPLATEID = onboardingNotification.TypeTemplateId
                                                         });
                } else {
                    // Update the existing entity
                    entityToUpdate.ENABLED = isOnboardingFeatureEnabled && onboardingNotification.Value ? "Y" : "N";
                }
            }

            result.RecordsChanged += await context.SaveChangesAsync(token);
            return result;
        }

        public ISaveResult UpdateAutomatedNotificationsConfiguration(AutomatedNotificationConfiguration automatedNotificationConfiguration,
            int companyId)
        {
            var result = new SaveResult();

            //setup translator
            var translator = new NotificationEnumTranslator();
            //var featureTranslator = new FeatureCodeEnumTranslator();

            var onboardingNotificationTypeCode = translator.TranslateNotificationTypeCode(NotificationTypeCode.OnBoardingIntro);
            var isOnboardingFeatureEnabled = _featureRepository.IsFeatureEnabled(onboardingNotificationTypeCode, companyId).Enabled;

            if (isOnboardingFeatureEnabled) {
                var notificationEntities = GetAutomatedNotificationSettingsQuery(companyId, false).ToList();

                //var entities = context.NOTIFICATION_AUTOMATIONS
                //    .Include(n => n.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE)
                //    .Where(a => a.COMPANYID == companyId &&
                //                onboardingNotificationTypeCode.Equals(a.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE))
                //    .ToList();

                if (notificationEntities.Count == 0)
                {
                    NOTIFICATION_TYPE_TEMPLATE notificationTypeTemplate = context.NOTIFICATION_TYPE_TEMPLATES
                        .First(n => n.NOTIFICATION_TYPE.TYPECODE == onboardingNotificationTypeCode);
                        //.FirstOrDefault(n => n.NOTIFICATION_TYPE.TYPECODE == onboardingNotificationTypeCode);

                    //NOTIFICATION_AUTOMATION entity = new NOTIFICATION_AUTOMATION
                    //                                 {
                    //                                     COMPANYID = companyId,
                    //                                     ENABLED = "Y",
                    //                                     NOTIFICATIONAUTOMATIONID = context.Database
                    //                                         .SqlQuery<decimal>("SELECT SEQ_NOTIFICATION_AUTOMATION.NEXTVAL FROM DUAL")
                    //                                         .FirstOrDefault()
                    //                                         .ToInt(),
                    //                                     TYPETEMPLATEID = notificationTypeTemplate.TYPETEMPLATEID
                    //                                 };

                    context.NOTIFICATION_AUTOMATIONS.Add(new NOTIFICATION_AUTOMATION
                                                         {
                                                             COMPANYID = companyId,
                                                             ENABLED = "Y",
                                                             NOTIFICATIONAUTOMATIONID = context.Database
                                                                 .SqlQuery<decimal>("SELECT SEQ_NOTIFICATION_AUTOMATION.NEXTVAL FROM DUAL")
                                                                 .FirstOrDefault()
                                                                 .ToInt(),
                                                             TYPETEMPLATEID = notificationTypeTemplate.TYPETEMPLATEID
                                                         });
                }
                else
                {
                    //notificationEntities
                    //    .ForEach(na => na.ENABLED = automatedNotificationConfiguration.OnboardingNotificationType.Value ? "Y" : "N");
                    //if (automatedNotificationConfiguration.OnboardingNotificationType.Value == true)
                    //{
                    //    notificationEntities.ForEach(n => n.ENABLED = "Y");
                    //}
                    //else
                    //{
                    //    notificationEntities.ForEach(n => n.ENABLED = "N");
                    //}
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
