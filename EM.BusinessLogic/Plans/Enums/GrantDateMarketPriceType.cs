using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum GrantDateMarketPriceType
    {
        [Description("Prior Day Market Price")]
        PriorDayMarketPrice,
        [Description("Grant Day Market Price")]
        GrantDayMarketPrice
    }
}
