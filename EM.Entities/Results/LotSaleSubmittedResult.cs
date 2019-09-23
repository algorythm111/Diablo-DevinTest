using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares;
using System;
using System.Collections.Generic;

namespace EM.Entities.Results
{
    public class LotSaleSubmittedResult: SaveResult, ILotSaleSubmittedResult
    {
        public string SaleSequenceNumber { get; set; }
        public DateTime? OrderSubmissionTime { get; set; }
        public decimal? TotalFeesAndCommissions { get; set; }
        public double? CurrentMarketPrice { get; set; }
        public string CompanyTicker { get; set; }
        public List<LongSharesSaleLot> LotsToReview { get; set; }
    }
}
