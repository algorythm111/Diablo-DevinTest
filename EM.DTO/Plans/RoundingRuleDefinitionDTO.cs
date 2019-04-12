namespace EM.DTO.Plans
{
    public class RoundingRuleDefinitionDTO
    {
        public string RoundingPurpose { get; set; }
        public string RoundingRule { get; set; } // enum
        public string RoundingCategory { get; set; } // enum
        public string RoundingResidualTreatment { get; set; } // enum

        public string DisplayName
        {
            get
            {
                if (RoundingCategory == "Share Calculation")
                {
                    return RoundingRule;
                }
                string returnVal = "Round " + RoundingRule + " and " + RoundingResidualTreatment;
                return returnVal;
            }
        }
    }
}
