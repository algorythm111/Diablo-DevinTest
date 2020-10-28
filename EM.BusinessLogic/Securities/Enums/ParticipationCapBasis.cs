using System.ComponentModel;

namespace EM.BusinessLogic.Securities.Enums
{
    public enum ParticipationCapBasis
    {
        [Description("Fixed Price Per Share")]
        FixedPricePerShare,

        [Description("Percentage of Original Price")]
        PercentageOfOriginalPrice,
    }
}
