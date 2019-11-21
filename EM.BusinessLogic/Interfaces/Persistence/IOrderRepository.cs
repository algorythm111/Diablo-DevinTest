using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Orders;
using EM.DTO.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IOrderRepository
    {
        CancelOrderResult CancelOrder(decimal orderId, decimal companyId, decimal equityHolderId, RoleEnum role);
        CancelOrderResult CancelFixOrder(FixOrderDto existingFixOrder, decimal userId, bool suppressFixMessage = false);
        ChangeLimitOrderResult ChangeLimitOrder(decimal orderId, decimal companyId, decimal equityHolderId, RoleEnum role, decimal newLimitPrice);
        BrokerOrderSetup GetBrokerSetupForOrders(decimal companyId, decimal brokerId);
        // string[] GetOrderRequestValidations - validate against broker setup. may be used during ls sale
    }
}
