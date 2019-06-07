using System.Collections.Generic;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPPayrollElectionRepository
    {
        List<ESPPPayrollElectionShallow> GetESPPPayrollElections(int companyId, int equityHolderId);
        List<ESPPPayrollElectionShallow> GetESPPPayrollElectionHistory(int companyId, int equityHolderId, bool includeDeleted);
    }
}
