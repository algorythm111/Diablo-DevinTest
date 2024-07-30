using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.Awards
{
    public class GrantRetirementEligibilityRecalRuleMappingDTO
    {
        public long RuleUId { get; set; }
        public string RuleName { get; set; }
        public DateTime ReCalculatedDate { get; set; }
    }
}
