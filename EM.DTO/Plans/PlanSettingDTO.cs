using System.Collections.Generic;

namespace EM.DTO.Plans
{
    public class PlanSettingDTO
    {
        public List<PlanRuleDTO> Rules { get; set; }
        public PlanRetirementEligibilitySettingDTO RetirementEligibilitySetting { get; set; }

        public PlanSettingDTO()
        {
            RetirementEligibilitySetting = new PlanRetirementEligibilitySettingDTO();
            Rules = new List<PlanRuleDTO>();
        }
    }
}
