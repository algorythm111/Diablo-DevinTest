using System.ComponentModel;
namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPPlanMidCycleDecrease
    {
        [Description("No Decreases Allowed")]
        NoDecreasesAllowed,
        [Description("Unlimited Decreases")]
        UnlimitedDecreases,
        [Description("Limit Decreases To")]
        LimitDecreasesTo
    }
}
