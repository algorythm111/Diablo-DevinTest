using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Plans.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Plans
{
    public class ReserveSharesParameter : BaseEntity
    {
        public AwardType AwardType { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal ReserveFactor { get; set; }
        public RoundingRule RoundingRule { get; set; }
        public bool ApplyMaximumPerformanceFactor { get; set; }
        public bool ReturnPerformanceCancellations { get; set; }
        public bool DoNotDrawSharesFromReservePool { get; set; }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new ReserveSharesParameterValidator();
            return validator.Validate(this);
        }
    }
}
