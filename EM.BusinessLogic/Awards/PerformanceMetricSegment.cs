using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Interfaces;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards
{
    public class PerformanceMetricSegment : BaseEntity
    {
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
        public decimal? PostPerfDEUMetricTargetShares { get; set; }
        public decimal? PostPerfDEUMetricAdjustedTargetShares { get; set; }
        public decimal? PostPerfDEUMetricSharesCancelled { get; set; }
        public decimal? PostPerfDEUMetricIncrementalShares { get; set; }
        public decimal? PerformanceScheduleId { get; set; }
        public PerformanceTreatmentType PerformanceTreatmentType { get; set; }
        public DateTime? ProcessedDate { get; set; }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new PerformanceMetricSegmentValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
