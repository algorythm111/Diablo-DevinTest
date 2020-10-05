using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IAnalyticsRepository
    {
        ISaveResult DeleteManagementCarveOut(int managementCarveOutId, int companyId);
        ManagementCarveOutSecurity GetManagementCarveOut(int managementCarveOutId);
        List<ManagementCarveOut> GetManagementCarveOutList(int companyId);
    }
}