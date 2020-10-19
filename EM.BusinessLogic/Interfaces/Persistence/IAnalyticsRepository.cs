using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IAnalyticsRepository
    {
        IList<OutcomeScenario> GetOutcomeScenarioList(int companyId);
        OutcomeScenario GetOutcomeScenario(decimal scenarioId, int companyId);
        ISaveResult CreateOutcomeScenario(OutcomeScenario scenario, int companyId, int userId);
        ISaveResult UpdateOutcomeScenario(decimal scenarioId, OutcomeScenario newScenario, int companyId, int userId);
        ISaveResult DeleteOutcomeScenarios(decimal[] scenarioIds, int companyId);

        ISaveResult CreateManagementCarveOut(ManagementCarveOut model, int companyId, int userId);
        ISaveResult DeleteManagementCarveOut(int managementCarveOutId, int companyId);
        ManagementCarveOut GetManagementCarveOut(int managementCarveOutId);
        List<ManagementCarveOut> GetManagementCarveOutList(int companyId);
        
        bool HasCarveOutManagement(int companyId, int userId);
        IList<CarveOutAllocation> GetCarveOutAllocationList(int companyId, int userId);
    }
}