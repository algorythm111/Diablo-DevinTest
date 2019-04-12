using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum PricingModel
    {
        [Description("Black Scholes Model")]
        BlackScholesModel,

        [Description("FASB Minimum Value Model")]
        FASBMinimumValueModel
    }
}
