using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IOrderRepository
    {
        // TODO create DTOs and add interface methods.
        // see Portal API (in legacy) for implementation and interface signatures.
        // CancelOrderResponse CancelOrder
        // UpdateOrderResponse ChangeLimitOrder
        // BrokerOrderSetup GetBrokerSetupForOrders - MKT/DAY/GTC, Limit price increments, limit price increment message, max transaction limit, buffer(?)
        // string[] GetOrderRequestValidations - validate against broker setup. to be used during ls sale
    }
}
