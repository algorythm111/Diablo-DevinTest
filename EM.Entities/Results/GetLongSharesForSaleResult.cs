using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Results
{
    public class GetLongSharesForSaleResult : IGetLongSharesForSaleResult
    {
        public IEnumerable<LongSharesLot> LongShares { get; set; }
        public string CompanyTicker { get; set; }
        public double? CurrentMarketPrice { get; set; }
        public CompanyBroker OrderSettings { get; set; }

        public GetLongSharesForSaleResult()
        {
            LongShares = Enumerable.Empty<LongSharesLot>();
        }
    }
}
