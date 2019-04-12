using EM.BusinessLogic.Plans.Enums;

namespace EM.BusinessLogic.Plans
{
    public class RoundingRuleDefinition
    {
        public string RoundingPurpose { get; set; }
        public RoundingRule RoundingRule { get; set; }
        public RoundingCategory RoundingCategory { get; set; }
        public RoundingResidualTreatment RoundingResidualTreatment { get; set; }
    }
}
