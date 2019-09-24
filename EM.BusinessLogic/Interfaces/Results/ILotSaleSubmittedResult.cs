using EM.BusinessLogic.LongShares;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Results
{
    public interface ILotSaleSubmittedResult: ISaveResult
    {
        string SaleSequenceNumber { get; set; }
        DateTime? OrderSubmissionTime { get; set; }
        decimal? TotalFeesAndCommissions { get; set; }
        double? CurrentMarketPrice { get; set; }
        string CompanyTicker { get; set; }
        List<LongSharesSaleLot> LotsToReview { get; set; }
    }
}
