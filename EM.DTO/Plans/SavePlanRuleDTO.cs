using System.Collections.Generic;

namespace EM.DTO.Plans
{
    public class SavePlanRuleDTO
    {
        public List<PlanRuleDTO> NewRules { get; set; }
        public List<PlanRuleDTO> UpdatedRules { get; set; }
        public List<PlanRuleDTO> RemovedRules { get; set; }
        public bool IsToRecalculate { get; set; }
        public int StockOptionPlanId { get; set; }

    }
}
