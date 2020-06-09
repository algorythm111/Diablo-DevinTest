using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.LongShares
{
    public class UtxLongSharesTransactionPptDto
    {
        public decimal LotId { get; set; }
        public decimal TransactionId { get; set; }
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; }
        public string TransactionStatus { get; set; }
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
        public string OrderStatus { get; set; }
        public string OrderType { get; set; }
        public string FixOrderStatus { get; set; }
        public bool CanCancel { get; set; }
        public bool CanChangeLimitPrice { get; set; }
    }
}
