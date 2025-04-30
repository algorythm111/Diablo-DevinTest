using System.Collections.Generic;
using EM.DTO.Lookup;

namespace EM.DTO.Termination
{
    public class TerminationRuleDTO
    {
        public long Id { get; set; }

        public List<string> AwardTypes { get; set; }

        public List<LookupValueDTO> Plans { get; set; }

        public LookupValueDTO TerminationReason { get; set; }

        public TerminationRuleActionDTO Action { get; set; }

        public List<QualificationDTO> Qualifications { get; set; }

        public ProrationSettingsDTO ProrationSettings { get; set; }

        public int? GracePeriod { get; set; }

        public string GracePeriodUnit { get; set; }
    }
}
