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
    public class GetLongShareOrderResult : IGetLongShareOrderResult
    {
        public List<LongShareOrder> LongShareOrders { get; set; }
        public CompanyBroker BrokerOrderSettings { get; set; }

        public GetLongShareOrderResult()
        {
            LongShareOrders = new List<LongShareOrder>();
        }
    }
}
