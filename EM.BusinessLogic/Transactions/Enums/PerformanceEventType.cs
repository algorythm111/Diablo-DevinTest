using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum PerformanceEventType
    {
        [Description("Performance Banking/Hybrid")]
        PerformanceBanking,
        [Description("Performance NQ Vesting")]
        PerformanceNqVesting,
        [Description("Vest With Release")]
        VestWithRelease,
        [Description("Vest With Deferral")]
        VestWithDeferral,
        [Description("Cash Payout Performance Based")]
        CpsuPayoutWithRelease,
        [Description("Deferred Release")]
        DeferredRelease,
        [Description("PIU Performance True Up")]
        PIUPerfTrueUp,
        [Description("DEU Vested Not Released")]
        DEUVestedNotReleased
    }
}