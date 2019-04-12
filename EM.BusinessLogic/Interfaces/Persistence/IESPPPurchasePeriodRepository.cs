using System.Collections.Generic;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPPurchasePeriodRepository
    {
        List<ESPPPurchasePeriodShallow> GetESPPPurchasePeriodsByEquityHolderCode(int companyId, string equityHolderCode);
        List<ESPPPurchasePeriodShallow> GetESPPPurchasePeriodsByEquityHolderId(int companyId, int equityHolderId);
    }
}
