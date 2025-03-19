using System;

namespace EM.DTO.Awards
{
    public class PerformanceMetricSegmentDTO
    {
        public int Id { get; set; }
        public int MetricNumber { get; set; }
        public string MetricName { get; set; }
        public decimal PercentOfCycleSegmentShares { get; set; }
        public decimal MinimumPerformanceFactor { get; set; }
        public decimal MaximumPerformanceFactor { get; set; }
        public decimal MetricTargetShares { get; set; }
        public decimal MetricManualCancelledShares { get; set; }
        public decimal MetricAdjustedTargetShares { get; set; }
        public decimal MetricCancelledShares { get; set; }
        public decimal MetricIncrementalShares { get; set; }
        public decimal DEUMetricTargetShares { get; set; }
        public decimal DEUMetricManualCancelledShares { get; set; }
        public decimal DEUMetricAdjustedTargetShares { get; set; }
        public decimal DEUMetricCancelledShares { get; set; }
        public decimal DEUMetricIncrementalShares { get; set; }
        public decimal ActualPerformanceFactor { get; set; }
        public decimal PerformanceScheduleId {  get; set; }
        public string PerformanceTreatmentType { get; set; } // enum
        public DateTime? ProcessedDate { get; set; }
        
    }
}
