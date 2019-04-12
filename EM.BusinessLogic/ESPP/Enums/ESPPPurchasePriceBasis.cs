using System.ComponentModel;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPPurchasePriceBasis
    {
        [Description("Lookback (lower Grant or Purchase Date FMV)")]
        LowerOfGrantDateFMVorPurchaseDateFMV,
        [Description("Beginning of Offering Period FMV")]
        BeginningOfOfferingPeriodFMV,
        [Description("Purchase Date FMV")]
        PurchaseDateFMV
    }
}
