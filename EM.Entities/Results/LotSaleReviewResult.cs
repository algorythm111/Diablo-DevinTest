using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares;
using System.Collections.Generic;

namespace EM.Entities.Results
{
    public class LotSaleReviewResult: SaveResult, ILotSaleReviewResult
    {
        public decimal? TotalFeesAndCommissions { get; set; }
        public double? CurrentMarketPrice { get; set; }
        public string CompanyTicker { get; set; }
        public List<LongSharesSaleLot> LotsToReview { get; set; }

        public LotSaleReviewResult() : base() { }

        public LotSaleReviewResult(string errorMessage) : this()
        {
            this.Errors.Add(errorMessage);
        }
    }
}
