using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Termination.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Termination
{
    public class ProrationSettings : BaseEntity
    {
        public string Ratio { get; set; }
        public decimal? ConstantProrationOf { get; set; }
        public bool IncludeEndDateInProrationPeriod { get; set; }
        public int? MinimumRequiredServicePeriod { get; set; }
        public string MinimumRequiredServicePeriodType { get; set; }
        public string VestingOnProratedShares { get; set; }
        public int? TerminationDatePlusMonths { get; set; }
        public bool UseEstimatedPerformanceRule { get; set; }
        public string TranchesToProrate { get; set; }
        public bool CreditForPartialMonths { get; set; }
        public int? CreditForMonthOfServiceDay { get; set; }
        public bool UseHistoricalPeriods { get; set; }

        public ProrationNumerator Numerator { get; set; } = new ProrationNumerator();
        public ProrationDenominator Denominator { get; set; } = new ProrationDenominator();

        public void Validate()
        {
            new ProrationSettingsValidator().ValidateAndThrow(this);
        }
    }

    public class ProrationNumerator
    {
        public string StartDate { get; set; }
        public string StartDateType { get; set; }
        public string EndDateType { get; set; }
        public string Rounding { get; set; }
    }

    public class ProrationDenominator : ProrationNumerator
    {
        public string EndDate { get; set; }
    }
}