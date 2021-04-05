using EM.BusinessLogic.Communications;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Merge;
using EM.BusinessLogic.Merge.Tags;
using EM.BusinessLogic.Notifications;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.PartnerIntegration;
using EM.BusinessLogic.TokenStore.Enums;
using EM.Entities.Awards;
using EM.Entities.CompanyContacts;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.ESPP;
using EM.Entities.Exercises;
using EM.Entities.Helpers;
using EM.Entities.Notifications;
using EM.Entities.Preclearance;
using EM.Entities.Results;
using EM.Entities.Securities;
using EM.Utilities;
using EM.Utilities.Extensions;
using EM.Utilities.Interfaces;
using Hangfire;
using LinqKit;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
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
        private readonly NotificationEnumTranslator _notificationEnumTranslator;
        private Lazy<Dictionary<NotificationQueueState, decimal>> _notificationQueueStateIds;
        private readonly ILogger<NotificationRepository> _logger;
        private readonly IFeatureService _featureService;
        private readonly IEmConfiguration _emConfiguration;
        //private readonly MergeContextFactory _mergeContextFactory;

        public NotificationRepository(
            IOracleContext databaseContext,
            INotificationDal notificationDal,
            ISendgrid sendgrid,
            ITokenStoreRepository tokenStore,
            IEquityHolderRepository equityHolderRepository,
            ICompanyRepository companyRepository,
            IFeatureRepository featureRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository,
            INotificationQualifierRepository notificationQualifierRepository,
            NotificationEnumTranslator notificationEnumTranslator,
            ILogger<NotificationRepository> logger,
            IFeatureService featureService,
            IEmConfiguration emConfiguration/*,
            MergeContextFactory mergeContextFactory*/
            ) : base(databaseContext)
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
            _notificationQueueStateIds = new Lazy<Dictionary<NotificationQueueState, decimal>>(() =>
            {
                var stateIds = new Dictionary<NotificationQueueState, decimal>();
                foreach (var entity in context.NOTIFICATION_QUEUE_STATES.AsNoTracking().AsEnumerable())
                {
                    stateIds.Add(_notificationEnumTranslator.TranslateNotificationQueueState(entity.QUEUESTATECODE), entity.QUEUESTATEID);
                }
                return stateIds;
            }, true);
            _logger = logger;
            _featureService = featureService;
            _emConfiguration = emConfiguration;
            //_mergeContextFactory = mergeContextFactory;
        }

        [Transaction]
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
                _logger.LogError(ex, "Unable to queue notifications");
                result.AddError("Unable to queue notifications");
            }
            return result;
        }

        [Transaction]
        public ISaveResult QueueNotifications(IEnumerable<(decimal companyId, decimal equityHolderId)> participantsInfo, Partner partner, NotificationTypeCode notificationTypeCode, bool isManual)
        {
            var result = new SaveResult();

            try
            {
                if (partner == null)
                {
                    _logger.LogError("Notification requires partner not to be null.");
                    result.AddError("Notification requires partner not to be null.");
                    return result;
                }

                // Get typeTemplateId by partner & code
                decimal? typeTemplateId = _notificationDal.GetTypeTemplateId(partner.Id, _notificationEnumTranslator.TranslateNotificationTypeCode(notificationTypeCode));
                if (!typeTemplateId.HasValue)
                {
                    _logger.LogWarning("PartnerId {PartnerId} notification type template not found. {NotificationTypeCode} Notification will not be sent.",
                        partner.Id, Enum.GetName(typeof(NotificationTypeCode), notificationTypeCode));
                    return result;
                }

                var automationEnabledCompanies = new HashSet<decimal>(_notificationDal.GetNotificationAutomationEnabledCompanies(typeTemplateId.Value));

                foreach (var participantData in participantsInfo)
                {
                    if (!_partnerIntegrationRepository.HasPartnerRelationShip(participantData.companyId.ToInt(), partner.Id))
                    {
                        _logger.LogWarning("CompanyId {CompanyId} does not have relationship with partnerId {PartnerId}. {NotificationTypeCode} Notification will not be sent.",
                            participantData.companyId, partner.Id, Enum.GetName(typeof(NotificationTypeCode), notificationTypeCode));
                        continue;
                    }
                    if (!automationEnabledCompanies.Contains(participantData.companyId))
                    {
                        _logger.LogWarning("Automation for notification type code {NotificationTypeCode} is not enabled for company ID {CompanyId}. Notification will not be sent.",
                            Enum.GetName(typeof(NotificationTypeCode), notificationTypeCode), participantData.companyId);
                        continue;
                    }

                    // Call QueueNotifications
                    var queueId = QueueNewNotification(typeTemplateId.Value, NotificationQueueType.EquityHolderId, participantData.equityHolderId, NotificationQueueState.Queued, isManual, DateTime.Now);
                }
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to queue notifications");
                result.AddError("Unable to queue notifications");
            }
            return result;
        }

        [Transaction]
        public IEnumerable<(decimal entityId, decimal? queueid, bool successful)> QueueNotification(decimal companyId, IEnumerable<(NotificationTypeCode notificationTypeCode, NotificationQueueType notificationQueueType, decimal entityId)> entities, bool useDefaultIfAutomationNotFound)
        {
            var cache = new Dictionary<NotificationTypeCode, (decimal? typeTemplateId, DateTime? sendAfter, bool successfull)>();
            (decimal? typeTemplateId, DateTime? sendAfter, bool successfull) cacheEntry;
            decimal queueId;
            var result = new List<(decimal entityId, decimal? queueid, bool successful)>();
            bool successful;
            foreach (var (notificationTypeCode, notificationQueueType, entityId) in entities)
            {
                try
                {
                    if (!cache.ContainsKey(notificationTypeCode))
                    {
                        successful = TryGetCompanyTypeTemplateIdAndNextScheduledRunTime(
                            companyId,
                            notificationTypeCode,
                            useDefaultIfAutomationNotFound,
                            out decimal? typeTemplateId,
                            out DateTime? nextRunTime);
                        cache.Add(notificationTypeCode, (typeTemplateId, nextRunTime, successful));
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
                    _logger.LogError(ex, "Queue notification exception (Company ID: {CompanyId}, Type Code: {NotificationTypeCode}, Queue Type: {NotificationQueueType}, Entity ID: {EntityId}).",
                        companyId, notificationTypeCode, notificationQueueType, entityId);
                    result.Add((entityId, null, false));
                }
            }
            return result;
        }

        /// <summary>
        /// Tech Debt. Do not use! Refactor me as part of:
        /// https://tfs.certent.com/em/EM/_workitems/edit/57520
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="entities"></param>
        /// <returns></returns>
        [Transaction]
        [Obsolete]
        public IEnumerable<(decimal entityId, decimal? queueid, bool successful)> QueueNotificationNoSchedule(decimal companyId, IEnumerable<(NotificationTypeCode notificationTypeCode, NotificationQueueType notificationQueueType, decimal entityId)> entities)
        {
            var companyNotificationCache = new Dictionary<NotificationTypeCode, decimal?>();
            var result = new List<(decimal entityId, decimal? queueid, bool successful)>();
            foreach (var (notificationTypeCode, notificationQueueType, entityId) in entities)
            {
                try
                {
                    if (!companyNotificationCache.ContainsKey(notificationTypeCode))
                    {
                        var typeTemplateId = GetCompanyTypeTemplateIdWithoutSchedule(
                            companyId,
                            notificationTypeCode);
                        companyNotificationCache.Add(notificationTypeCode, typeTemplateId);
                    }

                    var templateId = companyNotificationCache[notificationTypeCode];
                    if (!templateId.HasValue)
                    {
                        result.Add((entityId, null, false));
                        continue;
                    }

                    var queueId = QueueNewNotification(templateId.Value, notificationQueueType, entityId, NotificationQueueState.Ready, false, DateTime.Now);
                    context.SaveChanges();
                    result.Add((entityId, queueId, true));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Queue notification exception (Company ID: {CompanyId}, Type Code: {NotificationTypeCode}, Queue Type: {NotificationQueueType}, Entity ID: {EntityId}).",
                        companyId, notificationTypeCode, notificationQueueType, entityId);
                    result.Add((entityId, null, false));
                }
            }
            return result;
        }

        [Trace]
        private bool TryGetCompanyTypeTemplateIdAndNextScheduledRunTime(decimal companyId, NotificationTypeCode notificationTypeCode, bool useDefaultIfAutomationNotFound, out decimal? typeTemplateId, out DateTime? nextRunTime)
        {
            typeTemplateId = null;
            nextRunTime = null;
            NOTIFICATION_TYPE_TEMPLATE typeTemplate;
            Partner typeTemplatePartner;
            decimal? companyDedicatedFixbroker;
            var scheduleIds = Enumerable.Empty<decimal>();
            var typeCode = _notificationEnumTranslator.TranslateNotificationTypeCode(notificationTypeCode);
            var automations = _notificationDal.GetNotificationAutomations(companyId, typeCode).ToList();
            var count = automations.Count();
            if (count < 0 || count > 1)
            {
                _logger.LogError("Invalid notification automation (Company ID: {CompanyId}, Type Code: {NotificationTypeCode}).", companyId, notificationTypeCode);
                return false;
            }
            if (count == 0)
            {
                if (!useDefaultIfAutomationNotFound)
                {
                    _logger.LogError("Notification automation not found (Company ID: {CompanyId}, Type Code: {NotificationTypeCode}).", companyId, notificationTypeCode);
                    return false;
                }
                var defaultTypeTemplates = _notificationDal.GetDefaultNotificationTypeTemplates(typeCode).ToList();
                if (defaultTypeTemplates.Count() != 1)
                {
                    _logger.LogError("Invalid default notification type template (Company ID: {CompanyId}, Type Code: {NotificationTypeCode}).", companyId, notificationTypeCode);
                    return false;
                }
                typeTemplate = defaultTypeTemplates[0];

                var id = _companyRepository.GetCompanyById(companyId.ToInt()).DedicatedFixBrokerId;
                companyDedicatedFixbroker = id <= 0 ? (decimal?)null : id;

                _partnerIntegrationRepository.TryGetNotificationPartnerId(typeTemplate.TYPETEMPLATEID, out typeTemplatePartner);
                if (typeTemplatePartner != null)
                {
                    var partnerScheduleIds = _notificationDal.GetPartnerNotificationSchedulesIdsForTypeTemplateIds(typeTemplatePartner.Id);
                    if (partnerScheduleIds.ContainsKey(typeTemplate.TYPETEMPLATEID))
                    {
                        scheduleIds = partnerScheduleIds[typeTemplate.TYPETEMPLATEID];
                    }
                    foreach (var scheduleId in scheduleIds)
                    {
                        var scheduleNextRunTime = _notificationDal.FEmsGetScheduledTime_FirstOrDefault(scheduleId);
                        if (scheduleNextRunTime.HasValue && (!nextRunTime.HasValue || nextRunTime.Value > scheduleNextRunTime.Value))
                        {
                            nextRunTime = scheduleNextRunTime;
                        }
                    }
                }
                if (!nextRunTime.HasValue)
                {
                    nextRunTime = DateTime.Now; //Default
                }
            }
            else
            {
                if (!"Y".Equals(automations[0].ENABLED, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning("Notification automation disabled (Company ID: {CompanyId}, Type Code: {NotificationTypeCode}).", companyId, notificationTypeCode);
                    return false;
                }
                typeTemplate = automations[0].NOTIFICATION_TYPE_TEMPLATE;
                companyDedicatedFixbroker = automations[0].BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER;

                _partnerIntegrationRepository.TryGetNotificationPartnerId(typeTemplate.TYPETEMPLATEID, out typeTemplatePartner);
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
                    _logger.LogError("Next run time not found. (Notification Automation ID: {NotificationAutomationId).", automations[0].NOTIFICATIONAUTOMATIONID);
                    return false;
                }
            }

            var featureIds = typeTemplate.NOTIFICATION_TYPE.NOTIFICATION_TYPE_GROUPS == null ? Enumerable.Empty<decimal>() :
                typeTemplate.NOTIFICATION_TYPE.NOTIFICATION_TYPE_GROUPS
                    .Where(x => x.NOTIFICATION_GROUP.NotificationGroupType == NotificationGroupType.Feature && x.NOTIFICATION_GROUP.ENTITYID.HasValue)
                    .Select(x => x.NOTIFICATION_GROUP.ENTITYID.Value).ToList();
            foreach (var featureId in featureIds)
            {
                if (!IsFeatureEnabled(companyId, featureId, typeTemplatePartner, companyDedicatedFixbroker))
                {
                    _logger.LogWarning("The feature associated to the notification is disabled for the company (Company ID: {CompanyId}, Notification Type Code: {NotificationTypeCode}).", companyId, notificationTypeCode);
                    return false;
                }
            }
            typeTemplateId = typeTemplate.TYPETEMPLATEID;
            return true;
        }

        /// <summary>
        /// Tech Debt. Do not use! Refactor me as part of:
        /// https://tfs.certent.com/em/EM/_workitems/edit/57520
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="notificationTypeCode"></param>
        /// <returns></returns>
        [Trace]
        [Obsolete]
        private decimal? GetCompanyTypeTemplateIdWithoutSchedule(decimal companyId, NotificationTypeCode notificationTypeCode)
        {
            NOTIFICATION_TYPE_TEMPLATE typeTemplate;
            Partner typeTemplatePartner;
            decimal? companyDedicatedFixbroker;
            var scheduleIds = Enumerable.Empty<decimal>();
            var typeCode = _notificationEnumTranslator.TranslateNotificationTypeCode(notificationTypeCode);
            var automations = _notificationDal.GetNotificationAutomations(companyId, typeCode).ToList();
            var count = automations.Count();
            if (count < 0 || count > 1)
            {
                _logger.LogError("Invalid notification automation (Company ID: {CompanyId}, Type Code: {NotificationTypeCode}).", companyId, notificationTypeCode);
                return null;
            }
            if (count == 0)
            {
                var defaultTypeTemplates = _notificationDal.GetDefaultNotificationTypeTemplates(typeCode).ToList();
                if (defaultTypeTemplates.Count() != 1)
                {
                    _logger.LogError("Invalid default notification type template (Company ID: {CompanyId}, Type Code: {NotificationTypeCode}).", companyId, notificationTypeCode);
                    return null;
                }
                typeTemplate = defaultTypeTemplates[0];

                var id = _companyRepository.GetCompanyById(companyId.ToInt()).DedicatedFixBrokerId;
                companyDedicatedFixbroker = id <= 0 ? (decimal?)null : id;

                _partnerIntegrationRepository.TryGetNotificationPartnerId(typeTemplate.TYPETEMPLATEID, out typeTemplatePartner);
            }
            else
            {
                if (!"Y".Equals(automations[0].ENABLED, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning("Notification automation disabled (Company ID: {CompanyId}, Type Code: {NotificationTypeCode}).", companyId, notificationTypeCode);
                    return null;
                }
                typeTemplate = automations[0].NOTIFICATION_TYPE_TEMPLATE;
                companyDedicatedFixbroker = automations[0].BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER;

                _partnerIntegrationRepository.TryGetNotificationPartnerId(typeTemplate.TYPETEMPLATEID, out typeTemplatePartner);
            }

            var featureIds = typeTemplate.NOTIFICATION_TYPE.NOTIFICATION_TYPE_GROUPS == null ? Enumerable.Empty<decimal>() :
                typeTemplate.NOTIFICATION_TYPE.NOTIFICATION_TYPE_GROUPS
                    .Where(x => x.NOTIFICATION_GROUP.NotificationGroupType == NotificationGroupType.Feature && x.NOTIFICATION_GROUP.ENTITYID.HasValue)
                    .Select(x => x.NOTIFICATION_GROUP.ENTITYID.Value).ToList();
            foreach (var featureId in featureIds)
            {
                if (!IsFeatureEnabled(companyId, featureId, typeTemplatePartner, companyDedicatedFixbroker))
                {
                    _logger.LogWarning("The feature associated to the notification is disabled for the company (Company ID: {CompanyId}, Notification Type Code: {NotificationTypeCode}).", companyId, notificationTypeCode);
                    return null;
                }
            }
            return typeTemplate.TYPETEMPLATEID;
        }

        [Transaction]
        public ISaveResult QuickSendNotification(int equityHolderId, int typeTemplateId, bool isManual, DateTime? sendAfter)
        {
            var result = new SaveResult();
            var queueId = QueueNewNotification(typeTemplateId, NotificationQueueType.EquityHolderId, equityHolderId, NotificationQueueState.Immediate, isManual, sendAfter);
            result.RecordsChanged = context.SaveChanges();

            BackgroundJob.Enqueue<INotificationRepository>(r => r.ProcessNotificationQueueItems(new List<decimal> { queueId }));

            return result;
        }

        #region Render Email Templates
        [Trace]
        private RenderedEmail RenderEmailTemplate(EmailTemplate emailTemplate, /*Dictionary<string, string> replacementDictionary*/ Merger merger)
        {
            //string emailSubject = ProcessTemplate(emailTemplate.SubjectTemplate, replacementDictionary);
            //string emailBody = ProcessTemplate(emailTemplate.BodyTemplate, replacementDictionary);

            string emailSubject = merger.Text(emailTemplate.SubjectTemplate);
            string emailBody = merger.Text(emailTemplate.BodyTemplate);

            RenderedEmail renderedEmail = new RenderedEmail()
            {
                Subject = emailSubject,
                Body = emailBody
            };
            return renderedEmail;
        }

        [Trace]
        private string ProcessTemplate(string template, Dictionary<string, string> data)
        {
            return Regex.Replace(template, "\\[\\[(.*?)\\]\\]", (match) =>
            {
                if (match.Groups.Count >= 1)
                {
                    var placeholder = match.Groups[1].Value;
                    if (string.IsNullOrWhiteSpace(placeholder))
                    {
                        _logger.LogWarning("Placeholder is null or white space.");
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
                            _logger.LogWarning("Placeholder key not found (Key: {Key}).", key ?? "null");
                        }
                        else
                        {
                            var value = data[key];
                            if (string.IsNullOrWhiteSpace(value))
                            {
                                _logger.LogWarning("Value found for placeholder is null or white space (Key: {Key}).", key ?? "null");
                            }
                            else
                            {
                                return value;
                            }
                        }
                        if (defaultValue != null)
                        {
                            _logger.LogInformation("Default value used for placeholder replacement (Key: {Key}, Default: {DefaultValue}).", key ?? "null", defaultValue);
                            return defaultValue;
                        }
                    }
                }
                return match.Value;
            });
        }

        [Trace]
        private List<string> GetAllPlaceHolders(EmailTemplate emailTemplate)
        {
            var list = Regex.Matches(emailTemplate.SubjectTemplate + emailTemplate.BodyTemplate, "\\[\\[(.*?)\\]\\]")
                .Cast<Match>().Select(m => m.Groups[1].Value).Distinct().ToList();
            return list;
        }
        #endregion

        [Trace]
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

        [Trace]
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
                    _logger.LogError(ex, "Unable to get participant info");
                }
            }
        }

        [Trace]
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
                _logger.LogError(ex, "Unable to get company info");
            }
        }

        [Trace]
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
                _logger.LogError(ex, "Unable to get partner info");
            }
        }

        [Trace]
        private void AddReplacementDictionaryValuesForHexTokens(List<string> placeHolders, Dictionary<string, string> dictionary, decimal queueId, DateTime expiration, int maxAttempts)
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
                _logger.LogError(ex, "Unable to get HEX token info");
            }
        }

        [Trace]
        private void AddReplacementDictionaryValuesForDigitTokens(List<string> placeHolders, Dictionary<string, string> dictionary, decimal queueId, DateTime expiration, int maxAttempts)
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
                _logger.LogError(ex, "Unable to get digit token info");
            }
        }

        [Trace]
        private static void AddReplacementDictionaryValuesForCopyrightYear(IEnumerable<string> placeholders,
            IDictionary<string, string> replacementDictionary)
        {
            if (replacementDictionary == null)
            {
                replacementDictionary = new Dictionary<string, string>();
            }

            if (!placeholders.Any(p => p.Equals(CopyrightYearPlaceholderToken, StringComparison.Ordinal)))
            {
                return;
            }

            var copyrightYear = DateTime.Now.Year.ToString(CultureInfo.CurrentCulture);
            replacementDictionary.Add(CopyrightYearPlaceholderToken, copyrightYear);
        }

        [Transaction]
        public Dictionary<string, string> GetCertentTrackingIdForOutboundEmail(decimal queueId)
        {
            string guid = Guid.NewGuid().ToString();

            NOTIFICATION_QUEUE entity = context.NOTIFICATION_QUEUE.FirstOrDefault(n => n.QUEUEID == queueId);

            entity.NOTIFICATIONID = guid;
            entity.LASTMODDATETIME = DateTime.Now;
            context.SaveChanges();

            return new Dictionary<string, string>()
            {
                { ConstantProvider.SendGridCustomArgNotificiationId, guid },
                { ConstantProvider.SendGridCustomArgOrigin, _emConfiguration.Environment }
            };
        }

        [Transaction]
        public void ProcessNotificationQueueItems(List<decimal> queueIds)
        {
            ProcessNotificationQueueItemsAsync(queueIds).Wait();
        }

        [Transaction]
        public async Task ProcessNotificationQueueItemsAsync(List<decimal> queueIds)
        {
            //Retrieve schema properties
            string sendgridSandboxMode = context.EMS_SCHEMA_PROPERTIES.FirstOrDefault(a => a.NAME.ToUpper() == "SENDGRID_SANDBOXMODE")?.VALUE;
            var inSandboxMode = string.IsNullOrWhiteSpace(sendgridSandboxMode) || sendgridSandboxMode.ToUpper() == "ON";
            string sendgridApiKey = context.EMS_SCHEMA_PROPERTIES.FirstOrDefault(a => a.NAME.ToUpper() == "SENDGRID_APIKEY")?.VALUE;

            if (string.IsNullOrWhiteSpace(sendgridApiKey))
            {
                _logger.LogError("Schema properties not configured correctly for processing notification queue record");
            }

            //Need this for double checking re-entrance before processing the item
            var processingStateId = _notificationQueueStateIds.Value[NotificationQueueState.Processing];
            var immediateStateId = _notificationQueueStateIds.Value[NotificationQueueState.Immediate];

            var cache = new Dictionary<(decimal companyId, decimal typeTemplateId), (Configuration config, bool featureEnabled, Dictionary<string, string> partnerDictionary)>();

            IEnumerable<Task> tasks = queueIds.Select(q => ProcessNotificationQueueItemAsync(q, processingStateId, immediateStateId, sendgridApiKey, inSandboxMode, cache));
            await Task.WhenAll(tasks);
        }

        [Transaction]
        public string GetSendgridWebhookKey()
        {
            string sendgridWebhookKey = context.EMS_SCHEMA_PROPERTIES.FirstOrDefault(a => a.NAME.ToUpper() == "SENDGRID_WEBHOOK_KEY")?.VALUE;

            if (string.IsNullOrWhiteSpace(sendgridWebhookKey))
            {
                _logger.LogError("Schema properties not configured correctly for processing sendgrid webhooks");
            }
            return sendgridWebhookKey;
        }

        [Trace]
        private async Task ProcessNotificationQueueItemAsync(
            decimal queueId,
            decimal notificationQueueStateIdProcessing,
            decimal notificationQueueStateIdImmediate,
            string sendgridApiKey,
            bool inSandboxMode,
            Dictionary<(decimal companyId, decimal typeTemplateId), (Configuration config, bool featureEnabled, Dictionary<string, string> partnerDictionary)> cache)
        {
            try
            {
                EntityData entity = _notificationDal.GetQueueData(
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
                        RsAwardToEntityData(),
                        GetPreclearanceData()
                    );

                IEnumerable<string> recipients = Enumerable.Empty<string>();
                if (entity.PreclearanceId.HasValue)
                {
                    recipients = context.BS__EMS_USERS.AsNoTracking()
                        .Join(context.BS__EMS_COMPANY_ROLE_USERS.Where(cru => cru.COMPANYID == entity.CompanyId && cru.ROLEID == 22),
                            beu => beu.USERID,
                            cru => cru.USERID,
                            (beu, cru) => beu.BS__EMS_CONTACT_INFO.EMAILADDRESS)
                        .Where(e => e != null)
                        .Distinct()
                        .ToArray();
                }
                else
                {
                    recipients = new[] { entity.EmailAddress };
                }

                if (entity == null)
                {
                    _logger.LogError("Queue entity data not found (Queue ID: {QueueId}).", queueId);
                    LogQueueItemProcessingFailure(queueId);
                    return;
                }

                if (entity.QueueStateId != notificationQueueStateIdProcessing && entity.QueueStateId != notificationQueueStateIdImmediate)
                {
                    _logger.LogWarning("Incorrect queue state encountered. Skipping record and leaving current state intact (Queue ID: {QueueId}, State ID: {QueueStateId}).", queueId, entity.QueueStateId);
                    return;
                }

                if (!entity.CompanyId.HasValue)
                {
                    _logger.LogError("Unable to determine the company ID from the queue record (Queue ID: {QueueId}).", queueId);
                    LogQueueItemProcessingFailure(queueId);
                    return;
                }

                #region Caching of company & partner level data across multiple queue records
                if (!cache.ContainsKey((entity.CompanyId.Value, entity.TypeTemplateId)))
                {
                    _partnerIntegrationRepository.TryGetNotificationPartnerId(entity.TypeTemplateId, out Partner typeTemplatePartner);
                    var featureIds = _notificationDal.GetTypeTemplateFeatureIds(entity.TypeTemplateId);
                    bool enabled = true;
                    foreach (var featureId in featureIds)
                    {
                        if (!IsFeatureEnabled(entity.CompanyId.Value, featureId, typeTemplatePartner, entity.CompanyDedicatedFixBroker))
                        {
                            enabled = false;
                            break;
                        }
                    }
                    var dictionary = typeTemplatePartner == null ? null : _partnerIntegrationRepository.GetPartnerDictionary(typeTemplatePartner.Id);
                    cache.Add((entity.CompanyId.Value, entity.TypeTemplateId),
                        (GetNotificationConfiguration(entity.CompanyId.Value, typeTemplatePartner?.Id, dictionary), enabled, dictionary));
                }
                (Configuration config, bool featureEnabled, Dictionary<string, string> partnerDictionary) = cache[(entity.CompanyId.Value, entity.TypeTemplateId)];
                #endregion

                if (!featureEnabled)
                {
                    _logger.LogWarning("The feature associated to the notification is disabled for the company (Company ID: {CompanyId}, Queue ID: {QueueId}).", entity.CompanyId.Value, queueId);
                    LogQueueItemProcessingFailure(queueId);
                }

                var emailTemplate = new EmailTemplate(entity.Subject, entity.Body);

                var mergeContext = MergeContext.Create()
                    .Using(_equityHolderRepository)
                    .Using(_companyRepository)
                    .Using(_tokenStore)
                    .WithCompanyContactId((int?)entity.CompanyContactId)
                    .WithCompanyId((int?)entity.CompanyId)
                    .WithEquityHolderId((int?)entity.EquityHolderId)
                    .WithExerciseId((int?)entity.ExerciseId)
                    .WithNotificationQueueId((int?)queueId)
                    .WithRsAwardId((int?)entity.RsAwardId)
                    .WithSecurityTransactionId((int?)entity.SecurityIssueId)
                    .WithSeedCapitalIssueId((int?)entity.SeedCapitalSecurityIssueId)
                    .WithStockOptionId((int?)entity.StockOptionId)
                    .Overriding(typeof(EmailAddressTag), entity.EmailAddress)
                    .Overriding(typeof(FirstNameTag), entity.FirstName)
                    .Overriding(typeof(LastNameTag), entity.LastName)
                    .Overriding(typeof(PhoneTag), entity.Phone)
                    .UsingCustomTag(entity.SigningSessionLink, nameof(entity.SigningSessionLink));

                var merger = new Merger(mergeContext);

                //Dictionary<string, string> replacementDictionary = new Dictionary<string, string>();
                //replacementDictionary.Add(nameof(entity.EmailAddress), entity.EmailAddress);

                //AddReplacementDictionaryValuesForCompany(replacementDictionary, entity.CompanyId.Value);

                //AddReplacementDictionaryValuesForEquityHolder(replacementDictionary, entity.EquityHolderId, entity.CompanyId.Value);

                //#region Merge overrides into replacement dictionary
                //if (!string.IsNullOrWhiteSpace(entity.FirstName)) AddOrUpdate(replacementDictionary, nameof(entity.FirstName), entity.FirstName);
                //if (!string.IsNullOrWhiteSpace(entity.LastName)) AddOrUpdate(replacementDictionary, nameof(entity.LastName), entity.LastName);
                //if (!string.IsNullOrWhiteSpace(entity.Phone)) AddOrUpdate(replacementDictionary, nameof(entity.Phone), entity.Phone);
                //#endregion

                //var emailTemplate = new EmailTemplate()
                //{
                //    BodyTemplate = entity.Body,
                //    SubjectTemplate = entity.Subject
                //};

                // var placeHolders = GetAllPlaceHolders(emailTemplate);

                //AddReplacementDictionaryValuesForCopyrightYear(placeHolders, replacementDictionary);
                //AddReplacementDictionaryValuesForPartner(placeHolders, replacementDictionary, partnerDictionary);
                //AddReplacementDictionaryValuesForHexTokens(placeHolders, replacementDictionary, queueId, DateTime.Today.AddDays(config.HexadecimalTokenTimeToLiveMinutes), 3);
                //AddReplacementDictionaryValuesForDigitTokens(placeHolders, replacementDictionary, queueId, DateTime.Now.AddMinutes(config.DigitTokenTimeToLiveMinutes), 3);

                #region Handle signing session link
                //if (placeHolders.Contains(nameof(entity.SigningSessionLink)))
                //{
                //    if (string.IsNullOrWhiteSpace(entity.SigningSessionLink))
                //    {
                //        _logger.LogError("Required replacement value for merge tag {MergeTagName} not found (Queue ID: {QueueId}).", nameof(entity.SigningSessionLink), queueId);
                //        LogQueueItemProcessingFailure(queueId);
                //        return;
                //    }
                //    AddOrUpdate(replacementDictionary, nameof(entity.SigningSessionLink), entity.SigningSessionLink);
                //}

                if (merger.GetMergeTokens(emailTemplate.BodyTemplate, nameof(entity.SigningSessionLink)).Any()
                    || merger.GetMergeTokens(emailTemplate.SubjectTemplate, nameof(entity.SigningSessionLink)).Any())
                {
                    if (string.IsNullOrWhiteSpace(entity.SigningSessionLink))
                    {
                        _logger.LogError("Required replacement value for merge tag {MergeTagName} not found (Queue ID: {QueueId}).", nameof(entity.SigningSessionLink), queueId);
                        LogQueueItemProcessingFailure(queueId);
                        return;
                    }
                }

                #endregion

                RenderedEmail renderedEmail = RenderEmailTemplate(emailTemplate, /*replacementDictionary*/ merger);
                Dictionary<string, string> certentIdentifierDictionary = GetCertentTrackingIdForOutboundEmail(queueId);

                if (inSandboxMode)
                {
                    //DEVNOTE: Adding the email details to log if sandbox mode is set to true. No reference to EM.Entites in EM.Business Logic
                    //This beats the separation of concerns but limited due to existing design.
                    LogSandBoxEmail(string.Join("; ", recipients), renderedEmail.Subject, renderedEmail.Body, config.SenderEmail, config.BccEmail);
                }

                bool result;
                if (recipients.Count() > 1)
                {
                    result = await _sendgrid.SendSingleEmailToMultipleRecipients(
                        recipients,
                        renderedEmail,
                        certentIdentifierDictionary,
                        sendgridApiKey,
                        config.SenderEmail,
                        config.SenderName,
                        config.BccEmail,
                        config.Headers).ConfigureAwait(false);
                }
                else
                {
                    result = await _sendgrid.SendEmail(
                        recipients.FirstOrDefault(),
                        renderedEmail,
                        certentIdentifierDictionary,
                        sendgridApiKey,
                        config.SenderEmail,
                        config.SenderName,
                        config.BccEmail,
                        config.Headers).ConfigureAwait(false);
                }

                if (!result)
                {
                    _logger.LogError("Vendor send mail method returned a failure response (Queue ID: {QueueId}).", queueId);
                    LogQueueItemProcessingFailure(queueId);
                    return;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to process notification (Queue ID: {QueueId}).", queueId);
                LogQueueItemProcessingFailure(queueId);
                return;
            }

            LogEmailProviderAcceptance(queueId);
        }

        [Trace]
        private void AddOrUpdate<TKey, TValue>(IDictionary<TKey, TValue> dictionary, TKey key, TValue value)
        {
            if (dictionary == null) throw new ArgumentNullException(nameof(dictionary));
            if (default(TKey) == null && key == null) throw new ArgumentNullException(nameof(key));
            if (dictionary.ContainsKey(key))
            {
                dictionary[key] = value;
            }
            else
            {
                dictionary.Add(key, value);
            }
        }

        [Trace]
        private Configuration GetNotificationConfiguration(decimal companyId, decimal? partnerId, Dictionary<string, string> partnerDictionary)
        {
            var config = new Configuration();
            List<string> warnings;
            foreach (var nameValue in _notificationDal.GetDefaultNotificationConfiguration().ToDictionary(x => x.NAME, x => x.DEFAULTVALUE))
            {
                switch (nameValue.Key)
                {
                    case Configuration.KEY_BCC_EMAIL:
                        if (!config.SetBccEmail(nameValue.Value)) _logger.LogWarning("Default notification BCC email configuration is invalid.");
                        break;
                    case Configuration.KEY_HEADERS:
                        config.SetHeaders(nameValue.Value, out warnings);
                        if (warnings.Any()) _logger.LogWarning("Default notification headers configuration warning(s): {Warnings}", string.Join(" ", warnings));
                        break;
                    case Configuration.KEY_DIGIT_TOKEN_TIME_TO_LIVE_MINUTES:
                        if (!config.SetDigitTokenTimeToLiveMinutes(nameValue.Value)) _logger.LogWarning("Default notification digit token time to live (minutes) configuration is invalid.");
                        break;
                    case Configuration.KEY_HEXADECIMAL_TOKEN_TIME_TO_LIVE_MINUTES:
                        if (!config.SetHexadecimalTokenTimeToLiveMinutes(nameValue.Value)) _logger.LogWarning("Default notification hexadecimal token time to live (minutes) configuration is invalid.");
                        break;
                    case Configuration.KEY_SENDER_EMAIL:
                        config.SenderEmail = nameValue.Value;
                        break;
                    case Configuration.KEY_SENDER_NAME:
                        config.SenderName = nameValue.Value;
                        break;
                    default:
                        throw new NotImplementedException($"Unknown {nameof(NOTIFICATION_CONFIG_NAME)} (Value: {nameValue.Key ?? "null"})");
                }
            }

            if (partnerDictionary != null && partnerDictionary.Any())
            {
                if (partnerDictionary.ContainsKey("OB_NotifBccEmail"))
                {
                    if (!config.SetBccEmail(partnerDictionary["OB_NotifBccEmail"])) _logger.LogWarning("Partner notification BCC email configuration is invalid (Partner ID: {PartnerId}).", partnerId?.ToString() ?? "null");
                }
                if (partnerDictionary.ContainsKey("OB_NotifHeaders"))
                {
                    config.SetHeaders(partnerDictionary["OB_NotifHeaders"], out warnings);
                    if (warnings.Any()) _logger.LogWarning("Partner notification headers configuration warning(s) (Partner ID: {PartnerId}): {Warnings}", partnerId?.ToString() ?? "null", string.Join(" ", warnings));
                }
                if (partnerDictionary.ContainsKey("OB_NotifSenderEmail")) config.SenderEmail = partnerDictionary["OB_NotifSenderEmail"];
                if (partnerDictionary.ContainsKey("OB_NotifSenderName")) config.SenderName = partnerDictionary["OB_NotifSenderName"];
                if (partnerDictionary.ContainsKey("OB_NotifTokenDigitTtlMinutes"))
                {
                    if (!config.SetDigitTokenTimeToLiveMinutes(partnerDictionary["OB_NotifTokenDigitTtlMinutes"])) _logger.LogWarning("Partner notification digit token time to live (minutes) configuration is invalid (Partner ID: {PartnerId}).", partnerId?.ToString() ?? "null");
                }
                if (partnerDictionary.ContainsKey("OB_NotifTokenHexTtlDays"))
                {
                    if (!config.SetHexadecimalTokenTimeToLiveMinutes(partnerDictionary["OB_NotifTokenHexTtlDays"])) _logger.LogWarning("Partner notification hexadecimal token time to live (minutes) configuration is invalid (Partner ID: {PartnerId}).", partnerId?.ToString() ?? "null");
                }
            }

            var nameValues = _notificationDal.GetCompanyNotificationConfiguration(companyId).ToDictionary(x => x.NOTIFICATION_CONFIG_NAME.NAME, x => x.VALUE);
            if (nameValues != null && nameValues.Any())
            {
                if (nameValues.ContainsKey(Configuration.KEY_BCC_EMAIL))
                {
                    if (!config.SetBccEmail(nameValues[Configuration.KEY_BCC_EMAIL])) _logger.LogWarning("Company notification BCC email configuration is invalid (Company ID: {CompanyId}).", companyId);
                }
                if (nameValues.ContainsKey(Configuration.KEY_DIGIT_TOKEN_TIME_TO_LIVE_MINUTES))
                {
                    if (!config.SetDigitTokenTimeToLiveMinutes(nameValues[Configuration.KEY_DIGIT_TOKEN_TIME_TO_LIVE_MINUTES])) _logger.LogWarning("Company notification digit token time to live (minutes) configuration is invalid (Company ID: {CompanyId}).", companyId);
                }
                if (nameValues.ContainsKey(Configuration.KEY_HEADERS))
                {
                    config.SetHeaders(nameValues[Configuration.KEY_HEADERS], out warnings);
                    if (warnings.Any()) _logger.LogWarning("Company notification headers configuration warning(s) (Company ID: {CompanyId}): {Warnings}", companyId, string.Join(" ", warnings));
                }
                if (nameValues.ContainsKey(Configuration.KEY_HEXADECIMAL_TOKEN_TIME_TO_LIVE_MINUTES))
                {
                    if (!config.SetHexadecimalTokenTimeToLiveMinutes(nameValues[Configuration.KEY_HEXADECIMAL_TOKEN_TIME_TO_LIVE_MINUTES])) _logger.LogWarning("Company notification hexadecimal token time to live (minutes) configuration is invalid (Company ID: {CompanyId}).", companyId);
                }
                if (nameValues.ContainsKey(Configuration.KEY_SENDER_EMAIL)) config.SenderEmail = nameValues[Configuration.KEY_SENDER_EMAIL];
                if (nameValues.ContainsKey(Configuration.KEY_SENDER_NAME)) config.SenderName = nameValues[Configuration.KEY_SENDER_NAME];
            }

            return config;
        }

        [Transaction]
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
                        _logger.LogError(ex, "Hangfire: Unable to queue notification items (Company ID: {CompanyId}, Type Template ID: {TypeTemplateId})", companyId, typeTemplateId);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hangfire: Unable to queue notification items");
            }
        }

        [Trace]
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
                    if (!IsFeatureEnabled(entity.COMPANYID, featureId, typeTemplatePartner, entity.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER))
                    {
                        _logger.LogWarning("Feature is disabled. Notification automation skipped (Notification Automation ID: {NotificationAutomationId}).", entity.NOTIFICATIONAUTOMATIONID);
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
                    _logger.LogWarning("Next run time not found. Notification automation skipped (Notification Automation ID: {NotificationAutomationId}).", entity.NOTIFICATIONAUTOMATIONID);
                    continue;
                }

                yield return (entity.NOTIFICATIONAUTOMATIONID, entity.COMPANYID, typeTemplatePartner, entity.TYPETEMPLATEID, entity.LASTRUN ?? DateTime.Today, nextRunTime.Value);
            }
        }

        [Transaction]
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

            if (equityHolder.ACCACTIVATIONSETTING.ToLower() == "blockactivation")
            {
                message = "Equity holder account activation setting is set to block";
                return false;
            }

            if (equityHolder.ACCACTIVATIONSETTING.ToLower() == "bypassoneshare")
            {
                return true;
            }

            if (equityHolder.ACCACTIVATIONSETTING.ToLower() == "requireoneshare" &&
                (sharesOutstanding > 0 || IsEquityHolderEsppEligible(equityHolder)))
            {
                return true;
            }

            message = "Equity holder does not have shares outstanding and/or is not ESPP eligible";
            return false;
        }

        [Trace]
        private bool IsEquityHolderEsppEligible(EMS_EQUITYHOLDER equityHolder)
        {
            if (equityHolder == null)
            {
                return false;
            }

            var translator = new ESPPEnumTranslator();
            int[] validEligibilityStatuses =
            {
                translator.TranslateEsppEligibilityStatus(ESPPEligibilityStatus.EligibleToEnroll),
                translator.TranslateEsppEligibilityStatus(ESPPEligibilityStatus
                    .EligbleToEnrollAndMakeElections)
            };

            IQueryable<ESPP_ELIGIBILITY> esppEligibility = context.ESPP_ELIGIBILITIES
                .AsNoTracking()
                .Where(ee => equityHolder.EQUITYHOLDERCODE.Equals(ee.EQUITYHOLDERCODE) &&
                             ee.COMPANYID == equityHolder.COMPANYID &&
                             !ee.TERMINATIONDATE.HasValue &&
                             validEligibilityStatuses.Any(status => ee.ELIGIBILITYSTATUS == status) &&
                             ee.ESPP_ENROLLMENT_PERIOD.ENROLLMENTENDDATE >= DateTime.Now);

            return esppEligibility.Any();
        }

        [Trace]
        private bool IsFeatureEnabled(decimal companyId, decimal? featureId, Partner partner, decimal? dedicatedFixBrokerId)
        {
            if (featureId.HasValue)
            {
                var isFeatureEnabledResult = _featureRepository.IsFeatureEnabled(featureId.Value, companyId.ToInt());
                bool isFeatureEnabled = isFeatureEnabledResult != null &&
                    isFeatureEnabledResult.Feature != null &&
                    isFeatureEnabledResult.Enabled;

                if (!isFeatureEnabled)
                {
                    _logger.LogWarning("Feature not enabled for company (Feature ID: {FeatureId}, Company ID: {CompanyId}).", isFeatureEnabledResult.Feature.Id, companyId);
                    return false;
                }
                if (isFeatureEnabledResult.IsPartnerFeature)
                {
                    if (partner == null)
                    {
                        _logger.LogWarning("Feature is a partner feature but the notification type template is not associated to a partner (Feature ID: {FeatureId}, Company ID: {CompanyId}).", isFeatureEnabledResult.Feature.Id, companyId);
                        return false;
                    }
                    if (!isFeatureEnabledResult.PartnerIds.Contains(partner.Id))
                    {
                        _logger.LogWarning("The partner associated to the notification type template is not associated to the feature (Partner ID: {PartnerId}, Feature ID: {FeatureId}, Company ID: {CompanyId}).", partner.Id, isFeatureEnabledResult.Feature.Id, companyId);
                        return false;
                    }
                    if (isFeatureEnabledResult.Feature.RequiresDedicatedFixBroker)
                    {
                        if (!dedicatedFixBrokerId.HasValue)
                        {
                            _logger.LogWarning("Company has no dedicated FIX broker configured which is required by the feature (Feature ID: {FeatureId}, Company ID: {CompanyId}).", isFeatureEnabledResult.Feature.Id, companyId);
                            return false;
                        }
                        if (dedicatedFixBrokerId.Value != partner.CompanyId)
                        {
                            _logger.LogWarning("Company's configured dedicated FIX broker does not match the partner (Partner ID: {PartnerId}, Feature ID: {FeatureId}, Company ID: {CompanyId}).", partner.Id, isFeatureEnabledResult.Feature.Id, companyId);
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        [Transaction]
        public void LogEmailProviderAcceptance(decimal queueId)
        {
            NOTIFICATION_QUEUE entity = context.NOTIFICATION_QUEUE.Where(n => n.QUEUEID == queueId).Single();
            entity.QUEUESTATEID = _notificationQueueStateIds.Value[NotificationQueueState.Sent];
            entity.LASTMODDATETIME = DateTime.Now;
            context.SaveChanges();
        }

        [Transaction]
        public void LogQueueItemProcessingFailure(decimal queueId)
        {
            NOTIFICATION_QUEUE entity = context.NOTIFICATION_QUEUE.Where(n => n.QUEUEID == queueId).Single();
            entity.QUEUESTATEID = _notificationQueueStateIds.Value[NotificationQueueState.Failed];
            entity.LASTMODDATETIME = DateTime.Now;
            context.SaveChanges();
        }

        [Trace]
        private string GenerateDigitToken(decimal queueId, int length, DateTime expiration, int maxAttempts)
        {
            var token = _tokenStore.CreateDigitToken(length, expiration, maxAttempts);
            _tokenStore.RelateToken(queueId, token.Id);
            return token.TokenValue;
        }

        [Trace]
        private string GenerateHexToken(decimal queueId, int length, DateTime expiration, int maxAttempts)
        {
            var token = _tokenStore.CreateHexToken(length, expiration, maxAttempts);
            _tokenStore.RelateToken(queueId, token.Id);
            return token.TokenValue;
        }

        [Transaction]
        public void ProcessNotificationQueueItems()
        {
            try
            {
                var readyStateId = _notificationQueueStateIds.Value[NotificationQueueState.Ready];
                var processingStateId = _notificationQueueStateIds.Value[NotificationQueueState.Processing];
                var readyRecords = context.NOTIFICATION_QUEUE.Where(n => n.QUEUESTATEID == readyStateId).ToList();
                foreach (var record in readyRecords)
                {
                    record.QUEUESTATEID = processingStateId;
                    record.LASTMODDATETIME = DateTime.Now;
                }
                context.SaveChanges();

                var queueIds = readyRecords.Select(x => x.QUEUEID).ToList();

                //RESOLVE: Is Waiting a bad feature for async methods? The async method chain starts at sendgrid method send.
                ProcessNotificationQueueItemsAsync(queueIds).Wait();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hangfire: Unable to Process Notification Queue Items");
            }
        }

        [Transaction]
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
                _logger.LogError(ex, "Hangfire: Unable Change QueueStatus Of Items as Ready to be processed");
            }
        }

        [Transaction]
        public AutomatedNotificationConfiguration GetAutomatedNotificationsConfiguration(int companyId)
        {
            var featureTranslator = new FeatureCodeEnumTranslator();
            var onboardingFeatureCode = featureTranslator.TranslateFeatureCode(FeatureCode.Onboarding);
            var isOnboardingFeatureEnabled = _featureRepository.IsFeatureEnabled(onboardingFeatureCode, companyId).Enabled;

            var onboardingNotifications = new List<NotificationConfiguration>();

            if (isOnboardingFeatureEnabled)
            {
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
            }
            else
            {
                _logger.LogWarning("Tried to access a feature flagged item for company ID '{CompanyId}'", companyId);
            }
            onboardingNotifications = _featureService.FilterNotifications(companyId, onboardingNotifications);
            return new AutomatedNotificationConfiguration { OnboardingNotifications = onboardingNotifications };
        }

        [Transaction]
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

            foreach (var onboardingNotification in _featureService.FilterNotifications(companyId, configuration.OnboardingNotifications))
            {
                var notificationEnabled = isOnboardingFeatureEnabled && onboardingNotification.Enabled ? "Y" : "N";
                var notificationAutomationEntity = automationEntities
                    .FirstOrDefault(na => na.NOTIFICATION_TYPE_TEMPLATE.TYPEID == onboardingNotification.TypeId &&
                                          na.NOTIFICATION_TYPE_TEMPLATE.TYPETEMPLATEID == onboardingNotification.TypeTemplateId);

                if (notificationAutomationEntity == null)
                {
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
                }
                else if (!notificationAutomationEntity.ENABLED.Equals(notificationEnabled, StringComparison.Ordinal))
                {
                    // Update the existing record if the "enabled" value has changed
                    notificationAutomationEntity.ENABLED = notificationEnabled;
                }
            }

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "An error occurred saving changes to automated notification settings for company ID '{CompanyId}'", companyId);
                result.Errors.Add("Failed to save notification settings");
                result.CreatedIds.Clear();
            }

            return result;
        }

        [Transaction]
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
                            _logger.LogWarning("Token collision (Token Store IDs: {TokenStoreIds}).", string.Join(", ", matchedTokenIds.Select(x => x.ToString())));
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

        [Transaction]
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

        [Transaction]
        public IEnumerable<decimal> GetNotificationTypeFeatureIds(NotificationTypeCode notificationTypeCode)
        {
            var code = _notificationEnumTranslator.TranslateNotificationTypeCode(notificationTypeCode);
            return _notificationDal.GetFeatureIdsFromNotificationTypeCode(code).AsEnumerable();
        }

        [Transaction]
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

        [Trace]
        private IEnumerable<decimal> GetNotificationEntityTokens(NotificationTypeCode notificationTypeCode, decimal entityId, NotificationQueueType notificationQueueType)
        {
            var code = _notificationEnumTranslator.TranslateNotificationTypeCode(notificationTypeCode);
            return _notificationDal.GetNotificationEntityTokens(entityId, notificationQueueType,
                _notificationDal.GetEntityAssociatedNotificationTypIds(code, entityId, notificationQueueType).ToArray()).ToArray();
        }

        [Trace]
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
                _logger.LogError(ex, "Unable to log sandbox email");
            }
        }

        #region Notification Status
        [Transaction]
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

        [Transaction]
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
        [Trace]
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

        [Trace]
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
                StockOptionId = null,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardId = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                SigningSessionLink = r.VENDORURL,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID,
                PreclearanceId = null
            };
        }

        [Trace]
        private Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, EMS_EQUITYHOLDER, EntityData>> EnvelopeRecipientEquityHolderToEntityData()
        {
            return (q, r, e) => new EntityData()
            {
                Body = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.BODY,
                CompanyContactId = null,
                CompanyDedicatedFixBroker = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER,
                CompanyId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID,
                EmailAddress = r.EMAIL,
                EquityHolderId = e.EQUITYHOLDERID,
                ExerciseId = null,
                FirstName = r.FIRSTNAME,
                StockOptionId = null,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardId = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                SigningSessionLink = r.VENDORURL,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID,
                PreclearanceId = null
            };
        }

        [Trace]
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
                StockOptionId = e.GRANTID,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardId = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                SigningSessionLink = r.VENDORURL,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID,
                PreclearanceId = null
            };
        }

        [Trace]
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
                StockOptionId = null,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardId = a.RSAWARDID,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                SigningSessionLink = r.VENDORURL,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID,
                PreclearanceId = null
            };
        }

        [Trace]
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
                StockOptionId = null,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardId = null,
                SecurityIssueId = s.SECURITYISSUEID,
                SeedCapitalSecurityIssueId = null,
                SigningSessionLink = r.VENDORURL,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID,
                PreclearanceId = null
            };
        }

        [Trace]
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
                StockOptionId = null,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardId = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = s.ID,
                SigningSessionLink = r.VENDORURL,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID,
                PreclearanceId = null
            };
        }

        [Trace]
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
                StockOptionId = g.GRANTID,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardId = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                SigningSessionLink = r.VENDORURL,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID,
                PreclearanceId = null
            };
        }

        [Trace]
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
                StockOptionId = null,
                LastName = r.LASTNAME,
                Phone = r.SMSPHONE,
                QueueStateId = q.QUEUESTATEID,
                RsAwardId = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                SigningSessionLink = r.VENDORURL,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID,
                PreclearanceId = null
            };
        }

        [Trace]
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
                StockOptionId = null,
                LastName = null,
                Phone = null,
                QueueStateId = q.QUEUESTATEID,
                RsAwardId = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                SigningSessionLink = null,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID,
                PreclearanceId = null
            };
        }

        [Trace]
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
                StockOptionId = g.GRANTID,
                LastName = null,
                Phone = null,
                QueueStateId = q.QUEUESTATEID,
                RsAwardId = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                SigningSessionLink = null,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID,
                PreclearanceId = null
            };
        }

        [Trace]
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
                StockOptionId = null,
                LastName = null,
                Phone = null,
                QueueStateId = q.QUEUESTATEID,
                RsAwardId = a.RSAWARDID,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                SigningSessionLink = null,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID,
                PreclearanceId = null
            };
        }


        [Trace]
        private Expression<Func<NOTIFICATION_QUEUE, PRECLEARANCE_REQUEST, EntityData>> GetPreclearanceData()
        {
            return (q, pr) => new EntityData()
            {
                Body = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.BODY,
                CompanyContactId = null,
                CompanyDedicatedFixBroker = null,
                CompanyId = pr.EMS_EQUITYHOLDER.COMPANYID,
                EmailAddress = null,
                EquityHolderId = pr.EQUITYHOLDERID,
                ExerciseId = null,
                FirstName = pr.EMS_EQUITYHOLDER.FIRSTNAME,
                StockOptionId = null,
                LastName = pr.EMS_EQUITYHOLDER.LASTNAME,
                Phone = null,
                QueueStateId = q.QUEUESTATEID,
                RsAwardId = null,
                SecurityIssueId = null,
                SeedCapitalSecurityIssueId = null,
                SigningSessionLink = null,
                Subject = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.SUBJECT,
                TypeTemplateId = q.TYPETEMPLATEID,
                PreclearanceId = pr.PRECLEARANCEID
            };
        }

        [Trace]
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
            public NOTIFICATION_TYPE NotificationType { get; set; }
            public NOTIFICATION_TYPE_TEMPLATE NotificationTypeTemplate { get; set; }
            public NOTIFICATION_AUTOMATION NotificationAutomation { get; set; }
        }

        private class EntityData
        {
            public string Body { get; set; }
            public decimal? CompanyContactId { get; set; }
            public decimal? CompanyDedicatedFixBroker { get; set; }
            public decimal? CompanyId { get; set; }
            public string EmailAddress { get; set; }
            public decimal? EquityHolderId { get; set; }
            public decimal? ExerciseId { get; set; }
            public string FirstName { get; set; }
            public decimal? StockOptionId { get; set; }
            public string LastName { get; set; }
            public string Phone { get; set; }
            public decimal QueueStateId { get; set; }
            public decimal? RsAwardId { get; set; }
            public decimal? SecurityIssueId { get; set; }
            public decimal? SeedCapitalSecurityIssueId { get; set; }
            public string SigningSessionLink { get; set; }
            public string Subject { get; set; }
            public decimal TypeTemplateId { get; set; }
            public decimal? PreclearanceId { get; set; }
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

            [Transaction]
            public bool SetBccEmail(string bccEmail)
            {
                if (string.IsNullOrWhiteSpace(bccEmail)) return true;
                var emailValidator = new EmailAddressAttribute();
                if (!emailValidator.IsValid(bccEmail)) return false;
                BccEmail = bccEmail;
                return true;
            }

            [Transaction]
            public void SetHeaders(string jsonDictionary, out List<string> warnings)
            {
                warnings = new List<string>();
                if (!string.IsNullOrWhiteSpace(jsonDictionary))
                {
                    try
                    {
                        var dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonDictionary);
                        if (dictionary == null)
                        {
                            warnings.Add("JSON deserialization resulted in a null object.");
                            return;
                        }
                        foreach (var keyValue in dictionary)
                        {
                            if (string.IsNullOrWhiteSpace(keyValue.Key))
                            {
                                warnings.Add("Null or white space header name encountered.");
                                continue;
                            }
                            if (string.IsNullOrWhiteSpace(keyValue.Value))
                            {
                                warnings.Add("Null or white space header value encountered.");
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
                        throw new InvalidOperationException("Unexpected exception configuring notification headers from JSON", ex);
                    }
                }
                return;
            }

            [Transaction]
            public bool SetDigitTokenTimeToLiveMinutes(string digitTokenTimeToLiveMinutes)
            {
                if (string.IsNullOrWhiteSpace(digitTokenTimeToLiveMinutes)) return true;
                if (!int.TryParse(digitTokenTimeToLiveMinutes, out int result)) return false;
                DigitTokenTimeToLiveMinutes = result;
                return true;
            }

            [Transaction]
            public bool SetHexadecimalTokenTimeToLiveMinutes(string hexadecimalTokenTimeToLiveMinutes)
            {
                if (string.IsNullOrWhiteSpace(hexadecimalTokenTimeToLiveMinutes)) return true;
                if (!int.TryParse(hexadecimalTokenTimeToLiveMinutes, out int result)) return false;
                HexadecimalTokenTimeToLiveMinutes = result;
                return true;
            }
        }
        #endregion
    }
}