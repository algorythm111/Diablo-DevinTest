
namespace EM.DTO.Plans
{
    /// <summary>
    /// DTO for Plan retirement eligibility setting
    /// </summary>
    public class PlanRetirementEligibilitySettingDTO
    {
        public long PlanId { get; set; }
        public string TranchesProRate { get; set; }
        public string TranchesProRateType { get; set; }
        public string ProrationType { get; set; }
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
