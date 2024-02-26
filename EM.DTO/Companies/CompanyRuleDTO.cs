using System;
using System.Collections.Generic;

namespace EM.DTO.Companies
{
    public class CompanyRuleDTO
    {
        public Guid RuleUID { get; set; }
        public int CompanyId { get; set; }
        public string RuleId { get; set; }
        public string AgeRangeType { get; set; }
        public int AgeRangeFrom { get; set; }
        public int AgeRangeTo { get; set; }
        public string YearsOfServiceType { get; set; }
        public int YearsOfServiceFrom { get; set; }
        public int YearsOfServiceTo { get; set; }
        public string GrantHoldingPeriodType { get; set; } 
        public int GrantHoldingPeriodFrom { get; set; }
        public int GrantHoldingPeriodTo { get; set; }
        public bool ApplyToFRRE {  get; set; }
        public bool ApplyToTaxFicaRE { get; set; }
        public List<CompanyRuleGrantTypeMappingDTO> CompanyRuleGrantTypeMappings { get; set; }

    }
}

