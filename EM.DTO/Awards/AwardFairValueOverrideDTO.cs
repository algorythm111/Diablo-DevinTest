using System;

namespace EM.DTO.Awards
{
    public class AwardFairValueOverrideDTO
    {
        public int Id { get; set; }
        public DateTime? AsOfDate { get; set; }
        public decimal? FairMarketValue { get; set; }
        public decimal? FairValue { get; set; }
        public decimal? PurchasePrice { get; set; }
        public DateTime? TrancheDate { get; set; }
        public string AccountingStandard { get; set; }
        public decimal? Metric { get; set; }
        public PerformanceCycleDTO PerformanceCycle { get; set; }
        public PerformanceMetricDTO PerformanceMetric { get; set; }
    }
}
