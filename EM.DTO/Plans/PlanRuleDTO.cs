using EM.DTO.Companies;
using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.Plans
{
    public class PlanRuleDTO
    {
        public Guid RuleUId { get; set; }
        public int Priority { get; set; }
        public int StockOptionPlanId { get; set; }
        public CompanyRuleDTO CompanyRuleDTO { get; set; } = new CompanyRuleDTO();
    }
}
