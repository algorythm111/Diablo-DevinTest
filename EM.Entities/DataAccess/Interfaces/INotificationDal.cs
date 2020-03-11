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
        (decimal? partnerId, decimal? companyId, decimal? equityHolderId) GetLotInfo(decimal lotId);
        decimal GetTypeTemplateId(decimal partnerId, string typeCode);
    }
}
