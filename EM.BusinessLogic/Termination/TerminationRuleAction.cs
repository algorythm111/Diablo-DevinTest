using EM.BusinessLogic.Common.Enums;

namespace EM.BusinessLogic.Termination
{
    public class TerminationRuleAction
    {
        public string /*ComplexTerminationAction*/ TerminationAction { get; set; } //TODO convert to enum

        public int? GracePeriod { get; set; }

        public CommonDateType? GracePeriodUnit { get; set; }

        public int? OptionExpiration { get; set; }

        public CommonDateType? OptionExpirationUnit { get; set; }

        public ProrationSettings ProrationSettings { get; set; }
    }
}
