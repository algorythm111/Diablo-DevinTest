using System.Collections.Generic;
using EM.DTO.Lookup;

namespace EM.DTO.Termination
{
    public class ProrationSettingsDTO
    {
        public long Id { get; set; }
        public long? TermRuleId { get; set; }
        public long? QualificationId { get; set; }
        public string Ratio { get; set; }
        public decimal? ConstantProrationOf { get; set; }
        public bool IncludeEndDateInProrationPeriod { get; set; }
        public bool UseMinimumRequiredServicePeriod { get; set; }
        public int? MinimumRequiredServicePeriod { get; set; }
        public string MinimumRequiredServicePeriodType { get; set; }
        public string VestingOnProratedShares { get; set; }
        public int? TerminationDatePlusMonths { get; set; }
        public bool UseEstimatedPerformanceRule { get; set; }
        public string TranchesToProrate { get; set; }
        public bool CreditForPartialMonths { get; set; }
        public int? CreditForMonthOfServiceDay { get; set; }
        public bool UseHistoricalPeriods { get; set; }
        public int? MonthsConstant { get; set; }
        public bool UsePerformancePeriodFlag { get; set; }

        public ProrationNumeratorDTO Numerator { get; set; }
        public ProrationDenominatorDTO Denominator { get; set; }
    }

    public class ProrationNumeratorDTO
    {
        public string StartDate { get; set; }
        public string StartDateType { get; set; }
        public string EndDateType { get; set; }
        public string Rounding { get; set; }
    }

    public class ProrationDenominatorDTO : ProrationNumeratorDTO
    {
        public string EndDate { get; set; }
    }
}