using System;
using System.Collections.Generic;
using EM.BusinessLogic.CapControls.Common;
//TODO:  This class might not be used. Remove at end of cap controls project
namespace EM.BusinessLogic.CapControls
{
    public class OutcomeAnalysisReturn
    {
        public int ClientID { get; set; }
        public int ScenarioID { get; set; }
        public OutcomeScenarioForReports Scenario { get; set; }
        public decimal EnterpriseValue { get; set; } // enterprise value saved in the scenario
        //public decimal? OVEnterpriseValue { get; set; } -- TODO:  Do we need this?
        public DateTime CloseDate { get; set; }  // Date of projected close saved in the scenario (Will be ExitDate from EMS_outcome_Scenario table)

        public Dictionary<string, Outcome> Outcomes { get { return outcomes.SeriesChoiceList; } }
        //public Dictionary<decimal, Exercise> Exercises { get { return ExercisesObj.ExerciseList; } }
        //public Dictionary<decimal, Exercise> ExercisesOptions { get { return ExercisesObj.OptionAggListWorking; } }
        //public Dictionary<decimal, Exercise> ExercisesWarrants { get { return ExercisesObj.WarrantAggListWorking; } }
        //public Dictionary<decimal, Exercise> ExercisesSARS { get { return ExercisesObj.SARSAggListWorking; } }
        //public Dictionary<decimal, Exercise> ExercisesDebt { get { return ExercisesObj.DebtAggListWorking; } }
        public List<Adjustment> Adjustments { get { return adjustments.AdjustmentList; } }
        private decimal TotalDebtAdjust;
        public int TotalPositiveAdj { get { return adjustments.TotalPositive; } }
        public int TotalNegativeAdj { get { return adjustments.TotalNegative; } }
        public decimal TAEV { get { return adjustments.TotalAdjustedEnterpriseValue; } }
        public decimal DistE { get; }
        public decimal DistERaw { get; }
        public decimal DistD { get; }
        private Outcomes outcomes;
        public Outcomes OutcomesObj { get { return outcomes; } }
        private Adjustments adjustments;
        public Adjustments AdjustmentsObj { get { return adjustments; } }
        //private Exercises exercises;
        //public Exercises ExercisesObj { get; { return exercises; } }
        public decimal PricePerCommonShare { get; set; }
        public decimal TotalCommonAfterConversions { get; set; }
        private decimal totalAvailableToCommon;
        public decimal CommonShares { get; set; }
        public decimal RestrictedCommon { get; set; }
        public decimal TotalPreferredConvertedToCommon { get; set; }
        public bool Liquidation { get; set; }
        public string ScenarioName { get; set; }
        public bool forEV { get; set; }
        public bool LiquidationCommon { get; set; }
        public Dictionary<int, decimal> GrpTotal { get; set; }
        public Dictionary<int, decimal> GrpPayout { get; set; }
        public Dictionary<int, Guid> SeriesGuids = new Dictionary<int, Guid>();
        //public AllClientData ClientData { get; set; }
    }
}
