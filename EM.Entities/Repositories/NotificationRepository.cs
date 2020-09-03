using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Notifications;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.PartnerIntegration;
using EM.BusinessLogic.TokenStore.Enums;
using EM.Entities.Awards;
using EM.Entities.CompanyContacts;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Helpers;
using EM.Entities.Notifications;
using EM.Entities.Results;
using EM.Entities.Securities;
using EM.Utilities.Extensions;
using LinqKit;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class NotificationRepository : SessionInfoRepository, INotificationRepository
    {
        private const string CopyrightYearPlaceholderToken = "CopyrightYear";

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
                    QueueNewNotification(typeTemplateId, NotificationQueueType.EquityHolderId, equityHolderId, NotificationQueueState.Queued, isManual, sendAfter);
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
                    var queueId = QueueNewNotification(typeTemplateId.Value, NotificationQueueType.EquityHolderId, participantData.equityHolderId, NotificationQueueState.Queued, isManual, DateTime.Now);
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

        public IEnumerable<(decimal entityId, decimal? queueid, bool successful)> QueueNotification(decimal companyId, IEnumerable<(NotificationTypeCode notificationTypeCode, NotificationQueueType notificationQueueType, decimal entityId)> entities, bool useDefaultIfAutomationNotFound)
        {
            var cache = new Dictionary<NotificationTypeCode, (decimal? typeTemplateId, DateTime? sendAfter, bool successfull)>();
            (decimal? typeTemplateId, DateTime? sendAfter, bool successfull) cacheEntry;
            decimal queueId;
            var result = new List<(decimal entityId, decimal? queueid, bool successful)>();
            foreach (var (notificationTypeCode, notificationQueueType, entityId) in entities)
            {
                try
                {
                    if (!cache.ContainsKey(notificationTypeCode))
                    {
                        #region Cache company notification type code information since it is common for all related entities
                        NOTIFICATION_TYPE_TEMPLATE typeTemplate;
                        Partner typeTemplatePartner;
                        decimal? companyDedicatedFixbroker;
                        DateTime sendAfter = DateTime.Now;
                        var typeCode = _notificationEnumTranslator.TranslateNotificationTypeCode(notificationTypeCode);
                        var automations = _notificationDal.GetNotificationAutomations(companyId, typeCode).ToList();
                        var count = automations.Count();
                        if (count < 0 || count > 1)
                        {
                            log.Error($"Invalid notification automation (Company ID: {companyId}, Type Code: {notificationTypeCode}).");
                            cache.Add(notificationTypeCode, (null, null, false));
                            result.Add((entityId, null, false));
                            continue;
                        }
                        if (count == 0)
                        {
                            if (!useDefaultIfAutomationNotFound)
                            {
                                log.Error($"Notification automation not found (Company ID: {companyId}, Type Code: {notificationTypeCode}).");
                                cache.Add(notificationTypeCode, (null, null, false));
                                result.Add((entityId, null, false));
                                continue;
                            }
                            var defaultTypeTemplates = _notificationDal.GetDefaultNotificationTypeTemplates(typeCode).ToList();
                            if (defaultTypeTemplates.Count() != 1)
                            {
                                log.Error($"Invalid default notification type template (Company ID: {companyId}, Type Code: {notificationTypeCode}).");
                                cache.Add(notificationTypeCode, (null, null, false));
                                result.Add((entityId, null, false));
                                continue;
                            }
                            typeTemplate = defaultTypeTemplates[0];
                            _partnerIntegrationRepository.TryGetNotificationPartnerId(typeTemplate.TYPETEMPLATEID, out typeTemplatePartner);
                            var id = _companyRepository.GetCompanyById(companyId.ToInt()).DedicatedFixBrokerId;
                            companyDedicatedFixbroker = id <= 0 ? (decimal?)null : id;
                        }
                        else
                        {
                            if (!"Y".Equals(automations[0].ENABLED, StringComparison.OrdinalIgnoreCase))
                            {
                                log.Warn($"Notification automation disabled (Company ID: {companyId}, Type Code: {notificationTypeCode}).");
                                cache.Add(notificationTypeCode, (null, null, false));
                                result.Add((entityId, null, false));
                                continue;
                            }
                            typeTemplate = automations[0].NOTIFICATION_TYPE_TEMPLATE;
                            companyDedicatedFixbroker = automations[0].BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER;

                            _partnerIntegrationRepository.TryGetNotificationPartnerId(typeTemplate.TYPETEMPLATEID, out typeTemplatePartner);

                            var scheduleIds = Enumerable.Empty<decimal>();
                            if (automations[0].NOTIFICATION_SCHEDULE != null && automations[0].NOTIFICATION_SCHEDULE.Any())
                            {
                                scheduleIds = automations[0].NOTIFICATION_SCHEDULE.Select(x => x.SCHEDULEID);
                            }
                            else if (typeTemplatePartner != null)
                            {
                                var partnerScheduleIds = _notificationDal.GetPartnerNotificationSchedulesIdsForTypeTemplateIds(typeTemplatePartner.Id);
                                if (partnerScheduleIds.ContainsKey(automations[0].TYPETEMPLATEID))
                                {
                                    scheduleIds = partnerScheduleIds[automations[0].TYPETEMPLATEID];
                                }
                            }

                            DateTime? nextRunTime = null;
                            foreach (var scheduleId in scheduleIds)
                            {
                                var scheduleNextRunTime = _notificationDal.FEmsGetScheduledTime_FirstOrDefault(scheduleId);
                                if (scheduleNextRunTime.HasValue && (!nextRunTime.HasValue || nextRunTime.Value > scheduleNextRunTime.Value))
                                {
                                    nextRunTime = scheduleNextRunTime;
                                }
                            }
                            if (!nextRunTime.HasValue)
                            {
                                log.Error($"Next run time not found. (Notification Automation ID: {automations[0].NOTIFICATIONAUTOMATIONID}).");
                                cache.Add(notificationTypeCode, (null, null, false));
                                result.Add((entityId, null, false));
                                continue;
                            }
                            sendAfter = nextRunTime.Value;
                        }

                        var featureIds = typeTemplate.NOTIFICATION_TYPE.NOTIFICATION_TYPE_GROUPS == null ? Enumerable.Empty<decimal>() :
                            typeTemplate.NOTIFICATION_TYPE.NOTIFICATION_TYPE_GROUPS
                                .Where(x => x.NOTIFICATION_GROUP.NotificationGroupType == NotificationGroupType.Feature && x.NOTIFICATION_GROUP.ENTITYID.HasValue)
                                .Select(x => x.NOTIFICATION_GROUP.ENTITYID.Value).ToList();
                        foreach (var featureId in featureIds)
                        {
                            if (!IsFeatureEnabled(typeTemplate.TYPETEMPLATEID, featureId, companyId, companyDedicatedFixbroker, typeTemplatePartner))
                            {
                                log.Warn($"Notification feature not enabled (Company ID: {companyId}, Type Code: {notificationTypeCode}).");
                                cache.Add(notificationTypeCode, (null, null, false));
                                result.Add((entityId, null, false));
                                continue;
                            }
                        }
                        cache.Add(notificationTypeCode, (typeTemplate.TYPETEMPLATEID, sendAfter, true));
                        #endregion
                    }

                    cacheEntry = cache[notificationTypeCode];
                    if (!cacheEntry.successfull)
                    {
                        result.Add((entityId, null, false));
                        continue;
                    }

                    queueId = QueueNewNotification(cacheEntry.typeTemplateId.Value, notificationQueueType, entityId, NotificationQueueState.Queued, false, cacheEntry.sendAfter);

                    context.SaveChanges();
                    result.Add((entityId, queueId, true));
                }
                catch (Exception ex)
                {
                    log.Error($"Queue notification exception (Company ID: {companyId}, Type Code: {notificationTypeCode}, Queue Type: {notificationQueueType}, Entity ID: {entityId}).", ex);
                    result.Add((entityId, null, false));
                }
            }
            return result;
        }

        public ISaveResult QuickSendNotification(int equityHolderId, int typeTemplateId, bool isManual, DateTime? sendAfter)
        {
            var result = new SaveResult();
            var queueId = QueueNewNotification(typeTemplateId, NotificationQueueType.EquityHolderId, equityHolderId, NotificationQueueState.Immediate, isManual, sendAfter);
            result.RecordsChanged = context.SaveChanges();

            ProcessNotificationQueueItemsAsync(new List<int> { queueId.ToInt() }).Wait();

            return result;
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

        private decimal QueueNewNotification(decimal typeTemplateId, NotificationQueueType notificationQueueType, decimal entityId, NotificationQueueState queueState, bool isManual, DateTime? sendAfter)
        {
            var queuestatus = context.NOTIFICATION_QUEUE_STATES.FirstOrDefault(x => x.QUEUESTATECODE == queueState.ToString());

            var entity = new NOTIFICATION_QUEUE();
            entity.QUEUEID = context.GetSequence("seq_notification_queueid").GetNextVal();
            entity.TYPETEMPLATEID = typeTemplateId;
            entity.QUEUESTATEID = queuestatus.QUEUESTATEID;
            entity.QUEUETIMESTAMP = DateTime.Now;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.NotificationQueueType = notificationQueueType;
            entity.ENTITYID = entityId;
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
            return entity.QUEUEID;
        }

        private void AddReplacementDictionaryValuesForEquityHolder(Dictionary<string, string> dictionary, decimal? equityHolderId, decimal companyId)
        {
            if (dictionary == null)
            {
                dictionary = new Dictionary<string, string>();
            }
            if (equityHolderId.HasValue)
            {
                try
                {
                    var equityHolder = _equityHolderRepository.FindById(equityHolderId.Value.ToInt(), companyId.ToInt(), DateTime.Today);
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
        }

        private void AddReplacementDictionaryValuesForCompany(Dictionary<string, string> dictionary, decimal companyId)
        {
            if (dictionary == null)
            {
                dictionary = new Dictionary<string, string>();
            }
            try
            {
                var company = _companyRepository.GetCompanyById(companyId.ToInt());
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

        private static void AddReplacementDictionaryValuesForCopyrightYear(IEnumerable<string> placeholders,
            IDictionary<string, string> replacementDictionary)
        {
            if (replacementDictionary == null) {
                replacementDictionary = new Dictionary<string, string>();
            }

            if (!placeholders.Any(p => p.Equals(CopyrightYearPlaceholderToken, StringComparison.Ordinal))) {
                return;
            }

            var copyrightYear = DateTime.Now.Year.ToString(CultureInfo.CurrentCulture);
            replacementDictionary.Add(CopyrightYearPlaceholderToken, copyrightYear);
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

        public async Task ProcessNotificationQueueItemsAsync(List<int> queueIds)
        {
            //Retrieve schema properties
            string sendgridSandboxMode = context.EMS_SCHEMA_PROPERTIES.FirstOrDefault(a => a.NAME.ToUpper() == "SENDGRID_SANDBOXMODE")?.VALUE;
            var inSandboxMode = string.IsNullOrWhiteSpace(sendgridSandboxMode) || sendgridSandboxMode.ToUpper() == "ON";
            string sendgridApiKey = context.EMS_SCHEMA_PROPERTIES.FirstOrDefault(a => a.NAME.ToUpper() == "SENDGRID_APIKEY")?.VALUE;

            if (string.IsNullOrWhiteSpace(sendgridApiKey))
            {
                log.Error("Schema properties not configured correctly for processing notification queue record");
            }

            string notificationQueueStateReadyString = _notificationEnumTranslator.TranslateNotificationQueueState(NotificationQueueState.Ready).ToUpper();
            string notificationQueueStateImmediateString = _notificationEnumTranslator.TranslateNotificationQueueState(NotificationQueueState.Immediate).ToUpper();

            //Need this for double checking re-entrance before processing the item
            decimal notificationQueueStateIdReady = context.NOTIFICATION_QUEUE_STATES.Where(n => n.QUEUESTATECODE.ToUpper() == notificationQueueStateReadyString).FirstOrDefault().QUEUESTATEID;
            decimal notificationQueueStateIdImmediate = context.NOTIFICATION_QUEUE_STATES.Where(n => n.QUEUESTATECODE.ToUpper() == notificationQueueStateImmediateString).FirstOrDefault().QUEUESTATEID;

            IEnumerable<Task> tasks = queueIds.Select(q => ProcessNotificationQueueItemAsync(q, notificationQueueStateIdReady, notificationQueueStateIdImmediate, sendgridApiKey, inSandboxMode));
            await Task.WhenAll(tasks);
        }

        private async Task ProcessNotificationQueueItemAsync(int queueId, decimal notificationQueueStateIdReady, decimal notificationQueueStateIdImmediate, string sendgridApiKey, bool inSandboxMode)
        {
            try
            {
                var entity = _notificationDal.GetQueueData(
                        queueId,
                        EnvelopeRecipientCompanyContactToEntityData(),
                        EnvelopeRecipientEquityHolderToEntityData(),
                        EnvelopeRecipientExerciseToEntityData(),
                        EnvelopeRecipientRsAwardToEntityData(),
                        EnvelopeRecipientSecurityIssueToEntityData(),
                        EnvelopeRecipientSeedCapitalIssueToEntityData(),
                        EnvelopeRecipientStockOptionToEntityData(),
                        EnvelopeRecipientDefaultToEntityData(),
                        EquityHolderToEntityData(),
                        GrantToEntityData(),
                        RsAwardToEntityData()
                    );

                if (entity == null)
                {
                    log.Warn($"Queue entity data not found (Queue ID: {queueId}).");
                    LogQueueItemProcessingFailure(queueId);
                    return;
                }

                if (entity.QueueStateId != notificationQueueStateIdReady && entity.QueueStateId != notificationQueueStateIdImmediate)
                {
                    log.Warn($"Invalid queue state (Queue ID: {queueId}, State ID: {entity.QueueStateId}).");
                    LogQueueItemProcessingFailure(queueId);
                    return;
                }

                if (!entity.CompanyId.HasValue)
                {
                    log.Warn($"Unable to determine the company ID from the queue record (Queue ID: {queueId}).");
                    LogQueueItemProcessingFailure(queueId);
                    return;
                }

                var featureIds = _notificationDal.GetQueueRecordFeatureIds(queueId);

                Partner partner = null;
                Partner typeTemplatePartner;
                var typeTemplatePartners = new Dictionary<decimal, Partner>();
                foreach (var featureId in featureIds)
                {
                    if (!typeTemplatePartners.ContainsKey(entity.TypeTemplateId))
                    {
                        var isPartnerTemplate = _partnerIntegrationRepository.TryGetNotificationPartnerId(entity.TypeTemplateId, out Partner tempPartner);
                        typeTemplatePartners.Add(entity.TypeTemplateId, tempPartner);
                    }
                    typeTemplatePartner = typeTemplatePartners[entity.TypeTemplateId];
                    if (typeTemplatePartner != null)
                    {
                        if (partner == null)
                        {
                            partner = typeTemplatePartner;
                        }
                        else if (partner.Id != typeTemplatePartner.Id)
                        {
                            log.Warn($"More than one partner association found (Queue ID: {queueId}).");
                            LogQueueItemProcessingFailure(queueId);
                            return;
                        }
                    }
                    if (!IsFeatureEnabled(entity.TypeTemplateId, featureId, entity.CompanyId.Value, entity.CompanyDedicatedFixBroker, typeTemplatePartner))
                    {
                        log.Warn($"The feature associated to the notification is disabled for the company (Queue ID: {queueId}).");
                        LogQueueItemProcessingFailure(queueId);
                        return;
                    }
                }

                var partnerDictionary = partner == null ? null : _partnerIntegrationRepository.GetPartnerDictionary(partner.Id);
                var config = GetNotificationConfiguration(queueId, entity.CompanyId.Value, partnerDictionary);

                Dictionary<string, string> replacementDictionary = new Dictionary<string, string>();

                AddReplacementDictionaryValuesForCompany(replacementDictionary, entity.CompanyId.Value);

                AddReplacementDictionaryValuesForEquityHolder(replacementDictionary, entity.EquityHolderId, entity.CompanyId.Value);

                var emailTemplate = new EmailTemplate()
                {
                    BodyTemplate = entity.Body,
                    SubjectTemplate = entity.Subject
                };

                var placeHolders = GetAllPlaceHolders(emailTemplate);

                AddReplacementDictionaryValuesForCopyrightYear(placeHolders, replacementDictionary);
                AddReplacementDictionaryValuesForPartner(placeHolders, replacementDictionary, partnerDictionary);
                AddReplacementDictionaryValuesForHexTokens(placeHolders, replacementDictionary, queueId, DateTime.Today.AddDays(config.HexadecimalTokenTimeToLiveMinutes), 3);
                AddReplacementDictionaryValuesForDigitTokens(placeHolders, replacementDictionary, queueId, DateTime.Now.AddMinutes(config.DigitTokenTimeToLiveMinutes), 3);

                RenderedEmail renderedEmail = RenderEmailTemplate(emailTemplate, replacementDictionary);

                Dictionary<string, string> certentIdentifierDictionary = GetCertentTrackingIdForOutboundEmail(queueId);

                if (inSandboxMode)
                {
                    //DEVNOTE: Adding the email details to log if sandbox mode is set to true. No reference to EM.Entites in EM.Business Logic
                    //This beats the separation of concerns but limited due to existing design.
                    LogSandBoxEmail(entity.EmailAddress, renderedEmail.Subject, renderedEmail.Body, config.SenderEmail, config.BccEmail);
                }

                bool result = await _sendgrid.SendEmail(entity.EmailAddress, renderedEmail, certentIdentifierDictionary, sendgridApiKey, config.SenderEmail, config.SenderName, config.BccEmail, config.Headers);

                if (result)
                {
                    LogEmailProviderAcceptance(queueId);
                    return;
                }
                else
                {
                    log.Warn($"Vendor send mail method returned a failure response (Queue ID: {queueId}).");
                }
            }
            catch (Exception ex)
            {
                log.Error($"Unable to process notification (Queue ID: {queueId}).", ex);
            }
            //log failure to queue state 
            LogQueueItemProcessingFailure(queueId);
        }

        private Configuration GetNotificationConfiguration(decimal queueId, decimal companyId, Dictionary<string, string> partnerDictionary)
        {
            var config = new Configuration(queueId, _notificationDal.GetDefaultNotificationConfiguration().ToDictionary(x => x.NAME, x => x.DEFAULTVALUE));
            if (partnerDictionary != null && partnerDictionary.Any())
            {
                if (partnerDictionary.ContainsKey("OB_NotifBccEmail")) config.SetBccEmail(queueId, partnerDictionary["OB_NotifBccEmail"]);
                if (partnerDictionary.ContainsKey("OB_NotifHeaders")) config.SetHeaders(queueId, partnerDictionary["OB_NotifHeaders"]);
                if (partnerDictionary.ContainsKey("OB_NotifSenderEmail")) config.SenderEmail = partnerDictionary["OB_NotifSenderEmail"];
                if (partnerDictionary.ContainsKey("OB_NotifSenderName")) config.SenderName = partnerDictionary["OB_NotifSenderName"];
                if (partnerDictionary.ContainsKey("OB_NotifTokenDigitTtlMinutes")) config.SetDigitTokenTimeToLiveMinutes(queueId, partnerDictionary["OB_NotifTokenDigitTtlMinutes"]);
                if (partnerDictionary.ContainsKey("OB_NotifTokenHexTtlDays")) config.SetDigitTokenTimeToLiveMinutes(queueId, partnerDictionary["OB_NotifTokenHexTtlDays"]);
            }

            var nameValues = _notificationDal.GetCompanyNotificationConfiguration(companyId).ToDictionary(x => x.NOTIFICATION_CONFIG_NAME.NAME, x => x.VALUE);
            if (nameValues != null && nameValues.Any())
            {
                if (nameValues.ContainsKey(Configuration.KEY_BCC_EMAIL)) config.SetBccEmail(queueId, nameValues[Configuration.KEY_BCC_EMAIL]);
                if (nameValues.ContainsKey(Configuration.KEY_DIGIT_TOKEN_TIME_TO_LIVE_MINUTES)) config.SetDigitTokenTimeToLiveMinutes(queueId, nameValues[Configuration.KEY_DIGIT_TOKEN_TIME_TO_LIVE_MINUTES]);
                if (nameValues.ContainsKey(Configuration.KEY_HEADERS)) config.SetHeaders(queueId, nameValues[Configuration.KEY_HEADERS]);
                if (nameValues.ContainsKey(Configuration.KEY_HEXADECIMAL_TOKEN_TIME_TO_LIVE_MINUTES)) config.SetDigitTokenTimeToLiveMinutes(queueId, nameValues[Configuration.KEY_HEXADECIMAL_TOKEN_TIME_TO_LIVE_MINUTES]);
                if (nameValues.ContainsKey(Configuration.KEY_SENDER_EMAIL)) config.SenderEmail = nameValues[Configuration.KEY_SENDER_EMAIL];
                if (nameValues.ContainsKey(Configuration.KEY_SENDER_NAME)) config.SenderName = nameValues[Configuration.KEY_SENDER_NAME];
            }

            return config;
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
                        foreach (var (notificationQueueType, entityId) in _notificationQualifierRepository.GetQualifiedEntityIds(companyId, typeTemplateId, lastRun, partner))
                        {
                            QueueNewNotification(typeTemplateId, notificationQueueType, entityId, NotificationQueueState.Queued, false, sendAfter);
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
            Partner typeTemplatePartner;
            var partnerScheduleIdCache = new Dictionary<int, IDictionary<decimal, IEnumerable<decimal>>>();
            IEnumerable<decimal> scheduleIds;
            var typeTemplatePartners = new Dictionary<decimal, Partner>();

            foreach (var entity in _notificationDal.GetNotificationAutomationEnabled())
            {
                if (!typeTemplatePartners.ContainsKey(entity.TYPETEMPLATEID))
                {
                    _partnerIntegrationRepository.TryGetNotificationPartnerId(entity.TYPETEMPLATEID, out Partner tempPartner);
                    typeTemplatePartners.Add(entity.TYPETEMPLATEID, tempPartner);
                }
                typeTemplatePartner = typeTemplatePartners[entity.TYPETEMPLATEID];
                var featureIds = entity.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NOTIFICATION_TYPE_GROUPS == null ? Enumerable.Empty<decimal>() :
                    entity.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NOTIFICATION_TYPE_GROUPS
                        .Where(x => x.NOTIFICATION_GROUP.NotificationGroupType == NotificationGroupType.Feature && x.NOTIFICATION_GROUP.ENTITYID.HasValue)
                        .Select(x => x.NOTIFICATION_GROUP.ENTITYID.Value).ToList();
                foreach (var featureId in featureIds)
                {
                    if (!IsFeatureEnabled(entity.TYPETEMPLATEID, featureId, entity.COMPANYID, entity.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER, typeTemplatePartner))
                    {
                        log.Warn($"Feature is disabled. Notification automation skipped (Notification Automation ID: {entity.NOTIFICATIONAUTOMATIONID}).");
                        continue;
                    }
                }

                scheduleIds = Enumerable.Empty<decimal>();
                if (entity.NOTIFICATION_SCHEDULE != null && entity.NOTIFICATION_SCHEDULE.Any())
                {
                    scheduleIds = entity.NOTIFICATION_SCHEDULE.Select(x => x.SCHEDULEID);
                }
                else if (typeTemplatePartner != null)
                {
                    if (!partnerScheduleIdCache.ContainsKey(typeTemplatePartner.Id))
                    {
                        //Cache the list of schedule IDs for each partner notification type template ID.
                        //Prevents unnecessary calls to the database.  The total number of schedule IDs for a partner should be relatively small.
                        partnerScheduleIdCache.Add(typeTemplatePartner.Id, _notificationDal.GetPartnerNotificationSchedulesIdsForTypeTemplateIds(typeTemplatePartner.Id));
                    }
                    if (partnerScheduleIdCache[typeTemplatePartner.Id].ContainsKey(entity.TYPETEMPLATEID))
                    {
                        scheduleIds = partnerScheduleIdCache[typeTemplatePartner.Id][entity.TYPETEMPLATEID];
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

                yield return (entity.NOTIFICATIONAUTOMATIONID, entity.COMPANYID, typeTemplatePartner, entity.TYPETEMPLATEID, entity.LASTRUN ?? DateTime.Today, nextRunTime.Value);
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

        private bool IsFeatureEnabled(decimal typeTemplateId, decimal? featureId, decimal companyId, decimal? dedicatedFixBrokerId, Partner typeTemplatePartner)
        {
            //var isPartnerTemplate = _partnerIntegrationRepository.TryGetNotificationPartnerId(typeTemplateId, out partner);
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
                    if (typeTemplatePartner == null)
                    {
                        log.Warn($"Feature is a partner feature but the notification type template is not associated to a partner (Feature ID: {isFeatureEnabledResult.Feature.Id}, Type Template ID: {typeTemplateId}, Company ID: {companyId}).");
                        return false;
                    }
                    if (!isFeatureEnabledResult.PartnerIds.Contains(typeTemplatePartner.Id))
                    {
                        log.Warn($"The partner associated to the notification type template is not associated to the feature (Partner ID: {typeTemplatePartner.Id}, Feature ID: {isFeatureEnabledResult.Feature.Id}, Type Template ID: {typeTemplateId}, Company ID: {companyId}).");
                        return false;
                    }
                    if (isFeatureEnabledResult.Feature.RequiresDedicatedFixBroker)
                    {
                        if (!dedicatedFixBrokerId.HasValue)
                        {
                            log.Warn($"Company has no dedicated FIX broker configured which is required by the feature (Feature ID: {isFeatureEnabledResult.Feature.Id}, Type Template ID: {typeTemplateId}, Company ID: {companyId}).");
                            return false;
                        }
                        if (dedicatedFixBrokerId.Value != typeTemplatePartner.CompanyId)
                        {
                            log.Warn($"Company's configured dedicated FIX broker does not match the partner (Partner ID: {typeTemplatePartner.Id}, Feature ID: {isFeatureEnabledResult.Feature.Id}, Type Template ID: {typeTemplateId}, Company ID: {companyId}).");
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        public void LogEmailProviderAcceptance(int queueId)
        {
            NOTIFICATION_QUEUE entity = context.NOTIFICATION_QUEUE.Where(n => n.QUEUEID == queueId).FirstOrDefault();
            string notificationQueueStateString = _notificationEnumTranslator.TranslateNotificationQueueState(NotificationQueueState.Sent).ToUpper();
            var notificationQueueStateId = context.NOTIFICATION_QUEUE_STATES.Where(n => n.QUEUESTATECODE.ToUpper() == notificationQueueStateString).FirstOrDefault().QUEUESTATEID;

            entity.QUEUESTATEID = notificationQueueStateId;
            entity.LASTMODDATETIME = DateTime.Now;
            context.SaveChanges();
        }

        public void LogQueueItemProcessingFailure(int queueId)
        {
            NOTIFICATION_QUEUE entity = context.NOTIFICATION_QUEUE.Where(n => n.QUEUEID == queueId).FirstOrDefault();
            string notificationQueueStateString = _notificationEnumTranslator.TranslateNotificationQueueState(NotificationQueueState.Failed).ToUpper();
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
            var queueData = context.NOTIFICATION_QUEUE
                .Where(x => x.QUEUEID == queueId)
                .Select(x => new
                {
                    x.NotificationQueueType,
                    x.ENTITYID,
                    x.NOTIFICATION_TYPE_TEMPLATE.TYPEID,
                    TokenGroupTypeIds = x.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NOTIFICATION_TYPE_GROUPS
                        .Where(y => y.NOTIFICATION_GROUP.NotificationGroupType == NotificationGroupType.Token)
                        .SelectMany(y => y.NOTIFICATION_GROUP.NOTIFICATION_TYPE_GROUPS)
                        .Select(y => y.TYPEID)
                })
                .FirstOrDefault();
            if (queueData == null)
            {
                throw new InvalidOperationException($"Notification queue record not found by ID (Queue ID: {queueId}).");
            }

            var revokeTokenIds = context.NOTIFICATION_TOKENS
                .Where(x => x.NOTIFICATION_QUEUE.NotificationQueueType == queueData.NotificationQueueType
                    && x.NOTIFICATION_QUEUE.ENTITYID == queueData.ENTITYID
                    && (x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.TYPEID == queueData.TYPEID
                        || queueData.TokenGroupTypeIds.Contains(x.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.TYPEID)))
                .Select(x => x.TOKENSTOREID).AsEnumerable();

            _tokenStore.RevokeTokens(revokeTokenIds);

            var entity = new NOTIFICATION_TOKEN
            {                
                NOTIFICATIONTOKENID = context.GetSequence("seq_notification_token").GetNextVal(),
                QUEUEID = queueId,
                TOKENSTOREID = tokenId
            };

            context.NOTIFICATION_TOKENS.Add(entity);
            context.SaveChanges();
        }

        public void ProcessNotificationQueueItems()
        {
            try
            {
                string notificationQueueStateString = _notificationEnumTranslator.TranslateNotificationQueueState(NotificationQueueState.Ready).ToUpper();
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
                string QueuedNotificationQueueStateString = _notificationEnumTranslator.TranslateNotificationQueueState(NotificationQueueState.Queued).ToUpper();
                decimal QueuedNotificationQueueStateId = context.NOTIFICATION_QUEUE_STATES.Where(n => n.QUEUESTATECODE.ToUpper() == QueuedNotificationQueueStateString).FirstOrDefault().QUEUESTATEID;
                string ReadyNotificationQueueStateString = _notificationEnumTranslator.TranslateNotificationQueueState(NotificationQueueState.Ready).ToUpper();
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
            var featureTranslator = new FeatureCodeEnumTranslator();
            var onboardingFeatureCode = featureTranslator.TranslateFeatureCode(FeatureCode.Onboarding);
            var isOnboardingFeatureEnabled = _featureRepository.IsFeatureEnabled(onboardingFeatureCode, companyId).Enabled;

            var onboardingNotifications = new List<NotificationConfiguration>();

            if (isOnboardingFeatureEnabled) {
                var notificationSettingEntities = GetAutomatedNotificationSettingsQuery(companyId)
                    .ToList();

                onboardingNotifications.AddRange(notificationSettingEntities
                    .Select(entity => new NotificationConfiguration
                                      {
                                          Description = entity.NotificationType.DESCRIPTION,
                                          Enabled = entity.NotificationAutomation != null &&
                                                    "Y".Equals(entity.NotificationAutomation.ENABLED, StringComparison.OrdinalIgnoreCase),
                                          Label = entity.NotificationType.NAME,
                                          TypeId = entity.NotificationType.TYPEID.ToInt(),
                                          TypeTemplateId = entity.NotificationTypeTemplate.TYPETEMPLATEID.ToInt()
                                      }));
            } else {
                log.Warn($"Tried to access a feature flagged item for company ID '{companyId}'");
            }

            return new AutomatedNotificationConfiguration {OnboardingNotifications = onboardingNotifications};
        }

        public ISaveResult UpdateAutomatedNotificationConfiguration(AutomatedNotificationConfiguration configuration, int companyId)
        {
            var result = new SaveResult();

            var featureTranslator = new FeatureCodeEnumTranslator();
            var onboardingFeatureCode = featureTranslator.TranslateFeatureCode(FeatureCode.Onboarding);
            var isOnboardingFeatureEnabled = _featureRepository.IsFeatureEnabled(onboardingFeatureCode, companyId).Enabled;

            var automationEntities = context.NOTIFICATION_AUTOMATIONS
                .Include(na => na.NOTIFICATION_TYPE_TEMPLATE)
                .Where(na => na.COMPANYID == companyId)
                .ToList();

            foreach (var onboardingNotification in configuration.OnboardingNotifications) {
                var notificationEnabled = isOnboardingFeatureEnabled && onboardingNotification.Enabled ? "Y" : "N";
                var notificationAutomationEntity = automationEntities
                    .FirstOrDefault(na => na.NOTIFICATION_TYPE_TEMPLATE.TYPEID == onboardingNotification.TypeId &&
                                          na.NOTIFICATION_TYPE_TEMPLATE.TYPETEMPLATEID == onboardingNotification.TypeTemplateId);

                if (notificationAutomationEntity == null) {
                    // Create a new notification automation entity/record
                    var newEntity = context.NOTIFICATION_AUTOMATIONS
                        .Add(new NOTIFICATION_AUTOMATION
                             {
                                 COMPANYID = companyId,
                                 ENABLED = notificationEnabled,
                                 NOTIFICATIONAUTOMATIONID = context.Database
                                     .SqlQuery<decimal>("SELECT SEQ_NOTIFICATION_AUTOMATION.NEXTVAL FROM DUAL")
                                     .FirstOrDefault(),
                                 TYPETEMPLATEID = onboardingNotification.TypeTemplateId
                             });

                    result.CreatedIds.Add(newEntity.NOTIFICATIONAUTOMATIONID.ToInt());
                } else if (!notificationAutomationEntity.ENABLED.Equals(notificationEnabled, StringComparison.Ordinal)) {
                    // Update the existing record if the "enabled" value has changed
                    notificationAutomationEntity.ENABLED = notificationEnabled;
                }
            }

            try {
                result.RecordsChanged += context.SaveChanges();
            } catch (Exception exception) {
                log.Error($"An error occurred saving changes to automated notification settings for company ID '{companyId}'", exception);
                result.Errors.Add("Failed to save notification settings");
                result.CreatedIds.Clear();
            }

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
                if (tokensSnapshot.MatchedActiveTokenIds.Any())
                {
                    result.TokenExists = true;
                    attemptedIds = tokensSnapshot.MatchedActiveTokenIds.AsEnumerable();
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
            if (notificationToken.EntityId.HasValue && notificationToken.EntityId.Value > 0)
            {
                var associatedTokens = GetNotificationEntityTokens(notificationToken.NotificationTypeCode, notificationToken.EntityId.Value, notificationToken.NotificationQueueType);
                var validEquityHolderTokens = associatedTokens.Intersect(tokensSnapshot.ValidTokenIds.AsEnumerable());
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
                attemptedIds = attemptedIds.Union(associatedTokens.Intersect(tokensSnapshot.ActiveTokenIds.AsEnumerable()));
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
                if (notificationToken.EntityId.HasValue && notificationToken.EntityId.Value > 0)
                {
                    attemptedIds = GetNotificationEntityTokens(notificationToken.NotificationTypeCode, notificationToken.EntityId.Value, notificationToken.NotificationQueueType).Intersect(tokensSnapshot.ActiveTokenIds.AsEnumerable());
                }
                if (!string.IsNullOrWhiteSpace(notificationToken.TokenValue))
                {
                    attemptedIds = attemptedIds.Union(tokensSnapshot.MatchedActiveTokenIds.AsEnumerable());
                }
                _tokenStore.IncrementTokenAttempts(attemptedIds);
            }
        }

        public IEnumerable<decimal> GetNotificationTypeFeatureIds(NotificationTypeCode notificationTypeCode)
        {
            var code = _notificationEnumTranslator.TranslateNotificationTypeCode(notificationTypeCode);
            return _notificationDal.GetFeatureIdsFromNotificationTypeCode(code).AsEnumerable();
        }

        public decimal? GetNotificationTypeTemplate(NotificationTypeCode notificationTypeCode, decimal companyId, decimal? partnerId)
        {
            var code = _notificationEnumTranslator.TranslateNotificationTypeCode(notificationTypeCode);
            var typeTemplates = _notificationDal.GetCompanyNotificationTypeTemplates(code, companyId).ToList();
            if (typeTemplates.Count <= 0)
            {
                if (partnerId.HasValue)
                {
                    typeTemplates = _notificationDal.GetPartnerNotificationTypeTemplates(code, partnerId.Value).ToList();
                    if (typeTemplates.Count <= 0)
                    {
                        typeTemplates = _notificationDal.GetDefaultNotificationTypeTemplateIds(code).ToList();
                    }
                }
            }
            if (typeTemplates.Count > 0)
            {
                if (typeTemplates.Count == 1)
                {
                    return typeTemplates[0];
                }
                throw new InvalidOperationException(
                    string.Format("Multiple notification type template IDs found (Type Code: {0}, Company ID: {1}{2}).",
                        code, companyId, partnerId.HasValue ? $", Partner ID: {partnerId.Value}" : string.Empty));
            }
            return null;
        }

        private IEnumerable<decimal> GetNotificationEntityTokens(NotificationTypeCode notificationTypeCode, decimal entityId, NotificationQueueType notificationQueueType)
        {
            var code = _notificationEnumTranslator.TranslateNotificationTypeCode(notificationTypeCode);
            return _notificationDal.GetNotificationEntityTokens(entityId, notificationQueueType,
                _notificationDal.GetEntityAssociatedNotificationTypIds(code, entityId, notificationQueueType).ToArray()).ToArray();
        }

        private void LogSandBoxEmail(string email, string RenderedEmailSubject, string RenderedEmailBody, string emailSenderFromAddress, string emailSenderBccAddress)
        {
            try
            {
                var entity = new NOTIFICATION_EMAILSANDBOX();
                entity.EMAILID = context.GetSequence("seq_notification_emailsandbox").GetNextVal();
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
            string notificationQueueStateQueued = _notificationEnumTranslator.TranslateNotificationQueueState(NotificationQueueState.Queued).ToUpper();

            //ordering the IQueryable so that the queue items with queue state "Queued" are shown on top"
            return _notificationDal.GetNonDocumentEnvelopeRecipientQueueData(companyId, EquityHolderToNotificationStatus())
                .OrderByDescending(q => q.status.ToUpper() == notificationQueueStateQueued)
                .ThenByDescending(n => n.sendAfter)
                .ToList();
        }
        #endregion

        public bool QueueIdExists(decimal id, decimal companyId)
        {
            return _notificationDal.QueueIdExists(id, companyId);
        }

        #region private methods
        /// <summary>
        /// Generates a query that - when executed - will result in a flattened notification automation and type
        /// list of entities.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="isReadOnlyQuery">An optional <see cref="bool"/> value. If <c>true</c> (the default) the <c>AsNoTracking</c>
        /// extension method is applied to the EF <see cref="DbSet"/>.</param>
        /// <returns>An <see cref="IQueryable{NotificationSettingsAggregate}"/> representing the deferred query used to return
        /// an flattened set of notification settings related entities.</returns>
        private IQueryable<NotificationSettingsAggregate> GetAutomatedNotificationSettingsQuery(int companyId,
            bool isReadOnlyQuery = true)
        {
            var baseQuery = isReadOnlyQuery ? context.NOTIFICATION_TYPES.AsNoTracking() : context.NOTIFICATION_TYPES;

            return baseQuery.Where(nt => "N".Equals(nt.SYSTEMTYPE))
                .Join(context.NOTIFICATION_TYPE_TEMPLATES,
                    nt => nt.TYPEID,
                    ntt => ntt.TYPEID,
                    (nt, ntt) => new
                                 {
                                     NotificationType = nt,
                                     NotificationTypeTemplate = ntt
                                 })
                .LeftJoin(context.NOTIFICATION_AUTOMATIONS.Where(na => na.COMPANYID == companyId),
                    jt => jt.NotificationTypeTemplate.TYPETEMPLATEID,
                    na => na.TYPETEMPLATEID,
                    (jt, na) => new NotificationSettingsAggregate
                                {
                                    NotificationAutomation = na,
                                    NotificationType = jt.NotificationType,
                                    NotificationTypeTemplate = jt.NotificationTypeTemplate
                                });
        }

        private Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, COMPANY_CONTACT, EntityData>> EnvelopeRecipientCompanyContactToEntityData()
        {
            return (q, r, c) => new EntityData()
            {
                Body = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.BODY,
                CompanyContactId = c.ID,
                CompanyDedicatedFixBroker = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER,
                CompanyId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID,
                EmailAddress = r.EMAIL,
                EquityHolderId = c.EQUITYHOLDERID,
                ExerciseId = null,
                FirstName = r.FIRSTNAME,
                GrantId = null,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardid = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID
            };
        }

        private Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, EMS_EQUITYHOLDER, EntityData>> EnvelopeRecipientEquityHolderToEntityData()
        {
            return (q, r, e)=> new EntityData()
            {
                Body = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.BODY,
                CompanyContactId = null,
                CompanyDedicatedFixBroker = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER,
                CompanyId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID,
                EmailAddress = r.EMAIL,
                EquityHolderId = e.EQUITYHOLDERID,
                ExerciseId = null,
                FirstName = r.FIRSTNAME,
                GrantId = null,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardid = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID
            };
        }

        private Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, BS__EMS_STOCK_OPTION_EXERCISE, EntityData>> EnvelopeRecipientExerciseToEntityData()
        {
            return (q, r, e) => new EntityData()
            {
                Body = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.BODY,
                CompanyContactId = null,
                CompanyDedicatedFixBroker = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER,
                CompanyId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID,
                EmailAddress = r.EMAIL,
                EquityHolderId = e.BS__EMS_OPTION_GRANT.EQUITYHOLDERID,
                ExerciseId = e.EXERCISEID,
                FirstName = r.FIRSTNAME,
                GrantId = e.GRANTID,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardid = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID
            };
        }

        private Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, EMS_RS_AWARD, EntityData>> EnvelopeRecipientRsAwardToEntityData()
        {
            return (q, r, a) => new EntityData()
            {
                Body = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.BODY,
                CompanyContactId = null,
                CompanyDedicatedFixBroker = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER,
                CompanyId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID,
                EmailAddress = r.EMAIL,
                EquityHolderId = a.EQUITYHOLDERID,
                ExerciseId = null,
                FirstName = r.FIRSTNAME,
                GrantId = null,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardid = a.RSAWARDID,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID
            };
        }

        private Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, BS__EMS_SECURITY_ISSUE, EntityData>> EnvelopeRecipientSecurityIssueToEntityData()
        {
            return (q, r, s) => new EntityData()
            {
                Body = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.BODY,
                CompanyContactId = null,
                CompanyDedicatedFixBroker = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER,
                CompanyId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID,
                EmailAddress = r.EMAIL,
                EquityHolderId = s.EQUITYHOLDERID,
                ExerciseId = null,
                FirstName = r.FIRSTNAME,
                GrantId = null,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardid = null,
                SecurityIssueId = s.SECURITYISSUEID,
                SeedCapitalSecurityIssueId = null,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID
            };
        }

        private Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, EMS_SEEDCAPITAL_SECURITY_ISSUE, EntityData>> EnvelopeRecipientSeedCapitalIssueToEntityData()
        {
            return (q, r, s) => new EntityData()
            {
                Body = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.BODY,
                CompanyContactId = null,
                CompanyDedicatedFixBroker = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER,
                CompanyId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID,
                EmailAddress = r.EMAIL,
                EquityHolderId = s.EQUITYHOLDERID,
                ExerciseId = null,
                FirstName = r.FIRSTNAME,
                GrantId = null,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardid = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = s.ID,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID
            };
        }

        private Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, BS__EMS_OPTION_GRANT, EntityData>> EnvelopeRecipientStockOptionToEntityData()
        {
            return (q, r, g) => new EntityData()
            {
                Body = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.BODY,
                CompanyContactId = null,
                CompanyDedicatedFixBroker = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER,
                CompanyId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID,
                EmailAddress = r.EMAIL,
                EquityHolderId = g.EQUITYHOLDERID,
                ExerciseId = null,
                FirstName = r.FIRSTNAME,
                GrantId = g.GRANTID,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardid = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID
            };
        }

        private Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, EntityData>> EnvelopeRecipientDefaultToEntityData()
        {
            return (q, r) => new EntityData()
            {
                Body = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.BODY,
                CompanyContactId = null,
                CompanyDedicatedFixBroker = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER,
                CompanyId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID,
                EmailAddress = r.EMAIL,
                EquityHolderId = null,
                ExerciseId = null,
                FirstName = r.FIRSTNAME,
                GrantId = null,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardid = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID
            };
        }

        private Expression<Func<NOTIFICATION_QUEUE, EMS_EQUITYHOLDER, EntityData>> EquityHolderToEntityData()
        {
            return (q, e) => new EntityData()
            {
                Body = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.BODY,
                CompanyContactId = null,
                CompanyDedicatedFixBroker = e.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER,
                CompanyId = e.COMPANYID,
                EmailAddress = e.EMAILADDRESS,
                EquityHolderId = e.EQUITYHOLDERID,
                ExerciseId = null,
                FirstName = null,
                GrantId = null,
                LastName = null,
                Phone = null,
                QueueStateId = q.QUEUESTATEID,
                RsAwardid = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID
            };
        }

        private Expression<Func<NOTIFICATION_QUEUE, BS__EMS_OPTION_GRANT, EntityData>> GrantToEntityData()
        {
            return (q, g) => new EntityData()
            {
                Body = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.BODY,
                CompanyContactId = null,
                CompanyDedicatedFixBroker = g.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER,
                CompanyId = g.COMPANYID,
                EmailAddress = g.EMS_EQUITYHOLDER.EMAILADDRESS,
                EquityHolderId = g.EQUITYHOLDERID,
                ExerciseId = null,
                FirstName = null,
                GrantId = g.GRANTID,
                LastName = null,
                Phone = null,
                QueueStateId = q.QUEUESTATEID,
                RsAwardid = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID
            };
        }

        private Expression<Func<NOTIFICATION_QUEUE, EMS_RS_AWARD, EntityData>> RsAwardToEntityData()
        {
            return (q, a) => new EntityData()
            {
                Body = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.BODY,
                CompanyContactId = null,
                CompanyDedicatedFixBroker = a.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER,
                CompanyId = a.COMPANYID,
                EmailAddress = a.EMS_EQUITYHOLDER.EMAILADDRESS,
                EquityHolderId = a.EQUITYHOLDERID,
                ExerciseId = null,
                FirstName = null,
                GrantId = null,
                LastName = null,
                Phone = null,
                QueueStateId = q.QUEUESTATEID,
                RsAwardid = a.RSAWARDID,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID
            };
        }

        private Expression<Func<NOTIFICATION_QUEUE, EMS_EQUITYHOLDER, NotificationStatus>> EquityHolderToNotificationStatus()
        {
            return (q, e) => new NotificationStatus()
            {
                equityholderid = e.EQUITYHOLDERID,
                equityholdercode = e.EQUITYHOLDERCODE,
                firstName = e.FIRSTNAME,
                lastName = e.LASTNAME,
                emailaddress = e.EMAILADDRESS,
                isManualEmail = q.MANUAL,
                lastModifiedDate = q.LASTMODDATETIME,
                templateName = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.TEMPLATECODE,
                notificationType = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NAME,
                sendAfter = q.SENDAFTER,
                status = q.NOTIFICATION_QUEUE_STATE.QUEUESTATECODE,
                queueTimeStamp = q.QUEUETIMESTAMP
            };
        }
        #endregion

        #region nested types
        private class NotificationSettingsAggregate
        {
            public NOTIFICATION_TYPE          NotificationType         { get; set; }
            public NOTIFICATION_TYPE_TEMPLATE NotificationTypeTemplate { get; set; }
            public NOTIFICATION_AUTOMATION    NotificationAutomation   { get; set; }
        }

        private class EntityData
        {
            public string Body { get; set; }
            public decimal? CompanyContactId {get;set;}
            public decimal? CompanyDedicatedFixBroker { get; set; }
            public decimal? CompanyId { get; set; }
            public string EmailAddress { get; set; }
            public decimal? EquityHolderId { get; set; }
            public decimal? ExerciseId { get; set; }
            public string FirstName { get; set; }
            public decimal? GrantId { get; set; }
            public string LastName { get; set; }
            public string Phone { get; set; }
            public decimal QueueStateId { get; set; }
            public decimal? RsAwardid { get; set; }
            public decimal? SecurityIssueId { get; set; }
            public decimal? SeedCapitalSecurityIssueId { get; set; }
            public string Subject { get; set; }
            public decimal TypeTemplateId { get; set; }
        }

        private class Configuration
        {
            public const string KEY_BCC_EMAIL = "BccEmail";
            public const string KEY_DIGIT_TOKEN_TIME_TO_LIVE_MINUTES = "DigitTokenTimeToLiveMinutes";
            public const string KEY_HEADERS = "Headers";
            public const string KEY_HEXADECIMAL_TOKEN_TIME_TO_LIVE_MINUTES = "HexadecimalTokenTimeToLiveMinutes";
            public const string KEY_SENDER_EMAIL = "SenderEmail";
            public const string KEY_SENDER_NAME = "SenderName";

            public string BccEmail { get; private set; }
            public int DigitTokenTimeToLiveMinutes { get; private set; }
            public Dictionary<string, string> Headers { get; private set; }
            public int HexadecimalTokenTimeToLiveMinutes { get; private set; }
            public string SenderEmail { get; set; }
            public string SenderName { get; set; }

            public Configuration()
            {
                DigitTokenTimeToLiveMinutes = 10; //Default
                Headers = new Dictionary<string, string>();
                HexadecimalTokenTimeToLiveMinutes = 43200; //Default
            }

            public Configuration(decimal queueId, Dictionary<string,string> nameValues) : this()
            {
                foreach (var nameValue in nameValues)
                {
                    switch (nameValue.Key)
                    {
                        case KEY_BCC_EMAIL:
                            SetBccEmail(queueId, nameValue.Value);
                            break;
                        case KEY_HEADERS:
                            SetHeaders(queueId, nameValue.Value);
                            break;
                        case KEY_DIGIT_TOKEN_TIME_TO_LIVE_MINUTES:
                            SetDigitTokenTimeToLiveMinutes(queueId, nameValue.Value);
                            break;
                        case KEY_HEXADECIMAL_TOKEN_TIME_TO_LIVE_MINUTES:
                            SetHexadecimalTokenTimeToLiveMinutes(queueId, nameValue.Value);
                            break;
                        case KEY_SENDER_EMAIL:
                            SenderEmail = nameValue.Value;
                            break;
                        case KEY_SENDER_NAME:
                            SenderName = nameValue.Value;
                            break;
                        default:
                            throw new NotImplementedException($"Unknown {nameof(NOTIFICATION_CONFIG_NAME)} (Value: {nameValue.Key ?? "null"})");
                    }
                }
            }

            public void SetBccEmail(decimal queueId, string bccEmail)
            {
                if (string.IsNullOrWhiteSpace(bccEmail))
                {
                    BccEmail = null;
                    return;
                }

                var emailValidator = new EmailAddressAttribute();
                if (emailValidator.IsValid(bccEmail))
                {
                    BccEmail = bccEmail;
                }
                else
                {
                    log.Warn($"Notification BCC email address is not valid and will be omitted (Queue ID: {queueId}, BCC Email Address: {bccEmail}).");
                }
            }

            public void SetHeaders(decimal queueId, string jsonDictionary)
            {
                if (!string.IsNullOrWhiteSpace(jsonDictionary))
                {
                    try
                    {
                        var dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonDictionary);
                        if (dictionary == null)
                        {
                            log.Warn($"Invalid header name value pair, JSON deserialization resulted in a null object (Queue ID: {queueId}, JSON: {jsonDictionary}).");
                            return;
                        }
                        foreach (var keyValue in dictionary)
                        {
                            if (string.IsNullOrWhiteSpace(keyValue.Key))
                            {
                                log.Warn($"Invalid header name value pair, header name is null or white space (Queue ID: {queueId}, Header Value: {keyValue.Value ?? "null"}).");
                                continue;
                            }
                            if (string.IsNullOrWhiteSpace(keyValue.Value))
                            {
                                log.Warn($"Invalid header name value pair, header value is null or white space (Queue ID: {queueId}, Header Name: {keyValue.Key}).");
                                continue;
                            }
                            if (Headers.ContainsKey(keyValue.Key))
                            {
                                Headers[keyValue.Key] = keyValue.Value;
                            }
                            else
                            {
                                Headers.Add(keyValue.Key, keyValue.Value);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error($"Invalid header name value pair, an exception occurred during JSON processing (Queue ID: {queueId}, JSON: {jsonDictionary}).", ex);
                    }
                }
            }

            public void SetDigitTokenTimeToLiveMinutes(decimal queueId, string digitTokenTimeToLiveMinutes)
            {
                if (!string.IsNullOrWhiteSpace(digitTokenTimeToLiveMinutes))
                {
                    if (int.TryParse(digitTokenTimeToLiveMinutes, out int result))
                    {
                        DigitTokenTimeToLiveMinutes = result;
                    }
                    else
                    {
                        log.Warn($"Invalid notification digit token time to live (minutes), default will be used (Queue ID: {queueId}, Token TTL: {digitTokenTimeToLiveMinutes}, Default: {DigitTokenTimeToLiveMinutes}).");
                    }
                }
            }

            public void SetHexadecimalTokenTimeToLiveMinutes(decimal queueId, string hexadecimalTokenTimeToLiveMinutes)
            {
                if (!string.IsNullOrWhiteSpace(hexadecimalTokenTimeToLiveMinutes))
                {
                    if (int.TryParse(hexadecimalTokenTimeToLiveMinutes, out int result))
                    {
                        HexadecimalTokenTimeToLiveMinutes = result;
                    }
                    else
                    {
                        log.Warn($"Invalid notification hexadecimal token time to live (minutes), default will be used (Queue ID: {queueId}, Token TTL: {hexadecimalTokenTimeToLiveMinutes}, Default: {HexadecimalTokenTimeToLiveMinutes}).");
                    }
                }
            }
        }
        #endregion
    }
}