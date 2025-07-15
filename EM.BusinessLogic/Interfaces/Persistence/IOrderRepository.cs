using EM.BusinessLogic.Enums;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.Orders;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Orders;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IOrderRepository
    {
        // Business service
        (decimal? orderId, IEnumerable<string> errors) CreateOrder(
            string webserviceHost,
            decimal securityId,
            decimal numberOfShares,
            decimal? limitPrice,
            OrderActionType orderType,
            DateTime orderDate,
            string suid,
            decimal brokerId,
            decimal fixBrokerId,
            decimal? advisorId,
            string ticker,
            string accountNumber,
            decimal companyId,
            decimal equityHolderId,
            decimal userId,
            double? fmv,
            string traderInfo);

        CancelOrderResult CancelOrder(
            decimal orderId, decimal companyId, decimal equityHolderId, RoleEnum role, ExerciseCancellationReason reason);
        ChangeLimitOrderResult ChangeLimitOrder(
            string webserviceHost,
            string SUID,
            decimal orderId,
            decimal companyId,
            decimal equityHolderId,
            RoleEnum role,
            decimal newLimitPrice);
        // string[] GetOrderRequestValidations - validate against broker setup. may be used during ls sale

        // Data access service
        CompanyBroker GetBrokerSetupForOrders(decimal companyId, decimal brokerId);
        bool SetActionsOnLsSaleOrders(List<LongShareOrder> lsOrders, CompanyBroker brokerSettings, RoleEnum role, decimal companyId, decimal brokerId);
        string ValidateNewOrderRequest(decimal? limitPrice, OrderActionType orderActionType, decimal companyId, decimal brokerId, decimal requestedShares, double? fmv);
    }
}
