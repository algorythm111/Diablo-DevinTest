using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum PiuEventType
    {
        [Description("PIU Distribution")]
        PIUDistribution,
        [Description("PIU Banking")]
        PIUBanking,
        [Description("PIU Cash Distribution")]
        PIUCashDistribution,
        [Description("PIU Stock Distribution")]
        PIUStockDistribution
    }
}