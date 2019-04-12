using EM.BusinessLogic.ESPP;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPEmployeeTransactionRepository
    {
        List<ESPPContribution> GetESPPContributionsByEquityHolderId(int companyId, int equityHolderId);
        List<ESPPEmployeeTransactionShallow> GetESPPEmployeeTransactions(int companyId, int equityHolderId);
        List<ESPPPurchase> GetESPPPurchasesByEquityHolderId(int companyId, int equityHolderId);
    }
}
