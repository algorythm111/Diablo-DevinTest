using System;

namespace EM.BusinessLogic.Awards.Overrides
{
    public class AwardFairValueOverride : BaseOverride
    {
        public int Id { get; set; }
        public decimal? FairMarketValue { get; set; }
        public decimal? FairValue { get; set; }
        public decimal? PurchasePrice { get; set; }
        public DateTime? TrancheDate { get; set; }
        public string AccountingStandard { get; set; }
        public decimal? Metric { get; set; }
        public PerformanceCycle PerformanceCycle { get; set; }
        public PerformanceMetric PerformanceMetric { get; set; }
    }
}
