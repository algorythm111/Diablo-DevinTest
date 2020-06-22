using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum PiuEventType
    {
        [Description("PIU Distribution")]
        PIUDistribution = 0,
        [Description("PIU Banking")]
        PIUBanking = 1,
        [Description("PIU Performance - Cash")]
        PIUPerformanceCash = 2,
        [Description("PIU Performance - Stock")]
        PIUPerformanceStock = 3,
        [Description("PIU 83b Election")]
        PIU83b = 4,
        [Description("PIU Repurchase")]
        PIURepurchase
    }
}