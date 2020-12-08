using System.ComponentModel;

namespace EM.BusinessLogic.Securities.Enums
{
    public enum LiquidationRightsPreference
    {
        [Description("Fixed Multiple %")]
        FixedMultiple,

        [Description("Fixed Price Per Share")]
        FixedPricePerShare,

        [Description("Preference % Varies Over Time")]
        PreferenceVariesOverTime,
    }
}
