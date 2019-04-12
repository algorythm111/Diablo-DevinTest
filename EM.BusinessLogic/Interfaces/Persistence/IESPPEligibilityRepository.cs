using System.Collections.Generic;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPEligibilityRepository
    {
        List<ESPPEligibility> GetESPPEligibilitiesByEquityHolderId(int companyId, int equityHolderId);
        List<ESPPEligibilityShallow> GetESPPEligibilitiesByEquityHolderIdShallow(int companyId, int equityHolderId);
        List<ESPPEligibilityShallow> GetESPPEligibilitiesByEquityHolderCode(int companyId, string equityHolderCode);
    }
}
