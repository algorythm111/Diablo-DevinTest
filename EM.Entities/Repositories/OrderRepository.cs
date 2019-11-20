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

namespace EM.Entities.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        public const string OrderNotFound = "OrderNotFound";
        public const string OrderCannotBeCanceled = "OrderCannotBeCanceled";
        public const string NotALimitOrder = "NotALimitOrder";
        public const string OrderLimitCannotBeChanged = "OrderLimitCannotBeChanged";

        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IFIXService fixService;
        private readonly IOracleContext dbContext;

        public OrderRepository(IOracleContext dbCtx, IFIXService fixSvc)
        {
            fixService = fixSvc;
            dbContext = dbCtx;
        }

        #region Business Service layer
        public CancelOrderResult CancelOrder(decimal orderId, decimal companyId, decimal equityHolderId, RoleEnum role)
        {
            EMS_ORDER order = GetOrderByIdForEquityHolder(orderId, companyId, equityHolderId);
            if (order == null)
            {
                return CancelOrderResult.CreateErrorResult(OrderNotFound);
            }

            // check if order can be cancelled

            // try to cancel order

            // update order state

            return CancelOrderResult.CreateSuccessResult();
        }

        public ChangeLimitOrderResult ChangeLimitOrder(decimal orderId, decimal companyId, decimal equityHolderId, RoleEnum role, decimal newLimitPrice)
        {
            EMS_ORDER order = GetOrderByIdForEquityHolder(orderId, companyId, equityHolderId);
            if (order == null)
            {
                return ChangeLimitOrderResult.CreateErrorResult(OrderNotFound, null, null);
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
