using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards
{
    public class VestingScheduleSegment
    {
        public int SegmentNumber { get; set; }
        public decimal Shares { get; set; }
        public DateTime VestDate { get; set; }
        public VestFrequency VestFrequency { get; set; }
        public DateTime? DatePerformanceFactorApplied { get; set; }
        public bool Processed { get; set; }
        public decimal? IncrementalShares { get; set; }
        public decimal? CancelledShares { get; set; }
        public decimal? RetirementEligibleShares { get; set; }

        public decimal ApplicableShares
            => Shares + IncrementalShares.GetValueOrDefault() - CancelledShares.GetValueOrDefault();

        public bool IsValid { get; set; }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new VestingSegmentValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
