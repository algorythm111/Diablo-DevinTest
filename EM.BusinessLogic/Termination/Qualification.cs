using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Termination
{
    public class Qualification : BaseEntity
    {
        public string Expression { get; set; }

        public TerminationRuleAction Action { get; set; } = new TerminationRuleAction();

        public int SortOrder { get; set; }
    }
}
