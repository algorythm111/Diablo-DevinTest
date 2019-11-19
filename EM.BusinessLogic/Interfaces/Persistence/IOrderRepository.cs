using EM.BusinessLogic.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IOrderRepository
    {
        string CancelOrder(CancelPendingOrderRequest cancelOrderRequest);
        ChangeLimitOrderResult ChangeLimitOrder(ChangeLimitOrderRequest newLimitRequest);
        BrokerOrderSetup GetBrokerSetupForOrders(decimal companyId, decimal brokerId);
        // string[] GetOrderRequestValidations - validate against broker setup. may be used during ls sale
    }
}
