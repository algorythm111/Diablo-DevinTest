using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.Interfaces;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards
{
    public class PerformanceCycleSegment : BaseEntity
    {
        public int CycleNumber { get; set; }
        public DateTime CycleBeginDate { get; set; }
        public DateTime CycleEndDate { get; set; }
        public DateTime? VestDate { get; set; }
        public TimeSpan CycleLength => CycleEndDate.Subtract(CycleBeginDate);
        public double PercentSharesGranted { get; set; }
        public decimal CycleTargetShares { get; set; }
        public decimal ManualCancelledShares { get; set; }
        public decimal AdjustedTargetShares { get; set; }
        public decimal CycleSharesCancelled { get; set; }
        public decimal CycleIncrementalShares { get; set; }
        public decimal BankedSharesForCycle { get; set; }
        public decimal DEUCycleTargetShares { get; set; }
        public decimal DEUManualCancelledShares { get; set; }
        public decimal DEUAdjustedTargetShares { get; set; }
        public decimal DEUCycleSharesCancelled { get; set; }
        public decimal DEUCycleIncrementalShares { get; set; }
        public decimal? PostPerfDEUCycleTargetShares { get; set; }
        public decimal? PostPerfDEUCycleSharesCancelled { get; set; }
        public decimal? PostPerfDEUCycleIncrementalShares { get; set; }
        public decimal? PostPerfDEUBankedSharesForCycle { get; set; }
        public decimal? PostPerfDEUAdjustedTargetShares { get; set; }
        public decimal DEUBankedSharesForCycle { get; set; }
        public decimal PerformanceScheduleId { get; set; }
        public string Unit { get; set; }
        public decimal Time { get; set; }
        public DateTime? AccountingEffectiveDate { get; set; }
        public List<PerformanceMetricSegment> PerformanceMetricSegments { get; set; }

        public PerformanceCycleSegment()
        {
            PerformanceMetricSegments = new List<PerformanceMetricSegment>();
        }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new PerformanceCycleSegmentValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
