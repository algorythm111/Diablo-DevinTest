using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.PartnerIntegration;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface INotificationQualifierRepository
    {
        IEnumerable<(NotificationQueueType notificationQueueType, decimal entityId)> GetQualifiedEntityIds(decimal companyId, decimal typeTemplateId, DateTime lastRun, Partner partner = null);
        List<NotificationTypeCode> GetNotificationTypeWithAutomationSupport();
    }
}
