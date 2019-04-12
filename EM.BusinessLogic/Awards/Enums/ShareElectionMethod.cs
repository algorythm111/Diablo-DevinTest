using System.ComponentModel;

namespace EM.BusinessLogic.Awards.Enums
{
    public enum ShareElectionMethod
    {
        [Description("")]
        Undefined,
        [Description("Sell Remaining")]
        SellRemaining,
        [Description("Hold Remaining")]
        HoldRemaining,
        [Description("Hold All")]
        HoldAll,
        [Description("Sell All")]
        SellAll
    }
}
