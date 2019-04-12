using System.ComponentModel;

namespace EM.BusinessLogic.Awards.Enums
{
    public enum AwardPaymentMethod
    {
        [Description("")]
        Undefined,
        [Description("Cash/Check")]
        CashCheck,
        [Description("From Account")]
        FromAccount,
        [Description("Payroll Withholding")]
        PayrollWithholding,
        Loan,
        [Description("Sell to Cover")]
        SellToCover,
        [Description("Withhold to Cover")]
        WithholdToCover,
        [Description("Stock Swap")]
        StockSwap,
        [Description("Sell All")]
        SellAll,
        [Description("Sell Remaining")]
        SellRemaining,
        [Description("From Sale Proceeds")]
        FromSaleProceeds
    }
}
