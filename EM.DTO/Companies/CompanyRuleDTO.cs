using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace EM.DTO.Companies
{
    public class CompanyRuleDTO
    {
        public Guid RuleUID { get; set; }
        public int CompanyId { get; set; }
        public string RuleId { get; set; }
        public string AgeRangeType { get; set; }
        public int? AgeRangeFrom { get; set; }
        public int? AgeRangeTo { get; set; }
        public string YearsOfServiceType { get; set; }
        public int? YearsOfServiceFrom { get; set; }
        public int? YearsOfServiceTo { get; set; }
        public string GrantHoldingPeriodType { get; set; } 
        public int? GrantHoldingPeriodFrom { get; set; }
        public int? GrantHoldingPeriodTo { get; set; }
        public string GrantDateSelectionType { get; set; }
        public DateTime? GrantDate { get; set; }
        public bool ApplyToFRRE {  get; set; }
        public bool ApplyToTaxationRE { get; set; }
        public List<CompanyRuleGrantTypeMappingDTO> CompanyRuleGrantTypeMappings { get; set; }
        public List<ParticipantAttributeDTO> ParticipantAttributes { get; set; }
        public int? AgeRangeDerivation { get; set; }
        public string AgeRangeTypeDerivation { get; set; }
        public int? YearsOfServiceDerivation { get; set; }
        public string YearsOfServiceTypeDerivation { get; set; }
        public int? GrantHoldingPeriodDerivation { get; set; }
        public string GrantHoldingPeriodTypeDerivation { get; set; }
        public List<ParticipantAttributeDTO> participantAttribute { get; set; }

    }

    public class ParticipantAttributeDTO
    {
        public string category { get; set; }
        public List<string> values { get; set; }
    }
}

