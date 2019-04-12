using System.ComponentModel;

namespace EM.BusinessLogic.Securities.Enums
{
    public enum SecurityType
    {
        [Description("Common Stock")]
        CommonStock,
        [Description("Convertible Debt")]
        ConvertibleDebt,
        [Description("SAFE")]
        Safe,
        [Description("Preferred Stock - Convertible")]
        PreferredStockConvertible,
        [Description("Preferred Stock - Nonconvertible")]
        PreferredStockNonConvertible
    }
}
