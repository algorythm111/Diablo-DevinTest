using System.Collections.Generic;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Termination
{
    public class Qualification : BaseEntity
    {
        public TerminationRuleAction Action { get; set; } = new TerminationRuleAction();

        public List<QualificationCondition> Conditions { get; set; } = new List<QualificationCondition>();
    }
}
