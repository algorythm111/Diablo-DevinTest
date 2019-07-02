namespace EM.BusinessLogic.Transactions
{
    public class SeedCapitalSecurityTransactionWithOptions : SeedCapitalSecurityTransaction
    {
        public decimal? CashResidual                { get; set; }
        public decimal? DebtConverted               { get; set; }
        public decimal? InterestPaid                { get; set; }
        public decimal? TotalConversionAmount       { get; set; }
        public string   ConversionSecurityName      { get; set; }
        public string   FractionalSharePayoutMethod { get; set; }
        public string   SecurityName                { get; set; }
        public string   CertificateLocation         { get; set; }
    }
}