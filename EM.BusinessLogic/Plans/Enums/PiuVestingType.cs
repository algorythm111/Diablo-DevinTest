using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum PiuVestingType
    {
        [Description("Unused")]
        Unused,
        [Description("Time Based")]
        TimeBased,
        [Description("Performance Based")]
        PerformanceBased
    }
}
