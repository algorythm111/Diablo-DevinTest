using System;

namespace EM.DTO.Awards
{
    public class ServicePeriodOverrideDTO
    {
        public int Id { get; set; }
        public DateTime AsOfDate { get; set; }
        public DateTime? ServicePeriodBeginDate { get; set; }
        public DateTime ServicePeriodEndDate { get; set; }
        public int? MetricNumber { get; set; }
        public DateTime VestingDate { get; set; }
        public bool RecognizeUnamortizedExpenseStraightline { get; set; }
    }
}
