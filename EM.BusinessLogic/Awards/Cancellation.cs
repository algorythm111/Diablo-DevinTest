using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Awards
{
    public class Cancellation
    {
        public DateTime VestingAsOfdate { get; set; }
        public DateTime CancellationDate { get; set; }
        public DateTime EffectiveDate { get; set; }
        public List<CancellationSegment> VestingSegments { get; set; }

        public List<DeuCancellation> DeuCancellations { get; set; }

        public decimal TotalUnitsAlreadyCancelled => VestingSegments.Sum(a => a.CancelledShares);
        public decimal TotalDeusAlreadyCancelled => DeuCancellations.Sum(a => a.TotalDeusAlreadyCancelled);
        public decimal TotalUnitsCancelled => VestingSegments.Sum(a => a.CancelShares);
        public decimal TotalDeusCancelled => DeuCancellations.Sum(a => a.TotalDeusCancelled);

        public decimal TotalSharesIssued => VestingSegments.Sum(a => a.Shares);

        public bool IsValid { get; set; }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new CancellationValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        public Cancellation()
        {
            VestingSegments = new List<CancellationSegment>();
            DeuCancellations = new List<DeuCancellation>();
        }
    }
}