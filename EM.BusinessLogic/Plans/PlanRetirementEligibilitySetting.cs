
using EM.BusinessLogic.Plans.Enums;

namespace EM.BusinessLogic.Plans
{
    /// <summary>
    /// Business object for Plan retirement eligibility setting
    /// </summary>
    public class PlanRetirementEligibilitySetting
    {
        public long PlanId { get; set; }
        public TranchesProRate TranchesProRate { get; set; }
        public ProrationType? ProrationType { get; set; }
        public long? ConstantRatioOf { get; set; }
        public string NumeratorRounding { get; set; }
        public string NumeratorStartDate { get; set; }
        public string NumeratorStartDateType { get; set; }
        public string NumeratorEndDate { get; set; }
        public string DenominatorRounding { get; set; }
        public string DenominatorStartDate { get; set; }
        public string DenominatorStartDateType { get; set; }
        public string DenominatorEndDateType { get; set; }
        public string DenominatorEndDate { get; set; }
        public int? MonthsConstant { get; set; }
        public bool IncludeEndDateInProrationPeriod { get; set; }
    }
}
