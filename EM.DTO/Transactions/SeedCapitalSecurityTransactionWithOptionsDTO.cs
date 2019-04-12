using System;
using System.Collections.Generic;
using EM.DTO.Common;
using EM.DTO.Companies;
using EM.DTO.Equityholders;
using EM.DTO.Securities;

namespace EM.DTO.Transactions
{
    public class SeedCapitalSecurityTransactionWithOptionsDTO : SeedCapitalSecurityTransactionDTO
    {
        public string SecurityName { get; set; }
        public string ConversionSecurityName { get; set; }
        public string SecurityHolderCategory { get; set; }
        public string FractionalSharePayoutMethod { get; set; }
        public decimal? TotalConversionAmount { get; set; }
        public decimal? CashResidual { get; set; }
        public decimal? InterestPaid { get; set; }
        public decimal? DebtConverted { get; set; }
    }
}