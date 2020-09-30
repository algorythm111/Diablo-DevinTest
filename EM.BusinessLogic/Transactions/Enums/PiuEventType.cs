using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum PiuEventType
    {
        [Description("PIU Distribution")]
        PIUDistribution,
        [Description("PIU Banking")]
        PIUBanking,
        [Description("PIU Banking- Performance True-Up")]
        PIUPerformanceTrueup,
        [Description("PIU Performance - Cash")]
        PIUPerformanceCash,
        [Description("PIU Performance - Stock")]
        PIUPerformanceStock,
        [Description("PIU 83b Election")]
        PIU83b,
        [Description("PIU Repurchase")]
        PIURepurchase
    }
}