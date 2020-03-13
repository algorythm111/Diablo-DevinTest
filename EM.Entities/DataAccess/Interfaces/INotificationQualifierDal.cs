using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface INotificationQualifierDal
    {
        IEnumerable<decimal> GetEquityHolderIdsWithNotificationQueueRecordsNotInGivenState(decimal typeTemplateId, decimal queueStateId);
        IEnumerable<decimal> GetEquityHolderIds_PkgNotification_SpGetValidParticipants(decimal brokerId, decimal companyId, string notificationTypeCode);
        decimal GetNotificationQueueSateId(string notificationQueueState);
        string GetNotificationTypeTemplateTypeCode(decimal typeTemplateId);
        byte[] GetParticipantAdvisorAccountNumber(decimal equityHolderId, decimal brokerId);
        decimal? GetCompanyDedicatedFixBroker(decimal companyId);
    }
}
