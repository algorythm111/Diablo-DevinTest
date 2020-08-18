using EM.BusinessLogic.Notifications.Enums;
using System;
using System.Collections.Generic;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface INotificationQualifierDal
    {
        IEnumerable<(NotificationQueueType notificationQueueType, decimal entityId)> GetEquityHolderIdsFromWorkFlowContainingOptionGrantedNotQueued(decimal companyID, decimal typeTemplateId, string queueStateCode, string grantStatus, string workflowItemCode, DateTime onOrAfter);
        IEnumerable<(NotificationQueueType notificationQueueType, decimal entityId)> GetEquityHolderIdsFromWorkFlowContainingRsAwardGrantedNotQueued(decimal companyID, decimal typeTemplateId, string queueStateCode, string grantStatus, string workflowItemCode, DateTime onOrAfter);
        IEnumerable<decimal> GetEquityHolderIdsWithNotificationQueueRecordsNotInGivenState(decimal typeTemplateId, decimal queueStateId, NotificationQueueType notificationQueueType);
        IEnumerable<decimal> GetEquityHolderIds_PkgNotification_SpGetValidData(decimal brokerId, decimal companyId, string notificationTypeCode);
        decimal? GetNotificationQueueSateId(string notificationQueueState);
        string GetNotificationTypeTemplateTypeCode(decimal typeTemplateId);
        IEnumerable<(NotificationQueueType notificationQueueType, decimal entityId)> GetEquityHolderIds_OptionsExpiring(decimal companyId, DateTime dateAfter, DateTime dateBefore, decimal typeTemplateId, decimal queueStateId, string grantStatus);
    }
}
