using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;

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
        public decimal CycleSharesCancelled { get; set; }
        public decimal CycleIncrementalShares { get; set; }
        public decimal BankedSharesForCycle { get; set; }
        public decimal DEUCycleTargetShares { get; set; }
        public decimal DEUCycleSharesCancelled { get; set; }
        public decimal DEUCycleIncrementalShares { get; set; }
        public decimal DEUBankedSharesForCycle { get; set; }
        public string Unit { get; set; }
        public int Time { get; set; }
        public DateTime? DatePerformanceFactorApplied { get; set; }
        public List<PerformanceMetricSegment> PerformanceMetricSegments { get; set; }

        public PerformanceCycleSegment()
        {
            PerformanceMetricSegments = new List<PerformanceMetricSegment>();
        }

        public ValidationResult Validate()
        {
            var validator = new PerformanceCycleSegmentValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
