namespace EM.Tests.UI.Model.Diablo.Enums
{
    // [Obsolete("Use EM.BusinessLogic.Awards.Enums.AwardPaymentMethod or EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod")]
    public static class SoePayments
    {
        public const string Cashless = "Cashless";
        public const string CashOrCheck = "Cash/Check";
        public const string FromAccount = "From Account";
        public const string FromSaleProceeds = "From Sale Proceeds";
        public const string Loan = "Loan";
        public const string PayrollWithholding = "Payroll Withholding";
        public const string SellToCover = "Sell to Cover";
        public const string StockSwap = "Stock Swap";
        public const string WithholdToCover = "Withhold to Cover";
        public const string Other = "Other";

        public static string CashlessConvert(string input)
        {
            if (input == SoePayments.Cashless)
                return SoePayments.FromSaleProceeds;
            return input;
        }
    }
}
