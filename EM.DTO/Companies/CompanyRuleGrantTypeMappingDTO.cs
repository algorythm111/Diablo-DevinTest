using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.Companies
{
    public class CompanyRuleGrantTypeMappingDTO
    {
        public int EMSAwardTypeID { get; set; }
        public string AwardTypeName { get; set; }
        public Guid RuleUID { get; set; }
    }
}
