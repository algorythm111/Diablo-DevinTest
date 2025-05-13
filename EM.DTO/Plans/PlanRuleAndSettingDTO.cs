using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.Plans
{
    public class PlanRuleAndSettingDTO
    {
        public List<PlanRuleDTO> NewRules { get; set; }
        public List<PlanRuleDTO> UpdatedRules { get; set; }
        public List<PlanRuleDTO> RemovedRules { get; set; }
        public bool IsToRecalculate { get; set; }
        public int StockOptionPlanId { get; set; }
        public PlanRetirementEligibilitySettingDTO PlanRetirementEligibilitySettingDTO { get; set; }

    }
}
