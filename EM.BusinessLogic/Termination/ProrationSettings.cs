using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Termination.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Termination
{
    public class ProrationSettings : BaseEntity
    {
        public long? TermRuleId { get; set; }
        public long? QualificationId { get; set; }

        public string Ratio { get; set; }
        public decimal? ConstantProrationOf { get; set; }

        public bool IncludeEndDateInProrationPeriod { get; set; }
        public bool UsePerformancePeriodFlag { get; set; }
        public bool CreditForPartialMonths { get; set; }
        public int? CreditForMonthOfServiceDay { get; set; }
        public bool UseHistoricalPeriods { get; set; }
        public bool UseMinimumRequiredServicePeriod { get; set; }
        public int? MinimumRequiredServicePeriod { get; set; }
        public string MinimumRequiredServicePeriodType { get; set; }
        public string VestingOnProratedShares { get; set; }
        public int? TerminationDatePlusMonths { get; set; }
        public bool UseEstimatedPerformanceRule { get; set; }
        public string TranchesToProrate { get; set; }
        public string NumeratorStartDate { get; set; }
        public string NumeratorStartDateType { get; set; }
        public string NumeratorEndDateType { get; set; }
        public string NumeratorRounding { get; set; }
        public string DenominatorStartDate { get; set; }
        public string DenominatorStartDateType { get; set; }
        public string DenominatorEndDateType { get; set; }
        public string DenominatorEndDate { get; set; }
        public string DenominatorRounding { get; set; }

        public void Validate()
        {
            new ProrationSettingsValidator().ValidateAndThrow(this);
        }
    }
}