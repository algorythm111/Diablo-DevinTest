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
}