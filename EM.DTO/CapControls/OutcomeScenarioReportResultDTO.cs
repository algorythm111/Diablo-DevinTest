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
        public Dictionary<string, decimal> ProjectedBalanceOfNonConvertibleDebtTable;
        public List<CarveOutAdjustmentDTO> CarveOutAdjustmentsToEVTable;
        public List<PreferredStockAnalysisDTO> PreferredStockAnalysisTable;
        public List<PreferredStockDecisionResultsDTO> PreferredStockDecisionResultsTable;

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
        }

        public class PreferredStockDecisionResultsDTO
        {
            public string SeriesName { get; set; }
            public string OptimalDecision { get; set; }
            public decimal CommonShares { get; set; }
            public decimal Outcome { get; set; }
        }
    }
}
