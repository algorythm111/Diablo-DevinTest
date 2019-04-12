using System;

namespace EM.DTO.ESPP
{
    public class ESPPEmployeeTransactionShallowDTO
    {
        public int? ChildPurchaseId { get; set; }
        public string ClientEmployeeTransactionId { get; set; }
        public string ContributionType { get; set; }//enum
        public string Description { get; set; }
        public int? EquityholderId { get; set; }
        public decimal? ExchangeRate { get; set; }
        public int Id { get; set; }
        public int? PurchaseId { get; set; }
        public int? PurchasePeriodId { get; set; }
        public decimal? PurchasePrice { get; set; }
        public int? PurchaseSequenceNumber { get; set; }
        public decimal? TransactionAmountForeign { get; set; }
        public decimal TransactionAmountUs { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal? TransactionShares { get; set; }
        public string TransactionTypeCode { get; set; }//enum
    }
}
