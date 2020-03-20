using System;
using System.Collections.Generic;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface INotificationQualifierDal
    {
        IEnumerable<(decimal EquityHolderId, decimal? TransactionId)> GetEquityHolderIdsFromWorkFlowContainingOptionGrantedNotQueued(decimal companyID, decimal typeTemplateId, string queueStateCode, string grantStatus, string workflowItemCode, DateTime onOrAfter);
        IEnumerable<(decimal EquityHolderId, decimal? TransactionId)> GetEquityHolderIdsFromWorkFlowContainingRsAwardGrantedNotQueued(decimal companyID, decimal typeTemplateId, string queueStateCode, string grantStatus, string workflowItemCode, DateTime onOrAfter);
        IEnumerable<decimal> GetEquityHolderIdsWithNotificationQueueRecordsNotInGivenState(decimal typeTemplateId, decimal queueStateId);
        IEnumerable<decimal> GetEquityHolderIds_PkgNotification_SpGetValidData(decimal brokerId, decimal companyId, string notificationTypeCode);
        decimal? GetNotificationQueueSateId(string notificationQueueState);
        string GetNotificationTypeTemplateTypeCode(decimal typeTemplateId);
        IEnumerable<(decimal EquityHolderId, decimal? TransactionId)> GetEquityHolderIds_OptionsExpiring(decimal companyId, DateTime dateAfter, DateTime dateBefore, decimal typeTemplateId, decimal queueStateId, string grantStatus);
    }
}
