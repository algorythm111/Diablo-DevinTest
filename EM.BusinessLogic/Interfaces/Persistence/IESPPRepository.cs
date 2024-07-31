using EM.BusinessLogic.Awards;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPRepository
    {
        ESPPData GetEsppData(ESPPDataParameters parameters);
        List<ESPPPlan> GetEsppPlans(int companyId);
        List<ESPPOfferingPeriod> GetOfferingPeriods(int companyId);
        List<ESPPPurchasePeriod> GetPurchasePeriods(int companyId);
        string OfferingPeriodNotActivatedMessage(int companyId);
        string PlanTermContribUndefinedMessage(int companyId);
        ISaveResult SubmitExport(int connectorId, int companyId, int connectorFileId, int esppPlanId,
            int offeringPeriodId, int purchasePeriodId, int masterPurchaseId, string destinationCode, bool exportSentItems, bool isDelta, bool forceExport);
        List<EquityHolderESPPPurchase> GetEquityHolderEsppPurchases(int equityHolderId);

    }
}
