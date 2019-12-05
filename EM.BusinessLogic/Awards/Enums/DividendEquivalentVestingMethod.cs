using System.ComponentModel;

namespace EM.BusinessLogic.Awards.Enums
{
    public enum DividendEquivalentVestingMethod
    {
        [Description("Entire Schedule")]
        EntireSchedule,
        [Description("Remaining Schedule")]
        RemainingSchedule,
        [Description("Unvested Schedule")]
        UnvestedSchedule
    }
}
