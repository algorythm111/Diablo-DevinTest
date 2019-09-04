using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class LotSaleReviewResponse
    {
        public bool IsLotSaleRequestValid { get; set; }
        public bool AccountHasBalance { get; set; }
        public decimal? TotalFeesAndCommissions { get; set; }
        public double? CurrentMarketPrice { get; set; }
        public string CompanyTicker { get; set; }
        public List<LongSharesLotPptDto> LotsToReview { get; set; }

        //public LotSaleReviewResponse()
        //{
        //    this.LotsToReview = new List<LongSharesLotPptDto>();
        //}

        //public LotSaleReviewResponse(LotSaleReviewResult review) : this()
        //{
        //    if (review == null) { return; }

        //    this.IsLotSaleRequestValid = review.IsLotSaleRequestValid;
        //    this.AccountHasBalance = review.AccountHasBalance;
        //    this.TotalFeesAndCommissions = review.TotalFeesAndCommissions;
        //    this.CurrentMarketPrice = review.CurrentMarketPrice;
        //    this.CompanyTicker = review.CompanyTicker;
        //}
    }
}
