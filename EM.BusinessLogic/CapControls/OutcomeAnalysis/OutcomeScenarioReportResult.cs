using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.CapTableAnalyticsCalc;
using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.Enum;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.CapControls.OutcomeAnalysis
{
    public class OutcomeScenarioReportResult
    {
        private CapTableAnalyticsCalcEngine calcEngine;
        //public CapTableAnalyticsCalcEngine calcEngine;
        public int CompanyId { get; set; }
        public int ScenarioId { get; set; }
        //public Analytics.OutcomeScenario Scenario => calcEngine?.Scenario;
        //public IEnumerable<ScenarioAdjustment> PositiveScenarioAdjustmentList => Scenario?.ScenarioAdjustmentList.Where(x => x.AdjustmentAmount > 0);
        //public IEnumerable<ScenarioAdjustment> NegativeScenarioAdjustmentList => Scenario?.ScenarioAdjustmentList.Where(x => x.AdjustmentAmount < 0);
        //public decimal? TotalPositiveAdjuments => PositiveScenarioAdjustmentList?.Sum(x => x.AdjustmentAmount); // TODO:  Check with Dima if this is needed or  if it will be calculated in the UI
        //public decimal? TotalNegativeAdjuments => NegativeScenarioAdjustmentList?.Sum(x => x.AdjustmentAmount);// TODO:  Check with Dima if this is needed or  if it will be calculated in the UI

        public OutcomeScenarioReportResult(int companyId, int scenarioId)
        {
            CompanyId = companyId;
            ScenarioId = scenarioId;
            calcEngine = new CapTableAnalyticsCalcEngine(companyId, scenarioId);
            calcEngine.RunCalc(ScenarioId);
        }

        //Debt
        public Dictionary<string, decimal> ProjectedBalanceOfNonConvertibleDebt 
        { 
            get 
            {
                Dictionary<string, decimal> projectedBalOfNonConvDebt = new Dictionary<string, decimal>();
                if (calcEngine.AdjustmentsObj.TotalNonConDebtBySeries > 0)
                {
                    foreach(KeyValuePair<int, DebtDetail> nonConDebt in calcEngine.AdjustmentsObj.DebtAggBySeries)
                    {
                        DebtDetail item = nonConDebt.Value;
                        if(item.SecIssueType != SecurityIssueTypes.ConDebt)
                        {
                            projectedBalOfNonConvDebt.Add(item.DebtDesc, item.OustandingDebtValue);
                        }
                    }
                    //TODO:  If needed  Total can be added as part of this attribute.
                }
                return projectedBalOfNonConvDebt;
            } 
        }

    }
}
