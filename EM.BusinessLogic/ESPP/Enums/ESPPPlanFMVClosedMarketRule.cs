using System.ComponentModel;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPPlanFMVClosedMarketRule
    {
        [Description("First Business Day Prior")]
        FirstBusinessDayPrior,
        [Description("Next Business Day After")]
        NextBusinessDayAfter
    }
}
