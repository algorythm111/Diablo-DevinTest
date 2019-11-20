using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Orders;
using EM.BusinessLogic.Orders.Enums;
using EM.Entities.Brokers;
using EM.Entities.Exercises;
using System.Data;
using System.Data.Entity;
using Oracle.ManagedDataAccess.Client;
using EM.Entities.Helpers;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.Entities.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IFIXService fixService;
        private readonly IOracleContext dbContext;
        private readonly TransactionEnumTranslator transactionEnumTranslator;

        public OrderRepository(IOracleContext dbCtx, IFIXService fixSvc, TransactionEnumTranslator trxEnumTranslator)
        {
            fixService = fixSvc;
            dbContext = dbCtx;
            transactionEnumTranslator = trxEnumTranslator;
        }

        #region Business Service layer
        public CancelOrderResult CancelOrder(decimal orderId, decimal companyId, decimal equityHolderId, RoleEnum role)
        {
            EMS_ORDER order = GetOrderByIdForEquityHolder(orderId, companyId, equityHolderId);
            if (order == null)
            {
                Log.Error($"Cannot cancel the order. Order id {orderId} for eqid {equityHolderId} compid {companyId} not found.");
                return CancelOrderResult.CreateErrorResult(OrderMessageProvider.OrderNotFound);
            }

            // check if order can be cancelled
            DateTime exchangeNextOpenDate = GetNextExchangeOpenDateTime(StockExchange.NYSE);
            string cancellationValidationMessage = CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);
            if (string.IsNullOrEmpty(cancellationValidationMessage))
            {
                Log.Error($"Cannot cancel the order. Order id {orderId} for eqid {equityHolderId} reason: {cancellationValidationMessage}.");
                return CancelOrderResult.CreateErrorResult(OrderMessageProvider.OrderCannotBeCanceled);
            }

            // try to cancel order

            // update order state

            return CancelOrderResult.CreateSuccessResult();
        }

        /// <summary>
        /// Check if order meets cancellation requirements. Code was copied from Legacy sys solution.
        /// see APIs OrderDetailsService for the source.
        /// Diablo implementation should be treated as a source of truth in the future.
        /// </summary>
        /// <param name="order"></param>
        /// <param name="exchangeNextOpenDate"></param>
        /// <param name="secondsUntilExchangeClose"></param>
        /// <param name="role"></param>
        /// <returns></returns>
        public virtual string CheckIfOrderCanBeCancelled(EMS_ORDER order, DateTime exchangeNextOpenDate, RoleEnum role)
        {
            if (order == null) { return OrderMessageProvider.OrderNotFound; }
            if (role != RoleEnum.Employee && role != RoleEnum.Broker_CSR) { return OrderMessageProvider.InvalidRole; }

            // Per Thierry/StockCross - if the Communication has been sent, but no responose (R Status) do not allow cancellations)
            if (order.EMS_FIX_ORDER?.STATUS == "S") { return OrderMessageProvider.NoFixResponse; }

            var partialFill = transactionEnumTranslator.TranslateOrderStatus(OrderStatus.PartialFill, useOracleCode: true);
            var pending = transactionEnumTranslator.TranslateOrderStatus(OrderStatus.Pending, useOracleCode: true);
            if (order.STATUS != partialFill && order.STATUS != pending) { return OrderMessageProvider.OrderStatusNotCancellable; }

            if (exchangeNextOpenDate > order.ORDEREXPIRATIONDATE)
            {
                return OrderMessageProvider.OrderExpired;
            }

            OrderActionType orderType = transactionEnumTranslator.TranslateOrderActionType(order.ACTION, useOracleCode: true);
            if (orderType != OrderActionType.GoodTillCancelled && orderType != OrderActionType.Market && orderType != OrderActionType.DayLimit)
            { 
                return OrderMessageProvider.InvalidOrderType;
            }
                        
            return null;
        }

        public ChangeLimitOrderResult ChangeLimitOrder(decimal orderId, decimal companyId, decimal equityHolderId, RoleEnum role, decimal newLimitPrice)
        {
            EMS_ORDER order = GetOrderByIdForEquityHolder(orderId, companyId, equityHolderId);
            if (order == null)
            {
                return ChangeLimitOrderResult.CreateErrorResult(OrderMessageProvider.OrderNotFound, null, null);
            }

            // check if order limit price can be updated

            // validate limit price increment

            // try to change limit price on the order

            // update order state

            return ChangeLimitOrderResult.CreateSuccessResult();
        }

        public BrokerOrderSetup GetBrokerSetupForOrders(decimal companyId, decimal brokerId)
        {
            EMS_COMPANY_BROKER companyBroker = this.GetCompanyBroker(companyId, brokerId);
            if (companyBroker == null) { return null; }

            bool canChangeLimitOrder = companyBroker.EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD?
                .Any(c => c.LIMITORDERCHANGETYPEID == (int)LimitOrderChangeType.LimitOrderPriceChange) ?? false;

            return new BrokerOrderSetup()
            {
                CompanyBrokerId = companyBroker.COMPANYBROKERID,
                GtcOrderEnabled = "Y" == companyBroker.GTCLIMITORDERSUPPORTEDFLAG,
                LimitOrderEnabled = "Y" == companyBroker.DAYLIMITORDERSUPPORTEDFLAG,
                TickSizeEnabled = "Y" == companyBroker.SUPPORTMINPRICEINCREMENTFLAG,
                UserDollarForMaxAmount = "D" == companyBroker.SHAREORDOLLARAMOUNTCODE,
                MaxTransactionAmount = companyBroker.MAXVALUEFIXTRANSACTION,
                TickSize = companyBroker.MINPRICEINCREMENT,
                TickSizeError = companyBroker.MINPRICEINCREMENTERRORMSG,
                CanChangeLimitOrder = canChangeLimitOrder
            };
        }
        #endregion

        #region Repo + infrastructure layer
        public virtual EMS_COMPANY_BROKER GetCompanyBroker(decimal companyId, decimal brokerId)
        {
            return dbContext.EMS_COMPANY_BROKERS.AsNoTracking()
                .Include(cb => cb.EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD)
                .FirstOrDefault(cb => cb.COMPANYID == companyId && cb.BROKERID == brokerId);
        }

        public virtual EMS_ORDER GetOrderByIdForEquityHolder(decimal orderId, decimal companyId, decimal equityHolderId)
        {
            return dbContext.EMS_ORDERS
                .Include(o => o.EMS_FIX_ORDER)
                .FirstOrDefault(o => o.ORDERID == orderId && o.COMPANYID == companyId && o.EQUITYHOLDERID == equityHolderId);
        }

        public virtual DateTime GetNextExchangeOpenDateTime(StockExchange stockExchange)
        {
            const string sql = @"select pkg_ems_stock_exchange.NEXT_EXCHANGE_OPEN_DATETIME_PT(:ExchangeID) from dual";
            DateTime nextOpenDateTime = dbContext.Database.SqlQuery<DateTime>(
                sql,
                new OracleParameter(":ExchangeId", stockExchange.ToString()))
                .FirstOrDefault();
            return nextOpenDateTime;
        }
        #endregion
    }
}
