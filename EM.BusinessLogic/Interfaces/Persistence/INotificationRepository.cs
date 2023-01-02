using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Notifications;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.PartnerIntegration;
using EM.DTO;
using EM.DTO.Common;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface INotificationRepository
    {
        ISaveResult QueueNotifications(IEnumerable<int> equityHolderIds, decimal typeTemplateId, bool isManual, DateTime? sendAfter);
        ISaveResult QueueNotifications(IEnumerable<(decimal companyId, decimal equityHolderId)> participantsInfo, Partner partner,
            NotificationTypeCode notificationTypeCode, bool isManual);
        IEnumerable<(decimal entityId, decimal? queueid, bool successful)> QueueNotification(decimal companyId, IEnumerable<(NotificationTypeCode notificationTypeCode, NotificationQueueType notificationQueueType, decimal entityId)> entities, bool useDefaultIfAutomationNotFound);
        ISaveResult QuickSendNotification(int equityHolderId, int typeTemplateId, bool isManual, DateTime? sendAfter);
        decimal QueueNewNotification(decimal typeTemplateId, NotificationQueueType notificationQueueType, decimal entityId, NotificationQueueState queueState, bool isManual, DateTime? sendAfter);
        Dictionary<string, string> GetCertentTrackingIdForOutboundEmail(decimal queueId);
        void LogEmailProviderAcceptance(decimal queueId);
        void LogQueueItemProcessingFailure(decimal queueId);
        string GetSendgridWebhookKey();
        void ChangeQueueStatusOfItemsReadyToBeProcessed();
        void QueueItemsForProcessing();
        AutomatedNotificationConfiguration GetAutomatedNotificationsConfiguration(int companyId);
        NotificationTokenAttemptResult AttemptNotificationToken(NotificationToken notificationToken);
        void IncrementNotificationTokenAttempts(NotificationToken notificationToken);
        IEnumerable<decimal> GetNotificationTypeFeatureIds(NotificationTypeCode notificationTypeCode);
        decimal? GetNotificationTypeTemplate(NotificationTypeCode notificationTypeCode, decimal companyId, decimal? partnerId);
        Task<(List<NotificationStatus> data, int count)> GetNotificationStatusForCompanyParticipants(int companyId, int page, int pageSize, Dictionary<string, List<string>> filters, SortDTO sort, CancellationToken cancellationToken);
        ISaveResult RetryNotifications(params decimal[] queueids);
        bool IsParticipantOnboardingEligible(int companyId, int equityHolderId, int? brokerId, out string message);

        ISaveResult UpdateAutomatedNotificationConfiguration(AutomatedNotificationConfiguration configuration, int companyId);
        bool QueueIdExists(decimal id, decimal companyId);
        /// <summary>
        /// Tech Debt. Do not use! Refactor me as part of:
        /// https://tfs.certent.com/em/EM/_workitems/edit/57520
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="entities"></param>
        /// <returns></returns>
        IEnumerable<(decimal entityId, decimal? queueid, bool successful)> QueueNotificationNoSchedule(decimal companyId, IEnumerable<(NotificationTypeCode notificationTypeCode, NotificationQueueType notificationQueueType, decimal entityId)> entities);
        bool TryGetCompanyTypeTemplateIdAndNextScheduledRunTime(decimal companyId, NotificationTypeCode notificationTypeCode, bool useDefaultIfAutomationNotFound, out decimal? typeTemplateId, out DateTime? nextRunTime);
        decimal GetNotificationQueueStateId(NotificationQueueState ready);
        EntityData GetEntityData(decimal queueId);
        IEnumerable<string> GetRecipients(EntityData entity);
        bool IsFeatureEnabled(decimal companyId, decimal? featureId, Partner partner, decimal? dedicatedFixBrokerId);
        Notifications.Configuration GetNotificationConfiguration(decimal companyId, decimal? partnerId, Dictionary<string, string> partnerDictionary);
        List<decimal> GetTypeTemplateFeatureIds(decimal typeTemplateId);
        Task<bool> SendEmailAsync(decimal queueId, bool inSandboxMode, IEnumerable<string> recipients, RenderedEmail renderedEmail, Notifications.Configuration config, string sendgridApiKey);
        Task<NotificationEmailSandbox> GetNotficationEmailSandbox(int id, CancellationToken cancellationToken = default);
        Task<(int count, List<NotificationEmailSandbox> data)> GetNotficationEmailSandboxList(
                int pageSize,
                int page,
                Dictionary<string, List<string>> filters = null,
                SortDTO sort = null,
                CancellationToken cancellationToken = default);
    }
}