using System;
using System.Collections;
using System.Collections.Generic;
using EM.DTO.Equityholders;
using EM.DTO.TransactionAttribute;

namespace EM.DTO.Transactions
{
    public class ExerciseAndEventDTO
    {
        public int Id { get; set; }
        public decimal? SequenceNumber { get; set; }
        public EquityHolderDTO EquityHolder { get; set; }
        public string GrantNumber { get; set; }
        public DateTime? GrantDate { get; set; }
        public string AwardType { get; set; }
        public string AwardTypeString { get; set; }
        public decimal? GrantPrice { get; set; }
        public Awards.CurrencyInputDTO GrantPriceInput { get; set; }
        public string StockExchangeCurrency { get; set; }
        public decimal? SharesGranted { get; set; }
        public decimal? SharesDistributed { get; set; }
        public string TransactionType { get; set; } // To get the string value from DB 
        public string ExerciseStatus { get; set; } // To get the string value from DB 
        public string ClientSequenceNumber { get; set; }
        public decimal? TransactionReferenceId { get; set; }
        public string TransactionTypeString { get; set; } // To get the string value from DB 
        public DateTime? EventDate { get; set; }
        public decimal? EventShares { get; set; }
        public bool IsEvent { get; set; }
        public decimal GrantId { get; set; }
        public bool HasLongSharesLots { get; set; }
        public bool HasCreatedLongSharesLots { get; set; }
        public bool IsPiuPerformance { get; set; }
        public string AwardPaymentMethod { get; set; }
        public string TaxPaymentMethod { get; set; }
        public string TickerSymbol { get; set; }
        public string Plan { get; set; }
        public bool GrantHasTerminationWithProration { get; set; }
    }
}
