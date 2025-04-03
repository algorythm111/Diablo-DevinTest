
using System;

namespace EM.BusinessLogic.Awards.Overrides
{
    public class ForfeitureRateOverride : BaseOverride
    {
        public int Id { get; set; }
        public string ExperienceGroup { get; set; }
        public int? VestingYears { get; set; }
        public decimal? StatisticalForfeiturePercentage { get; set; }
        public decimal? ForfeiturePercentage { get; set; }
        public bool? AllExperienceGroups { get; set; }
        public bool? AllVestingYears { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? VestingDate { get; set; }
        public int? MetricNumber { get; set; }
        public PerformanceCycle PerformanceCycle { get; set; }
        public PerformanceMetric PerformanceMetric { get; set; }
    }
}
