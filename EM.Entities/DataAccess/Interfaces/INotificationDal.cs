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
        IEnumerable<NOTIFICATION_AUTOMATION> GetNotificationAutomationEnabled();
        IDictionary<decimal, IEnumerable<decimal>> GetPartnerNotificationSchedulesIdsForTypeTemplateIds(decimal partnerId);
        DateTime? FEmsGetScheduledTime_FirstOrDefault(decimal scheduleId);
        decimal? GetPartnerId(decimal companyId);
        decimal? GetTypeTemplateId(decimal partnerId, string typeCode);
    }
}
