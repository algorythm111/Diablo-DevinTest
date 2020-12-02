using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using System.Collections.Generic;
using EM.BusinessLogic.CapControls;
using System;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IAnalyticsRepository
    {
        #region OutcomeScenarios
        IList<OutcomeScenario> GetOutcomeScenarioList(int companyId);
        OutcomeScenario GetOutcomeScenario(decimal scenarioId, int companyId);
        ISaveResult CreateOutcomeScenario(OutcomeScenario scenario, int companyId, int userId);
        ISaveResult UpdateOutcomeScenario(decimal scenarioId, OutcomeScenario newScenario, int companyId, int userId);
        ISaveResult DeleteOutcomeScenarios(decimal[] scenarioIds, int companyId, int userId);
        OutcomeScenarioOptions GetOutcomeScenarioOptions(int companyId);
        #endregion

        #region Menegment Carve-Out
        ISaveResult CreateManagementCarveOut(ManagementCarveOut model, int companyId, int userId);
        ISaveResult UpdateManagementCarveOut(ManagementCarveOut model, decimal carveOutId, int companyId, int userId);
        ISaveResult DeleteManagementCarveOut(int managementCarveOutId, int companyId);
        ManagementCarveOut GetManagementCarveOut(int managementCarveOutId);
        List<ManagementCarveOut> GetManagementCarveOutList(int companyId);
        #endregion

        #region Carve-Out Allocation
        bool HasCarveOutManagement(int companyId);
        IList<CarveOutAllocation> GetCarveOutAllocationList(int companyId);
        CarveOutAllocation GetCarveOutAllocationById(decimal allocationId, int companyId);
        IList<ManagementCarveOut> GetCarveOutsForAllocationList(int companyId);
        ISaveResult CreateCarveOutAllocations(IList<CarveOutAllocation> allocations, int companyId, int userId);
        ISaveResult UpdateCarveOutAllocation(CarveOutAllocation allocation, int companyId, int userId);
        ValidationResult ValidateCarveOutAllocations(IList<CarveOutAllocation> allocations, int companyId);
        ISaveResult DeleteCarveOutAllocations(decimal[] ids, int companyId, int userId);
        #endregion

        #region Waterfall Analysis
        WaterfallAnalysisOptions GetWaterfallAnalysisOptions(int companyid);
        #endregion

        #region AnalyticsReport

        public PIUExitReport GetPIUExitReport(int companyId, DateTime exitDate, bool summary);

        #endregion
    }
}