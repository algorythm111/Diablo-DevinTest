using System.ComponentModel;

namespace EM.BusinessLogic.Enums
{
    public enum ForfeitureMethod
    {
        Blank,
        [Description("Hyperbolic (Grant Level)")]
        Hyperbolic,
        HyperbolicByTranche,
        [Description("Static Compounded (Annualized)")]
        StaticCompounded,
        FlatEstimated,
        Actual
    }
}
