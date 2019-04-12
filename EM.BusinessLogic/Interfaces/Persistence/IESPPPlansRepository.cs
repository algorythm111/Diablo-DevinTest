using EM.BusinessLogic.ESPP;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;


namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPPlansRepository
    {
        List<ESPPPlan> GetEsppPlans(int companyId);
        List<ESPPPlan> GetEsppPlansbySecurity(int companyId,int securityId);
        List<ESPPPlanShallow> GetEsppPlansByEquityHolderCode(int companyId, string equityHolderCode);
        List<ESPPPlan> GetEsppPlansByEquityHolderId(int companyId, int equityHolderId);
        List<ESPPPlanShallow> GetEsppPlansByEquityHolderIdShallow(int companyId, int equityHolderId);
        List<ESPPPlanFMVDefinition> GetEsppPlansFmvDefiniton(int planId);
        List<ESPPPlanReserve> GetEsppPlanReserves(int planId);
        ESPPPlan GetEsppPlan(int planId);
        ISaveResult SaveEsppPlan(int userId, ESPPPlan plan);
        ISaveResult DeleteEsppPlan( int esppPlanId);
    }
}
