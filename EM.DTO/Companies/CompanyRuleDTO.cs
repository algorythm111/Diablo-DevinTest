using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Text;

namespace EM.DTO.Companies
{
    public class CompanyRuleDTO
    {
        public Guid RuleUID { get; set; }
        public int CompanyId { get; set; }
        public string RuleId { get; set; }
        public string AgeRangeFrom { get; set; }
        public string AgeRangeTo { get; set; }
        public string YearsOfServiceFrom { get; set; }
        public string YearsOfServiceTo { get;set; }
        public string GrantHoldingPeriodFrom { get; set; }
        public string GrantHoldingPeriodTo { get; set; }
        public bool ApplyToFRRE {  get; set; }
        public bool ApplyToTaxFicaRE { get; set; }
        public List<CompanyRuleGrantTypeMappingDTO> CompanyRuleGrantTypeMappings { get; set; }

    }
}

