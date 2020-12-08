using System.ComponentModel;

namespace EM.BusinessLogic.Securities.Enums
{
    public enum DividendPaymentPriceCalculation
    {
        [Description("Fixed Value")]
        FixedValue,

        [Description("FMV of Common at Payout")]
        FmvOfCommonAtPayout,

        [Description("Conversion Price")]
        ConversionPrice,
    }
}
