using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Lookup;

namespace EM.BusinessLogic.Termination
{
    public class TerminationRuleAction
    {
        public ComplexTerminationAction TerminationAction { get; set; }

        public int? GracePeriod { get; set; }

        public CommonDateType? GracePeriodUnit { get; set; }

        public int? OptionExpiration { get; set; }

        public CommonDateType? OptionExpirationUnit { get; set; }

        public ProrationSettings ProrationSettings { get; set; }

        public LookupValueDomain FlipTerminationReason { get; set; }
    }
}
