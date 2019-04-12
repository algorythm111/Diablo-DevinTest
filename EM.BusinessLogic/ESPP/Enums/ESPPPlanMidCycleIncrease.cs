using System.ComponentModel;
namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPPlanMidCycleIncrease
    {
        [Description("No Increases Allowed")] 
        NoIncreasesAllowed,
        [Description("Unlimited Increases")]
        UnlimitedIncreases,
        [Description("Limit Increases To")]
        LimitIncreasesTo
    }
}
