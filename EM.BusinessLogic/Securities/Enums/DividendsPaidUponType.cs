using System.ComponentModel;

namespace EM.BusinessLogic.Securities.Enums
{
    public enum DividendsPaidUponType
    {
        [Description("Both")]
        Both = 1,
        [Description("Conversion")]
        Conversion = 2,
        [Description("Liquidation")]
        Liquidation = 3,
        /// <summary>Default</summary>
        [Description("Neither")]
        Neither = 0
    }
}