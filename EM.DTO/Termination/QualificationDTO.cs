using System.Collections.Generic;

namespace EM.DTO.Termination
{
    public class QualificationDTO
    {
        public TerminationRuleActionDTO Action { get; set; }

        public List<QualificationConditionDTO> Conditions { get; set; }

    }
}
