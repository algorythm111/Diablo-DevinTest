using System;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Termination
{
    public class Qualification : BaseEntity
    {
        public string Expression { get; set; }

        [Obsolete("This property is obsolete. Use the Action property instead.")]
        public string TerminationAction { get; set; }

        public TerminationRuleAction Action { get; set; }

        public int SortOrder { get; set; }

        [Obsolete("This property is obsolete. Use the Action.ProrationSettings property instead.")]
        public ProrationSettings ProrationSettings { get; set; }
    }
}
