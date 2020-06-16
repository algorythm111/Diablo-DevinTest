using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum PiuEventType
    {
        [Description("PIU Distribution")]
        PIUDistribution,
        [Description("PIU Banking")]
        PIUBanking,
        [Description("PIU Performance - Cash")]
        PIUPerformanceCash,
        [Description("PIU Performance - Stock")]
        PIUPerformanceStock,
        [Description("PIU Repurchase")]
        PIURepurchase
    }
}