using System;

namespace EM.BusinessLogic.Awards.Overrides
{
    public class ServicePeriodOverride : BaseOverride
    {
        public int Id { get; set; }
        public DateTime? ServicePeriodBeginDate { get; set; }
        public DateTime ServicePeriodEndDate { get; set; }
        public short? MetricNumber { get; set; }
        public DateTime? VestingDate { get; set; }
        public bool RecognizeUnamortizedExpenseStraightline { get; set; }
        public PerformanceCycle PerformanceCycle { get; set; }
        public PerformanceMetric PerformanceMetric { get; set; }
    }
}
