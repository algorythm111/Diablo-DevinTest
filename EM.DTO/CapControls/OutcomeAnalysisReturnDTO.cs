    using System;
using System.Collections.Generic;

namespace EM.DTO.CapControls
{
    //TODO:  This class is not needed.  Check after testing and remove.
    class OutcomeAnalysisReturnDTO
    {
        public class WICalc
        {
            public int ClientID { get; set; }
            public int ScenarioID { get; set; }
            public OutcomeScenarioForReportsDTO Scenario { get; set; }
            public decimal EnterpriseValue { get; set; }
            public decimal? OVEnterpriseValue { get; set; }
            public DateTime CloseDate { get; set; }

            public Dictionary<string, OutcomeDTO> Outcomes { get { return outcomes.SeriesChoiceList; } }
            public Dictionary<decimal, ExerciseDTO> Exercises { get { return ExercisesObj.ExerciseList; } }
            public Dictionary<decimal, ExerciseDTO> ExercisesOptions { get { return ExercisesObj.OptionAggListWorking; } }
            public Dictionary<decimal, ExerciseDTO> ExercisesWarrants { get { return ExercisesObj.WarrantAggListWorking; } }
            public Dictionary<decimal, ExerciseDTO> ExercisesSARS { get { return ExercisesObj.SARSAggListWorking; } }
            public Dictionary<decimal, ExerciseDTO> ExercisesDebt { get { return ExercisesObj.DebtAggListWorking; } }
            public List<AdjustmentDTO> Adjustments { get { return adjustments.AdjustmentList; } }
            private decimal TotalDebtAdjust;
            public int TotalPositiveAdj { get { return adjustments.TotalPositive; } }
            public int TotalNegativeAdj { get { return adjustments.TotalNegative; } }
            public decimal TAEV { get { return adjustments.TotalAdjustedEnterpriseValue; } }
            public decimal DistE { get; }
            public decimal DistERaw { get; }
            public decimal DistD { get; }
            private OutcomesDTO outcomes;
            public OutcomesDTO OutcomesObj { get { return outcomes; } }
            private AdjustmentsDTO adjustments;
            public AdjustmentsDTO AdjustmentsObj { get { return adjustments; } }
            public ExercisesDTO ExercisesObj { get; set; }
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
}
