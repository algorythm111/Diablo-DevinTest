using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Termination
{
    public class TerminationRuleAction : BaseEntity
    {
        public string TerminationAction { get; set; } //TODO convert to enum

        public int? GracePeriod { get; set; }

        public CommonDateType? GracePeriodUnit { get; set; }

        public int? OptionExpiration { get; set; }

        public CommonDateType? OptionExpirationUnit { get; set; }

        public ProrationSettings ProrationSettings { get; set; }
    }
}
