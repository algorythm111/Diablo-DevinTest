using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Results
{
    public interface IGetLongShareOrderResult
    {
        List<LongShareOrder> LongShareOrders { get; set; }
        CompanyBroker BrokerOrderSettings { get; set; }
        
    }
}
