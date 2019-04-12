using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces;
using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPEmployeeTransactionShallow : BaseEntity
    {
        public int? ChildPurchaseId { get; set; }
        public string ClientEmployeeTransactionId { get; set; }
        public ESPPContributionType? ContributionType { get; set; }
        public string Description { get; set; }
        public int? EquityholderId { get; set; }
        public decimal? ExchangeRate { get; set; }
        public int? PurchaseId { get; set; }
        public int? PurchasePeriodId { get; set; }
        public decimal? PurchasePrice { get; set; }
        public int? PurchaseSequenceNumber { get; set; }
        public decimal? TransactionAmountForeign { get; set; }
        public decimal TransactionAmountUs { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal? TransactionShares { get; set; }
        public ESPPEmployeeTransactionType TransactionTypeCode { get; set; }
    }
}
