namespace EM.DTO.Termination
{
    public class ProrationSettingsDTO
    {
        public string Ratio => ConstantProrationOf.HasValue ? "Constant" : "Linear";
        public decimal? ConstantProrationOf { get; set; }
        public bool IncludeEndDateInProrationPeriod { get; set; }
        public string VestingOnProratedShares { get; set; }
        public bool TerminationDatePlusMonthsFlag => TerminationDatePlusMonths.HasValue;
        public int? TerminationDatePlusMonths { get; set; }
        public string TranchesToProrate { get; set; }
        public string RoundingRule { get; set; }
        public int RoundingBase { get; set; }
        public bool CreditForPartialMonths => CreditForMonthOfServiceDay.HasValue;
        public int? CreditForMonthOfServiceDay { get; set; }
        public int? MonthsConstant { get; set; }
        public bool UsePerformancePeriodFlag { get; set; }

        public ProrationNumeratorDTO Numerator { get; set; } = new ProrationNumeratorDTO();
        public ProrationDenominatorDTO Denominator { get; set; } = new ProrationDenominatorDTO();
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