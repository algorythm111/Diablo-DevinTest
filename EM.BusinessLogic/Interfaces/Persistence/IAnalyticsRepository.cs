using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IAnalyticsRepository
    {
        IList<OutcomeScenario> GetOutcomeScenarioList(int companyId);
        OutcomeScenario GetOutcomeScenario(decimal scenarioId, int companyId);
        ISaveResult CreateOutcomeScenario(OutcomeScenario scenario, int companyId, int userId);
        ISaveResult UpdateOutcomeScenario(decimal scenarioId, OutcomeScenario newScenario, int companyId, int userId);
        ISaveResult DeleteOutcomeScenarios(decimal[] scenarioIds, int companyId, int userId);
        OutcomeScenarioOptions GetOutcomeScenarioOptions(int companyId);

        ISaveResult CreateManagementCarveOut(ManagementCarveOut model, int companyId, int userId);
        ISaveResult DeleteManagementCarveOut(int managementCarveOutId, int companyId);
        ManagementCarveOut GetManagementCarveOut(int managementCarveOutId);
        List<ManagementCarveOut> GetManagementCarveOutList(int companyId);
        
        bool HasCarveOutManagement(int companyId);
        IList<CarveOutAllocation> GetCarveOutAllocationList(int companyId);
        CarveOutAllocation GetCarveOutAllocationById(decimal allocationId, int companyId);
        IList<ManagementCarveOut> GetCarveOutsForAllocationList(int companyId);
        ISaveResult CreateCarveOutAllocations(IList<CarveOutAllocation> allocations, int companyId, int userId);
        ISaveResult UpdateCarveOutAllocation(CarveOutAllocation allocation, int companyId, int userId);
        ValidationResult ValidateCarveOutAllocations(IList<CarveOutAllocation> allocations, int companyId);
        ISaveResult DeleteCarveOutAllocations(decimal[] ids, int companyId, int userId);

        WaterfallAnalysisOptions GetWaterfallAnalysisOptions(int companyid);
    }
}