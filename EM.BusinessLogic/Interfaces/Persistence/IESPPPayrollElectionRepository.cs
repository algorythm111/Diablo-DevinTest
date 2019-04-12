using System.Collections.Generic;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPPayrollElectionRepository
    {
        List<ESPPPayrollElectionShallow> GetESPPPayrollElections(int companyId, int equityHolderId);
        List<ESPPPayrollElectionHistoryShallow> GetESPPPayrollElectionHistory(int companyId, int equityHolderId);
    }
}
