using EM.DTO.CapControls;
using System.Collections.Generic;

namespace EM.DTO.CapControls
{
    public class OutcomeScenarioReportResultDTO
    {
        public int CompanyId { get; set; }
        public int ScenarioId { get; set; }
        public OutcomeScenarioForReportsDTO Scenario;
        public List<AdjustmentDTO> PositiveAdjustments;
        public List<AdjustmentDTO> NegativeAdjustments;
        public decimal? TotalPositiveAdjuments;
        public decimal? TotalNegativeAdjuments;
        public Dictionary<string, decimal> DistributableEquityTable;
        //public Dictionary<string, decimal> ProjectedBalanceOfNonConvertibleDebtTable;
        public List<CarveOutAdjustmentDTO> CarveOutAdjustmentsToEVTable;
        public List<PreferredStockAnalysisDTO> PreferredStockAnalysisTable;
        public List<PreferredStockDecisionResultsDTO> PreferredStockDecisionResultsTable;
        public List<ProceedSecuritiesDTO> ProceedsFromOptions;
        public List<ProceedSecuritiesDTO> ProceedsFromWarrants;
        public List<ProceedSecuritiesDTO> ProceedsFromPreferredWarrants;
        public List<ProceedSARDTO> ProceedsFromSAR;
        public List<ProceedConvertibleDebtDTO> ProceedsFromDebt;
        public List<PrefStockDecisionResultsForLiquidationDTO> PSDForLiquidation;
        public List<TotalCommonAfterConversionDTO> CSATotalCommonAfterConversions;
        public List<CSATotalAmountAvailableToCommonDTO> CSATotalAmountAvailableToCommon;
        public decimal PricePerCommonShare;
        public bool IsAPFAppliedOnAnyExercise;
        public bool IsVestTriggerMultipleOnAnyExercise;

        public class CarveOutAdjustmentDTO
        {
            public string carveOutName { get; set; }
            public string carveOutDescription { get; set; }
            public decimal carveOutAmount { get; set; }
        }

        public class PreferredStockAnalysisDTO
        {
            public string SeriesDisplayName { get; set; }
            public decimal RedemptionDividend { get; set; }
            public decimal RedemptionBasePreference { get; set; }
            public decimal RedemptionTotal { get; set; }
            public decimal LpDividends { get; set; }
            public decimal LpBasePreference { get; set; }
            public decimal LpTotal { get; set; }
            public decimal CcpCommonProrata { get; set; }
            public decimal CcpDividends { get; set; }
            public decimal CcpBasePreference { get; set; }
            public decimal CcpTotal { get; set; }
            public decimal? CappedTotal { get; set; }
        }

        public class PreferredStockDecisionResultsDTO
        {
            public string SeriesName { get; set; }
            public string OptimalDecision { get; set; }
            public decimal CommonShares { get; set; }
            public decimal Outcome { get; set; }
        }

        public class PrefStockDecisionResultsForLiquidationDTO
        {
            public string SeriesName { get; set; }
            public string Seniority { get; set; }
            public string OptimalDecision { get; set; }
            public decimal TotalPrefDividends { get; set; }
            public decimal TotalPrefPreferences { get; set; }
            public decimal TotalPrefTotal { get; set; }
            public decimal AllocatedPrefDividends { get; set; }
            public decimal AllocatedPrefPreferences { get; set; }
            public decimal AllocatedPrefPaid { get; set; }

        }

        public class ProceedSecuritiesDTO
        {
            public string ProceedsName { get; set; }
            public decimal Exercisable { get; set; }
            public decimal ExerciseAmount { get; set; }
            public decimal Exercised { get; set; }
            public decimal ExerciseProceeds { get; set; }
            public string VestTriggerMultiple { get; set; }
        }

        public class ProceedSARDTO
        {
            public string ProceedsName { get; set; }
            public decimal RightsAvailable { get; set; }
            public decimal RightsExercised { get; set; }
            public decimal RightsAmount { get; set; } //TODO:  Check the column name
            public decimal PayoutsForStockRights { get; set; }
        }

        public class ProceedConvertibleDebtDTO
        {
            public string ProceedsName { get; set; }
            public decimal OutstandingConvDebt { get; set; }
            public decimal DebtAvailabletoConvert { get; set; }
            public decimal AsIfConverted { get; set; }
            public decimal SharesToConvert { get; set; }
            public decimal ConversionProceeds { get; set; }
            public decimal RemainingDebt { get; set; }
        }

        //Common Stock Analysis Section
        public class TotalCommonAfterConversionDTO
        {
            public string Description { get; set; }
            public decimal Shares { get; set; }
            public decimal Amount { get; set; }
        }

        public class CSATotalAmountAvailableToCommonDTO
        {
            public string Description { get; set; }
            public decimal Amount { get; set; }
        }
    }
}
