using System;
using EM.DTO.Securities;

namespace EM.DTO.Transactions
{
    [Obsolete("Use " + nameof(SeedCapitalIssuanceDto) + " instead")]
    public class SeedCapitalSecurityTransactionWithOptionsDTO : SeedCapitalSecurityTransactionDTO
    {
        public decimal? CashResidual { get; set; }
        public decimal? DebtConverted { get; set; }
        public decimal? InterestPaid { get; set; }
        public decimal? TotalConversionAmount { get; set; }
        public string ConversionSecurityName { get; set; }
        public string FractionalSharePayoutMethod { get; set; }
        public string SecurityName { get; set; }
        public string CertificateLocation { get; set; }
    }
}