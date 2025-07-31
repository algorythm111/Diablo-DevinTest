using System;
using System.Collections.Generic;
using EM.DTO.Awards;
using EM.DTO.Equityholders;
using EM.DTO.Taxes;
using EM.DTO.TransactionAttribute;

namespace EM.DTO.Transactions
{
    public class RestrictedStockEventDTO
    {
        public int Id { get; set; }
        public int EquityholderId { get; set; }
        public int AwardId { get; set; }
        public DateTime? EventDate { get; set; }
        public string TransactionType { get; set; } // enum
        public string TaxEventType { get; set; } // enum
        public DateTime? ProcessedEventDate { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public decimal EventShares { get; set; }
        public decimal? REShares { get; set; }
        public decimal DividendEquivalentShares { get; set; }
        public decimal? RetirementEligibleDEShares { get; set; }
        public string TaxPaymentMethod { get; set; } // enum
        public string ShareElectionMethod { get; set; } // enum
        public decimal FMVonEventDate { get; set; }
        public decimal OrdinaryIncome { get; set; }
        public decimal SalePrice { get; set; }
        public decimal SharesSold { get; set; }
        public decimal FeesAndCommissions { get; set; }
        public decimal CashDistributed { get; set; }
        public decimal SharesWithheldForTaxes { get; set; }
        public decimal SharesWithheldForTaxesApplied { get; set; }
        public decimal SharesWithheldFmvOverride { get; set; }
        public decimal CashDEUDistributions { get; set; }
        public List<ExerciseTaxItemDTO> TaxItems { get; set; }
        public EquityHolderDTO EquityHolder { get; set; }
        public RestrictedAwardDTO RestrictedAward { get; set; }
        public List<TransactionAttributeMappingDto> TransactionAttributes { get; set; }

        public RestrictedStockEventDTO()
        {
            TaxItems = new List<ExerciseTaxItemDTO>();
            EquityHolder = new EquityHolderDTO();
            RestrictedAward = new RestrictedAwardDTO();
            TransactionAttributes = new List<TransactionAttributeMappingDto>();
        }
    }
}
