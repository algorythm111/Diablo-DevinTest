using EM.BusinessLogic.Communications;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Notifications;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.PartnerIntegration;
using EM.BusinessLogic.TokenStore.Enums;
using EM.DTO.Common;
using EM.Entities.Awards;
using EM.Entities.CompanyContacts;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.ESPP;
using EM.Entities.Exercises;
using EM.Entities.Extensions;
using EM.Entities.Helpers;
using EM.Entities.Notifications;
using EM.Entities.Preclearance;
using EM.Entities.Results;
using EM.Entities.Securities;
using EM.Utilities;
using EM.Utilities.Extensions;
using EM.Utilities.Interfaces;
using LinqKit;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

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
        private readonly NotificationEnumTranslator _notificationEnumTranslator;
        private Lazy<Dictionary<NotificationQueueState, decimal>> _notificationQueueStateIds;
        private readonly ILogger<NotificationRepository> _logger;
        private readonly IFeatureService _featureService;
        private readonly IEmConfiguration _emConfiguration;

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
            IEmConfiguration emConfiguration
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
        }

        public decimal GetNotificationQueueStateId(NotificationQueueState notificationQueueState)
        {
            return _notificationQueueStateIds.Value[notificationQueueState];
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

        [Transaction]
        public bool TryGetCompanyTypeTemplateIdAndNextScheduledRunTime(decimal companyId, NotificationTypeCode notificationTypeCode, bool useDefaultIfAutomationNotFound, out decimal? typeTemplateId, out DateTime? nextRunTime)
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
                else
                {
                    // if automation found with no schedule and doesn't belong to partner schedule, its user defined template
                    nextRunTime = DateTime.Now;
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
                    _logger.LogError("Next run time not found. (Notification Automation ID: {NotificationAutomationId})", automations[0].NOTIFICATIONAUTOMATIONID);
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
            result.CreatedIds.Add((int)queueId);

            return result;
        }

        [Transaction]
        public decimal QueueNewNotification(decimal typeTemplateId, NotificationQueueType notificationQueueType, decimal entityId, NotificationQueueState queueState, bool isManual, DateTime? sendAfter)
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

            _logger.LogDebug("Notification {NotificationQueueId} queued (Type Template ID: {NotificationTypeTemplateId}, State: {NotificationQueueState}, Type: {NotificationQueueType}, Entity ID: {EntityId}, Manual: {IsManual}, Send After: {SendAfter})",
                entity.QUEUEID, typeTemplateId, queueState, notificationQueueType, entityId, isManual, sendAfter);
            
            return entity.QUEUEID;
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
        public string GetSendgridWebhookKey()
        {
            string sendgridWebhookKey = context.EMS_SCHEMA_PROPERTIES.FirstOrDefault(a => a.NAME.ToUpper() == "SENDGRID_WEBHOOK_KEY")?.VALUE;

            if (string.IsNullOrWhiteSpace(sendgridWebhookKey))
            {
                _logger.LogError("Schema properties not configured correctly for processing sendgrid webhooks");
            }
            return sendgridWebhookKey;
        }

        [Transaction]
        public IEnumerable<string> GetRecipients(EntityData entity)
        {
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

            return recipients;
        }

        [Transaction]
        public EntityData GetEntityData(decimal queueId)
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

            return entity;
        }

        [Transaction]
        public List<decimal> GetTypeTemplateFeatureIds(decimal typeTemplateId)
        {
            return _notificationDal.GetTypeTemplateFeatureIds(typeTemplateId).ToList();
        }

        [Transaction]
        public async Task<bool> SendEmailAsync(
            decimal queueId,
            bool inSandboxMode,
            IEnumerable<string> recipients,
            RenderedEmail renderedEmail,
            Configuration config,
            string sendgridApiKey
            )
        {
            Dictionary<string, string> certentIdentifierDictionary = GetCertentTrackingIdForOutboundEmail(queueId);

            if (inSandboxMode)
            {
                //DEVNOTE: Adding the email details to log if sandbox mode is set to true. No reference to EM.Entites in EM.Business Logic
                //This beats the separation of concerns but limited due to existing design.
                LogSandBoxEmail(string.Join("; ", recipients), renderedEmail.Subject, renderedEmail.Body, config.SenderEmail, config.BccEmail);
            }

            bool result = await _sendgrid.SendEmail(
                    recipients,
                    renderedEmail,
                    certentIdentifierDictionary,
                    sendgridApiKey,
                    config.SenderEmail,
                    config.SenderName,
                    config.BccEmail,
                    config.Headers).ConfigureAwait(false);

            return result;
        }

        [Trace]
        public Configuration GetNotificationConfiguration(decimal companyId, decimal? partnerId, Dictionary<string, string> partnerDictionary)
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
            var automatedSupport = _notificationQualifierRepository.GetNotificationTypeWithAutomationSupport().Select(x => _notificationEnumTranslator.TranslateNotificationTypeCode(x)).ToList();

            foreach (var entity in _notificationDal.GetNotificationAutomationEnabled().Where(x => automatedSupport.Contains(x.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE)))
            {
                if (!_featureRepository.IsNotificationAutomationEnabled(entity.COMPANYID))
                {
                    _logger.LogInformation("Notification Automation is disabled for company {CompanyId}", entity.COMPANYID);
                    continue;
                }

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

                var allFeaturesEnabled = featureIds.All(featureId => IsFeatureEnabled(entity.COMPANYID, featureId, typeTemplatePartner, entity.BS__EMS_COMPANY.COMPANYDEDICATEDFIXBROKER));
                if (!allFeaturesEnabled)
                {
                    _logger.LogWarning("Feature is disabled. Notification automation skipped (Notification Automation ID: {NotificationAutomationId}).", entity.NOTIFICATIONAUTOMATIONID);
                    continue;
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
        public bool IsFeatureEnabled(decimal companyId, decimal? featureId, Partner partner, decimal? dedicatedFixBrokerId)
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

        [Transaction]
        public void ChangeQueueStatusOfItemsReadyToBeProcessed()
        {
            try
            {
                var readyNotificationQueueStateId = GetNotificationQueueStateId(NotificationQueueState.Ready);
                var queueStateIds = new[]
                {
                    GetNotificationQueueStateId(NotificationQueueState.Queued),
                    GetNotificationQueueStateId(NotificationQueueState.Retry)
                };

                var queueItems = context.NOTIFICATION_QUEUE
                    .Where(n => queueStateIds.Contains(n.QUEUESTATEID));

                foreach (NOTIFICATION_QUEUE queueItem in queueItems)
                {
                    if (queueItem.SENDAFTER == null || queueItem.SENDAFTER < DateTime.Now)
                    {
                        queueItem.QUEUESTATEID = readyNotificationQueueStateId;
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

        public async Task<(int count, List<NotificationEmailSandbox> data)> GetNotficationEmailSandboxList(
            int pageSize,
            int page,
            Dictionary<string, List<string>> filters = null,
            SortDTO sort = null,
            CancellationToken cancellationToken = default)
        {
            var selector = context.NOTIFICATION_EMAILSANDBOX
                .Select(x => new NotificationEmailSandbox()
                {
                    EmailBcc = x.EMAILBCC,
                    EmailBody = pageSize == 1 ? x.EMAILBODY : null,
                    EmailId = (int)x.EMAILID,
                    EmailSubject = x.EMAILSUBJECT,
                    SentAt = x.SENTAT,
                    SentFrom = x.SENTFROM,
                    SentTo = x.SENTTO,
                });

            var predicate = PredicateBuilder.True<NotificationEmailSandbox>()
                .AndNumberExactFilter(x => x.EmailId, filters)
                .AndStringFilter(x => x.SentTo, filters)
                .AndStringFilter(x => x.SentFrom, filters)
                .AndStringFilter(x => x.EmailSubject, filters)
                .AndStringFilter(x => x.EmailBcc, filters)
                .AndDateFilter(x => x.SentAt, filters)
                .Expand();

            var query = selector.Where(predicate)
                .OrderByDescending(x => 0)
                .Sort(x => x.EmailBcc, sort)
                .Sort(x => x.SentTo, sort)
                .Sort(x => x.SentFrom, sort)
                .Sort(x => x.EmailSubject, sort)
                .Sort(x => x.EmailId, sort)
                .Sort(x => x.SentAt, sort)
                .AsExpandable();

            var count = await query.CountAsync(cancellationToken);
            var data = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
            return (count, data);
        }

        public async Task<NotificationEmailSandbox> GetNotficationEmailSandbox(int id, CancellationToken cancellationToken = default)
        {
            var filter = new Dictionary<string, List<string>>();
            filter.Add(nameof(NotificationEmailSandbox.EmailId).FormatCamelCase(), new List<string>() { id.ToString() });
            var list = await GetNotficationEmailSandboxList(1, 1, filter, null, cancellationToken);
            return list.data.FirstOrDefault();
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

        [Transaction]
        public async Task<(List<NotificationStatus> data, int count)> GetNotificationStatusForCompanyParticipants(
            int companyId,
            int page,
            int pageSize,
            Dictionary<string, List<string>> filters,
            SortDTO sort,
            CancellationToken cancellationToken = default)
        {
            string notificationQueueStateQueued = _notificationEnumTranslator
                .TranslateNotificationQueueState(NotificationQueueState.Queued).ToUpper();
            var equityHolderSelector = EquityHolderToNotificationStatus();
            var recipientSelector = EnvelopeRecipientToNotificationStatus();

            var baseQuery = context.NOTIFICATION_QUEUE
                .LeftJoin(
                    context.EMS_EQUITYHOLDERS.Where(x => x.COMPANYID == companyId),
                    q => new { Type = q.NotificationQueueType, ID = q.ENTITYID },
                    e => new { Type = NotificationQueueType.EquityHolderId, ID = e.EQUITYHOLDERID },
                    (q, e) => new { q, e = e == null ? null : equityHolderSelector.Invoke(q, e) })
                .LeftJoin(
                    context.BS__EMS_OPTION_GRANTS.Where(x => x.COMPANYID == companyId),
                    x => new { Type = x.q.NotificationQueueType, ID = x.q.ENTITYID },
                    g => new { Type = NotificationQueueType.GrantId, ID = g.GRANTID },
                    (x, g) => new { x.q, x.e, g = g == null ? null : equityHolderSelector.Invoke(x.q, g.EMS_EQUITYHOLDER) })
                .LeftJoin(
                    context.EMS_RS_AWARDS.Where(x => x.COMPANYID == companyId),
                    x => new { Type = x.q.NotificationQueueType, ID = x.q.ENTITYID },
                    ra => new { Type = NotificationQueueType.RsAwardId, ID = ra.RSAWARDID },
                    (x, ra) => new { x.q, x.e, x.g, ra = ra == null ? null : equityHolderSelector.Invoke(x.q, ra.EMS_EQUITYHOLDER) })
                .LeftJoin(
                    context.DOCUMENT_ENVELOPE_RECIPIENTS.Where(x => x.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId),
                    x => new { Type = x.q.NotificationQueueType, ID = x.q.ENTITYID },
                    er => new { Type = NotificationQueueType.DocumentEnvelopeRecipientId, ID = er.DOCUMENTENVELOPERECIPIENTID },
                    (x, er) => new { x.q, x.e, x.g, x.ra, er = er == null ? null : recipientSelector.Invoke(x.q, er) })
                .LeftJoin(
                    context.PRECLEARANCE_REQUESTS.Where(x => x.EMS_EQUITYHOLDER.COMPANYID == companyId),
                    x => new { Type = x.q.NotificationQueueType, ID = x.q.ENTITYID },
                    ra => new { Type = NotificationQueueType.PreclearanceRequestId, ID = ra.PRECLEARANCEID },
                    (x, pc) => new { x.q, x.e, x.g, x.ra, x.er, pc = pc == null ? null : equityHolderSelector.Invoke(x.q, pc.EMS_EQUITYHOLDER) })
                .Select(x => x.e ?? x.g ?? x.ra ?? x.er ?? x.pc)
                .Where(x => x != null);

            var filterQuery = baseQuery
                .AsExpandable()
                .Where(x => x.FirstName, x => x.FirstName, filters)
                .Where(x => x.LastName, x => x.LastName, filters)
                .Where(x => x.EmailAddress, x => x.EmailAddress, filters)
                .Where(x => x.TemplateName, x => x.TemplateName, filters)
                .WhereSimpleEnum(x => x.Status, x => x.Status, filters)
                .Where(x => x.SendAfter, x => x.SendAfter, filters)
                .Where(x => x.QueueTimeStamp, x => x.QueueTimeStamp, filters)
                .Where(x => x.LastModifiedDate, x => x.LastModifiedDate, filters)
                .Where(x => x.EquityHolderCode, x => x.EquityHolderCode, filters)
                .Where(x => x.IsManualEmail, x => x.IsManualEmail, filters)
                ;

            var sortQuery = !string.IsNullOrWhiteSpace(sort?.SortColumn)
                ? filterQuery.OrderBy(x => 0)
                    .Sort(x => x.FirstName, sort)
                    .Sort(x => x.LastName, sort)
                    .Sort(x => x.EmailAddress, sort)
                    .Sort(x => x.TemplateName, sort)
                    .Sort(x => x.Status, sort)
                    .Sort(x => x.SendAfter, sort)
                    .Sort(x => x.QueueTimeStamp, sort)
                    .Sort(x => x.LastModifiedDate, sort)
                    .Sort(x => x.EquityHolderCode, sort)
                    .Sort(x => x.IsManualEmail, sort)
                : filterQuery
                    .OrderByDescending(x => x.Status.ToUpper() == notificationQueueStateQueued)
                    .ThenByDescending(x => x.SendAfter);

            var query = sortQuery
                .Skip(pageSize * (page - 1))
                .Take(pageSize);

            var data = await query.ToListAsync(cancellationToken);
            var count = await filterQuery.CountAsync(cancellationToken);

            return (data, count);
        }

        [Transaction]
        public ISaveResult RetryNotifications(params decimal[] queueids)
        {
            var result = new SaveResult();
            try
            {
                var retryStateId = GetNotificationQueueStateId(NotificationQueueState.Retry);
                var failedStateId = GetNotificationQueueStateId(NotificationQueueState.Failed);
                using (var transaction = context.BeginTransaction())
                {
                    var entities = context.NOTIFICATION_QUEUE
                        .Where(x => queueids.Contains(x.QUEUEID) && x.QUEUESTATEID == failedStateId);
                    foreach (var entity in entities)
                    {
                        entity.QUEUESTATEID = retryStateId;
                        entity.LASTMODDATETIME = DateTime.Now;
                        result.CreatedIds.Add(entity.QUEUEID.ToInt());
                    }
                    result.RecordsChanged = context.SaveChanges();
                    transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to retry notifications: {QueueIds}", string.Join("; ", queueids));
                result.AddError("Unable to retry notifications");
            }
            return result;
        }

        [Transaction]
        public bool QueueIdExists(decimal id, decimal companyId)
        {
            return _notificationDal.QueueIdExists(id, companyId);
        }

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
                PreclearanceId = null,
                DocumentPackageId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                DocumentEnvelopeId = r.DOCUMENTENVELOPEID,
                DocumentEnvelopeRecipientId = r.DOCUMENTENVELOPERECIPIENTID,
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
                PreclearanceId = null,
                DocumentPackageId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                DocumentEnvelopeId = r.DOCUMENTENVELOPEID,
                DocumentEnvelopeRecipientId = r.DOCUMENTENVELOPERECIPIENTID,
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
                PreclearanceId = null,
                DocumentPackageId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                DocumentEnvelopeId = r.DOCUMENTENVELOPEID,
                DocumentEnvelopeRecipientId = r.DOCUMENTENVELOPERECIPIENTID,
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
                PreclearanceId = null,
                DocumentPackageId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                DocumentEnvelopeId = r.DOCUMENTENVELOPEID,
                DocumentEnvelopeRecipientId = r.DOCUMENTENVELOPERECIPIENTID,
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
                PreclearanceId = null,
                DocumentPackageId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                DocumentEnvelopeId = r.DOCUMENTENVELOPEID,
                DocumentEnvelopeRecipientId = r.DOCUMENTENVELOPERECIPIENTID,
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
                PreclearanceId = null,
                DocumentPackageId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                DocumentEnvelopeId = r.DOCUMENTENVELOPEID,
                DocumentEnvelopeRecipientId = r.DOCUMENTENVELOPERECIPIENTID,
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
                PreclearanceId = null,
                DocumentPackageId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                DocumentEnvelopeId = r.DOCUMENTENVELOPEID,
                DocumentEnvelopeRecipientId = r.DOCUMENTENVELOPERECIPIENTID,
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
                PreclearanceId = null,
                DocumentPackageId = r.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                DocumentEnvelopeId = r.DOCUMENTENVELOPEID,
                DocumentEnvelopeRecipientId = r.DOCUMENTENVELOPERECIPIENTID,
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
                PreclearanceId = null,
                DocumentPackageId = null,
                DocumentEnvelopeId = null,
                DocumentEnvelopeRecipientId = null,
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
                PreclearanceId = null,
                DocumentPackageId = null,
                DocumentEnvelopeId = null,
                DocumentEnvelopeRecipientId = null,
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
                PreclearanceId = null,
                DocumentPackageId = null,
                DocumentEnvelopeId = null,
                DocumentEnvelopeRecipientId = null,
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
                PreclearanceId = pr.PRECLEARANCEID,
                DocumentPackageId = null,
                DocumentEnvelopeId = null,
                DocumentEnvelopeRecipientId = null,
            };
        }

        [Trace]
        private Expression<Func<NOTIFICATION_QUEUE, EMS_EQUITYHOLDER, NotificationStatus>> EquityHolderToNotificationStatus()
        {
            return (q, e) => new NotificationStatus()
            {
                QueueId = q.QUEUEID,
                Equityholderid = e.EQUITYHOLDERID,
                EquityHolderCode = e.EQUITYHOLDERCODE,
                FirstName = e.FIRSTNAME,
                LastName = e.LASTNAME,
                EmailAddress = e.EMAILADDRESS,
                IsManualEmail = q.MANUAL,
                LastModifiedDate = q.LASTMODDATETIME,
                TemplateName = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.TEMPLATECODE,
                NotificationType = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NAME,
                SendAfter = q.SENDAFTER,
                Status = q.NOTIFICATION_QUEUE_STATE.QUEUESTATECODE,
                QueueTimeStamp = q.QUEUETIMESTAMP
            };
        }

        [Trace]
        private Expression<Func<NOTIFICATION_QUEUE, DOCUMENT_ENVELOPE_RECIPIENT, NotificationStatus>> EnvelopeRecipientToNotificationStatus()
        {
            return (q, e) => new NotificationStatus()
            {
                QueueId = q.QUEUEID,
                Equityholderid = default,
                EquityHolderCode = default,
                FirstName = e.FIRSTNAME,
                LastName = e.LASTNAME,
                EmailAddress = e.EMAIL,
                IsManualEmail = q.MANUAL,
                LastModifiedDate = q.LASTMODDATETIME,
                TemplateName = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.TEMPLATECODE,
                NotificationType = q.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.NAME,
                SendAfter = q.SENDAFTER,
                Status = q.NOTIFICATION_QUEUE_STATE.QUEUESTATECODE,
                QueueTimeStamp = q.QUEUETIMESTAMP
            };
        }

        private class NotificationSettingsAggregate
        {
            public NOTIFICATION_TYPE NotificationType { get; set; }
            public NOTIFICATION_TYPE_TEMPLATE NotificationTypeTemplate { get; set; }
            public NOTIFICATION_AUTOMATION NotificationAutomation { get; set; }
        }
    }
}