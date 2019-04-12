using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum ExchangeClosedRule
    {
        [Description("First Business Day Prior")]
        FirstBusinessDayPrior,
        [Description("Next Business Day After")]
        NextBusinessDayAfter
    }
}
