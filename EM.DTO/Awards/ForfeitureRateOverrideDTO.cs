using System;

namespace EM.DTO.Awards
{
    public class ForfeitureRateOverrideDTO
    {
        public int Id { get; set; }
        public DateTime AsOfDate { get; set; }
        public string ExperienceGroup { get; set; }
        public int? VestingYears { get; set; }
        public decimal? StatisticalForfeiturePercentage { get; set; }
        public decimal? ForfeiturePercentage { get; set; }
        public bool? AllExperienceGroups { get; set; }
        public bool? AllVestingYears { get; set; }
        public DateTime? BeginDate { get; set; }
        public int? MetricNumber { get; set; }
        public DateTime? VestingDate { get; set; }
        public PerformanceCycleDTO PerformanceCycle { get; set; }
        public PerformanceMetricDTO PerformanceMetric { get; set; }
    }
}
