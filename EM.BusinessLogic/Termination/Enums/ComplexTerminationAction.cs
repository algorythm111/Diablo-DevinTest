using System.ComponentModel;

namespace EM.BusinessLogic.Termination
{
    public enum ComplexTerminationAction
    {
        [Description("F")]
        Forfeit,

        [Description("A")]
        Accelerate,

        [Description("V")]
        ContinueVest,

        [Description("7")]
        Prorate,

        [Description("C")]
        Cancel,
    }
}
