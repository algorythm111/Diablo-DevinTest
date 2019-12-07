using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.Orders;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Results
{
    public interface IGetLongSharesForSaleResult
    {
        IEnumerable<LongSharesLot> LongShares { get; set; }
        string CompanyTicker { get; set; }
        double? CurrentMarketPrice { get; set; }
        CompanyBroker OrderSettings { get; set; }
    }
}
