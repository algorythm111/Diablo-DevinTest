using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum PerformanceEventType
    {
        [Description("Performance Banking")]
        PerformanceBanking,
        [Description("Performance NQ Vesting")]
        PerformanceNqVesting,
        [Description("Vest With Release")]
        VestWithRelease,
        [Description("Vest With Deferral")]
        VestWithDeferral,
        [Description("CPSU Payout With Release")]
        CpsuPayoutWithRelease,
        [Description("Deferred Release")]
        DeferredRelease
    }

    //TODO: When the whole implementation is done I will move this to a new file.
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