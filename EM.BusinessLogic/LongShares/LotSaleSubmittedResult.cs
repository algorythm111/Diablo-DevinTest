using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class LotSaleSubmittedResult
    {
        public string OrderId { get; set; }
        public DateTime? OrderSubmissionTime { get; set; }

        public bool IsLotSaleRequestValid { get; set; }
        public bool AccountHasBalance { get; set; }
        public decimal? TotalFeesAndCommissions { get; set; }
        public double? CurrentMarketPrice { get; set; }
        public string CompanyTicker { get; set; }
        public List<LongSharesLot> LotsToReview { get; set; }
    }
}
