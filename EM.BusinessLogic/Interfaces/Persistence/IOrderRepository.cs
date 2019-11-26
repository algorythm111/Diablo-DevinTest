using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Orders;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IOrderRepository
    {
        // Business service
        CancelOrderResult CancelOrder(
            decimal orderId, decimal companyId, decimal equityHolderId, RoleEnum role, ExerciseCancellationReason reason);
        ChangeLimitOrderResult ChangeLimitOrder(string webserviceHost, string SUID, decimal orderId, decimal companyId, decimal equityHolderId, RoleEnum role, decimal newLimitPrice);
        // string[] GetOrderRequestValidations - validate against broker setup. may be used during ls sale

        // Data access service
        CompanyBroker GetBrokerSetupForOrders(decimal companyId, decimal brokerId);
    }
}
