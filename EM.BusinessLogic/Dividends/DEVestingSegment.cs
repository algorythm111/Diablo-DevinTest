using System;
using EM.BusinessLogic.Dividends.Validations;
using EM.BusinessLogic.Interfaces;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Dividends
{
    public class DEVestingSegment : BaseEntity
    {
        public decimal Seg { get; set; }
        public decimal Shares { get; set; }
        public decimal CashDeu { get; set; }
        public decimal CashDeuInterest { get; set; }
        public string Frequency { get; set; }
        public DateTime VestDate { get; set; }
        public decimal SharesFixed { get; set; }
        public bool IsShareEditable { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal IncrementalCash { get; set; }
        public decimal CancelledCash { get; set; }

        public bool IsValid { get; set; }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new DEVestingSegmentValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
