using EM.BusinessLogic.LongShares.Enums;
using EM.BusinessLogic.Transactions.Enums;
using System;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.LongShares
{
    public class UtxLongSharesTransaction
    {
        public decimal LotId { get; set; }
        public decimal TransactionId { get; set; }
        public DateTime TransactionDate { get; set; }
        public LSTransactionType TransactionType { get; set; }
        public LSTransactionStatus TransactionStatus { get; set; }
        public decimal SharesRequested { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal CostBasis { get; set; }
        public DateTime? LotDate { get; set; }
        public decimal LotShares { get; set; }
        public decimal AvailableShares { get; set; }
        public decimal? SharesFilled { get; set; }
        public bool IsTransferIntoNewLot { get; set; }

        // Order Info
        public decimal? OrderId { get; set; }
        public decimal? LimitPrice { get; set; }
        public DateTime? OrderExpirationDate { get; set; }
        public OrderStatus? OrderStatus { get; set; }
        public OrderActionType? OrderType { get; set; }
        public string FixOrderStatus { get; set; }
        public bool CanCancel { get; set; }
        public bool CanChangeLimitPrice { get; set; }

        [Transaction]
        public string GetTransactionTypeString()
        {
            return this.TransactionType.ToString("G");
        }

        [Transaction]
        public string GetTransactionStatusString()
        {
            return this.TransactionStatus.ToString("G");
        }

        [Transaction]
        public string GetOrderStatusString()
        {
            return this.OrderStatus.HasValue ? this.OrderStatus.Value.ToString("G") : null;
        }

        [Transaction]
        public string GetOrderTypeString()
        {
            return this.OrderType.HasValue ? this.OrderType.Value.ToString("G") : null;
        }
    }
}
