using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Notifications;
using EM.BusinessLogic.Notifications.Enums;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.PartnerIntegration;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface INotificationRepository
    {
        ISaveResult QueueNotifications(IEnumerable<int> equityHolderIds, decimal typeTemplateId, bool isManual, DateTime? sendAfter);
        ISaveResult QueueNotifications(IEnumerable<(decimal companyId, decimal equityHolderId)> participantsInfo, Partner partner, NotificationTypeCode notificationTypeCode, bool isManual);
        ISaveResult QuickSendNotification(int equityHolderId, int typeTemplateId, bool isManual, DateTime? sendAfter);
        Dictionary<string, string> GetCertentTrackingIdForOutboundEmail(int queueId);
        void LogEmailProviderAcceptance(int queueId);
        void LogQueueItemProcessingFailure(int queueId);
        Task ProcessNotificationQueueItemAsync(int queueId);
        void ProcessNotificationQueueItems();
        void ChangeQueueStatusOfItemsReadyToBeProcessed();
        void QueueItemsForProcessing();
        AutomatedNotificationConfiguration GetAutomatedNotificationsConfiguration(int companyId);
        ISaveResult UpdateAutomatedNotificationsConfiguration(AutomatedNotificationConfiguration automatedNotificationConfiguration, int companyId);
        NotificationTokenAttemptResult AttemptNotificationToken(NotificationToken notificationToken);
        void IncrementNotificationTokenAttempts(NotificationToken notificationToken);
        int? GetNotificationGroupFeatureId(NotificationGroupCode notificationGroupCode);
        int? GetTwoFactorTypeTemplateId(NotificationGroupCode notificationGroupCode, int companyId, int? partnerId);
        List<NotificationStatus> GetNotificationStatusForCompanyParticipants(int companyId);
        bool IsParticipantOnboardingEligible(int companyId, int equityHolderId, int? brokerId, out string message);

        Task<ISaveResult> UpdateCompanyAutomatedNotificationSettings(AutomatedNotificationConfiguration configuration,
            int companyId, CancellationToken token);
    }
}