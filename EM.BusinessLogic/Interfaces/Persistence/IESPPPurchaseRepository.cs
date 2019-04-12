using System.Collections.Generic;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPPurchaseRepository
    {
        List<ESPPPurchaseShallow> GetESPPPurchases(int companyId, int equityHolderId);
    }
}
