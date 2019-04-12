using System.ComponentModel;

namespace EM.BusinessLogic.Awards.Enums
{
    public enum ElectionMethod
    {
        [Description("")]
        Undefined,
        [Description("Hold All")]
        HoldAll,
        [Description("Sell All")]
        SellAll,
        [Description("Sell to Cover")]
        SellToCover,
        [Description("Withhold to Cover")]
        WithholdToCover,
        [Description("Hold Remaining")]
        HoldRemaining,
        [Description("Sell Remaining")]
        SellRemaining
    }
}