using EM.Entities.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface INotificationDal
    {
        DateTime? FEmsGetScheduledTime_FirstOrDefault(decimal scheduleId);
        NOTIFICATION_AUTOMATION GetNotificationAutomationById(decimal notificationAutomationId);
        IEnumerable<NOTIFICATION_AUTOMATION> GetNotificationAutomationEnabled();
        IEnumerable<decimal> GetNotificationAutomationEnabledCompanies(decimal typeTemplateId);
        IDictionary<decimal, IEnumerable<decimal>> GetPartnerNotificationSchedulesIdsForTypeTemplateIds(decimal partnerId);
        decimal? GetTypeTemplateId(decimal partnerId, string typeCode);
        bool QueueIdExists(decimal id, decimal companyId);
    }
}
