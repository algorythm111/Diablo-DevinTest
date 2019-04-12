using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum IssueType
    {
        [Description("Stock Sale")]
        StockSale,
        [Description("Option Exercise")]
        OptionExercise,
        [Description("Warrant Exercise")]
        WarrantExercise,
        [Description("Option Repurchase")]
        OptionRepurchase,
        [Description("SAR Exercise")]
        SARExercise,
        [Description("Restricted Stock")]
        RestrictedStock,
        [Description("Purchase")]
        Purchase,
        [Description("Dividend")]
        Dividend,
        [Description("Transferred Shares")]
        TransferredShares,
        [Description("Convertible Debt Issuance")]
        ConvertibleDebtIssuance,
        [Description("SAFE Issuance")]
        SafeIssuance,
        [Description("Conversion Security")]
        ConversionSecurity
    }
}
