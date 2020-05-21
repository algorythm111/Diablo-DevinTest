using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum PiuDistributionAccountingType
    {
        [Description("Black Scholes Model")]
        BlackScholesModel,
        [Description("Intrinsic Value Method")]
        IntrinsicValueMethod
    }
}
