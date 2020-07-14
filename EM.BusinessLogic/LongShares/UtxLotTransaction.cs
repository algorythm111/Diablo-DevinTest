using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class UtxLotTransaction
    {
        public decimal TransactionId { get; set; }
        public decimal LotId { get; set; }

        public string Type { get; set; }
        public string Status { get; set; }
        public string OrderStatus { get; set; }

        public decimal SharesRequested { get; set; }
        public decimal? SharesSold { get; set; }
        public decimal? SalePrice { get; set; }
        public DateTime? SellDate { get; set; }

        public DateTime? PurchaseDate { get; set; }
        public decimal? CostBasis { get; set; }
        public DateTime TransactionDate { get; set; }
        public DateTime? DisqualifyingDispositionBeforeDate { get; set; }
        public bool? IsDisqualifyingDisposition { get; set; }
    }
}
