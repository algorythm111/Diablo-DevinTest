using EM.BusinessLogic.Common.Enums;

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
    }
}
