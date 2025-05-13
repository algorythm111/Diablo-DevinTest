using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum ProrationType
    {
        [Description("Constant Proration Ratio")]
        Constant,

        [Description("Linear Proration Ratio")]
        Linear
    }
}
