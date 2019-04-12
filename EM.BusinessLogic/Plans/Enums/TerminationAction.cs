using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum TerminationAction
    {
        Forfeit,
        Accelerate,
        [Description("Continue Vest")]
        ContinueVest,
        [Description("Prorate with Continue Vest")]
        ProrateWithContinueVest
    }
}
