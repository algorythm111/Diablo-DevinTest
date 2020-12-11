using System;

namespace EM.BusinessLogic.CapControls.WaterfallAnalysis
{
    public class WaterfallAnalysis
    {
        public string SeriesInvestor { get; set; }
        public string CalcDecision { get; set; }
        public decimal EnterpriseValue { get; set; }
        public decimal Payout { get; set; }
        public decimal PricePerShare { get; set; }
        public decimal WarrantsExercisable { get; set; }
        public decimal WarrantsExercised { get; set; }
        public string ConvertsInto { get; set; }
        public string OptimalDecision { get; set; }
        public decimal TotalExercisable { get; set; }
        public decimal TotalExercised { get; set; }
        public string Convertibility { get; set; }
        public decimal RightsExercisable { get; set; }
        public decimal RightsExercised { get; set; }

    }
}
