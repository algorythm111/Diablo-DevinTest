using EM.BusinessLogic.Plans.Enums;

namespace EM.BusinessLogic.Plans
{
    public class RoundingRuleDefinition
    {
        public RoundingPurposeCodes RoundingPurposeCode { get; set; }
        public decimal StockOptionPlanId { get; set; }
        public string RoundingPurpose { get; set; }
        public RoundingRule RoundingRule { get; set; }
        public RoundingCategory RoundingCategory { get; set; }
        public RoundingResidualTreatment RoundingResidualTreatment { get; set; }
    }
}
