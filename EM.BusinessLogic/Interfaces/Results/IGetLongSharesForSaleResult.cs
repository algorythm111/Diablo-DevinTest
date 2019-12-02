using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.Orders;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Results
{
    public interface IGetLongSharesForSaleResult
    {
        public IEnumerable<LongSharesLot> LongShares { get; set; }
        public string CompanyTicker { get; set; }
        public double? CurrentMarketPrice { get; set; }
        public CompanyBroker OrderSettings { get; set; }
    }
}
