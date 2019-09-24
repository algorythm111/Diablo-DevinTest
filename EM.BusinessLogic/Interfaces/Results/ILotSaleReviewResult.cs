using EM.BusinessLogic.LongShares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Results
{
    public interface ILotSaleReviewResult : ISaveResult
    {
        decimal? TotalFeesAndCommissions { get; set; }
        double? CurrentMarketPrice { get; set; }
        string CompanyTicker { get; set; }
        List<LongSharesSaleLot> LotsToReview { get; set; }
    }
}
