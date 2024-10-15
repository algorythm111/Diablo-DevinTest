using System;
using EM.BusinessLogic.Interfaces;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Accounting.ValuationAssumptions
{
    public class ExpectedLifeVestingSchedule: BaseEntity
    {
        public decimal VestingYears { get; set; }
        public decimal ExpectedLife { get; set; }
        public DateTime AsOfDate { get; set; }

        [Trace]
        public ValidationResult Validate()
        {
            throw new NotImplementedException();
        }
    }
}
