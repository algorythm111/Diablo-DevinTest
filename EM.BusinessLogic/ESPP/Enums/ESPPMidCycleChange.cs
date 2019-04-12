using System.ComponentModel;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPMidCycleChange
    {
        [Description("No Changes Allowed")]
        NoChangesAllowed,
        [Description("Unlimited Changes")]
        UnlimitedChanges,
        [Description("Limit Changes To")]
        LimitChangesTo
    }
}

