namespace EM.BusinessLogic.Termination
{
    public class ProrationSettings
    {
        public long? TermRuleId { get; set; }
        public long? QualificationId { get; set; }

        public decimal? ConstantProrationOf { get; set; }

        public string VestingOnProratedShares { get; set; } // TODO convert to enum
        public int? TerminationDatePlusMonths { get; set; }
        public string TranchesToProrate { get; set; } // TODO convert to enum

        // TODO move the below properties to a separate class responsible for linear proration only.

        public bool IncludeEndDateInProrationPeriod { get; set; }
        public bool UsePerformancePeriodFlag { get; set; }
        public int? CreditForMonthOfServiceDay { get; set; }

        public string NumeratorStartDate { get; set; }       // TODO convert to enum
        public string NumeratorStartDateType { get; set; }   // TODO convert to enum
        public string NumeratorEndDateType { get; set; }     // TODO convert to enum
        public string NumeratorRounding { get; set; }        // TODO convert to enum
        public string DenominatorStartDate { get; set; }     // TODO remove, same as NumeratorStartDate
        public string DenominatorStartDateType { get; set; } // TODO remove, same as NumeratorStartDateType
        public string DenominatorEndDateType { get; set; }   // TODO convert to enum
        public string DenominatorEndDate { get; set; }       // TODO convert to enum
        public string DenominatorRounding { get; set; }      // TODO convert to enum

        public int? MonthsConstant { get; set; }
    }
}