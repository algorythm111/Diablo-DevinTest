using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IAnalyticsRepository
    {
        IEnumerable<OutcomeScenario> GetOutcomeScenarioList(int companyId);
        OutcomeScenario GetOutcomeScenario(decimal scenarioId, int companyId);
        ISaveResult CreateOutcomeScenario(OutcomeScenario scenario, int companyId, int userId);
        ISaveResult UpdateOutcomeScenario(decimal scenarioId, OutcomeScenario newScenario, int companyId, int userId);
        ISaveResult DeleteOutcomeScenarios(decimal[] scenarioIds, int companyId);

        ISaveResult DeleteManagementCarveOut(int managementCarveOutId, int companyId);
        ManagementCarveOutSecurity GetManagementCarveOut(int managementCarveOutId);
        List<ManagementCarveOut> GetManagementCarveOutList(int companyId);
        bool HasCarveOut(int companyId, int userId);
    }
}