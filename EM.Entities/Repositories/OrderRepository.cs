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
using EM.BusinessLogic.FIXServiceReference;
using EM.DTO.Orders;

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

            // try to cancel ems and fix orders
            if (order.EMS_FIX_ORDER != null)
            {
                var dto = order.EMS_FIX_ORDER.MapToDto();
                var brokerSetup = GetBrokerSetupForOrders(companyId, dto.BROKERID.GetValueOrDefault());
                var fixCancelResult = CancelFixOrder(dto, -121, brokerSetup.SupressFixMessage);
                if (!fixCancelResult.Success)
                {
                    var cancelErrors = string.Join(", ", fixCancelResult.Errors);
                    Log.Error($"Cannot cancel the order {orderId}. Reason: {cancelErrors}.");
                    return fixCancelResult;
                }
            }

            // TODO cancel ems_order

            return CancelOrderResult.CreateSuccessResult();
        }

        public virtual CancelOrderResult CancelFixOrder(FixOrderDto existingFixOrder, decimal userId, bool suppressFixMessage)
        {
            var messages = new List<string>();
            if (existingFixOrder == null)
            {
                throw new ArgumentNullException(nameof(existingFixOrder));
            }
            bool successful = true;
            if (string.IsNullOrWhiteSpace(existingFixOrder.FIXMESSAGETYPE))
            {
                successful = false;
                messages.Add($"FIX order message type \"{existingFixOrder.FIXMESSAGETYPE ?? "null"}\" is invalid. Cancellation prohibited.");
            }
            else if (transactionEnumTranslator.TranslateFixMessageType(existingFixOrder.FIXMESSAGETYPE) == FixMessageType.OrderCancel)
            {
                successful = false;
                messages.Add($"Cancellation of FIX order message type {existingFixOrder.FIXMESSAGETYPE} ({nameof(FixMessageType.OrderCancel)}) prohibited.");
            }
            if (string.IsNullOrWhiteSpace(existingFixOrder.STATUS))
            {
                successful = false;
                messages.Add($"FIX order status \"{existingFixOrder.FIXMESSAGETYPE ?? "null"}\" is invalid. Cancellation prohibited.");
            }
            else if (transactionEnumTranslator.TranslateFixOrderStatus(existingFixOrder.STATUS) == FixOrderStatus.Complete)
            {
                successful = false;
                messages.Add($"Cancellation of FIX order status {existingFixOrder.STATUS} ({nameof(FixOrderStatus.Complete)}) prohibited.");
            }
            if (existingFixOrder.BROKERID.HasValue)
            {
                if (!BrokerHasFixSession(existingFixOrder.BROKERID))
                {
                    successful = false;
                    messages.Add($"FIX session not found for broker ID {existingFixOrder.BROKERID.Value}. Cancellation prohibited.");
                }
            }
            else
            {
                successful = false;
                messages.Add($"FIX order broker ID is null. Cancellation prohibited.");
            }

            if (!successful)
            {
                return CancelOrderResult.CreateErrorResult(messages.ToArray());
            }

            decimal? fixOrderId = null;
            if (transactionEnumTranslator.TranslateFixOrderStatus(existingFixOrder.STATUS) != FixOrderStatus.Pending &&
                !suppressFixMessage)
            {
                var newFixOrder = new EMS_FIX_ORDER()
                {
                    ACCOUNTNUMBER = existingFixOrder.ACCOUNTNUMBER,
                    BROKERID = existingFixOrder.BROKERID,
                    BROKERNAME = existingFixOrder.BROKERNAME,
                    COMPANYID = existingFixOrder.COMPANYID,
                    FIXMESSAGETYPE = transactionEnumTranslator.TranslateFixMessageType(FixMessageType.OrderCancel),
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = userId,
                    ORDERID = existingFixOrder.ORDERID,
                    ORIGINALFIXORDERID = existingFixOrder.FIXORDERID,
                    PARTIALFILLEDQUANTITY = 0,
                    PARTIALFILLFIRSTFIXORDERID = existingFixOrder.FIXORDERID,
                    PRICE = existingFixOrder.PRICE,
                    SESSIONID = existingFixOrder.SESSIONID,
                    SHAREQUANTITY = existingFixOrder.SHAREQUANTITY,
                    SIDE = transactionEnumTranslator.TranslateFixSide(FixSide.Sell),
                    STATUS = transactionEnumTranslator.TranslateFixOrderStatus(FixOrderStatus.Pending),
                    TICKERSYMBOL = existingFixOrder.TICKERSYMBOL,
                    TRANSACTIONDATETIME = DateTime.Now,
                    TRANSACTIONID = existingFixOrder.TRANSACTIONID,
                    TRANSACTIONTYPEID = existingFixOrder.TRANSACTIONTYPEID
                };
                fixOrderId = CreateNewFixOrder(newFixOrder);

                var newFixLogMsg = new EMS_FIX_ORDER_LOG()
                {
                    ACCOUNTNUMBER = newFixOrder.ACCOUNTNUMBER,
                    BROKERID = newFixOrder.BROKERID,
                    BROKERNAME = newFixOrder.BROKERNAME,
                    COMPANYID = newFixOrder.COMPANYID,
                    FIXMESSAGETYPE = newFixOrder.FIXMESSAGETYPE,
                    LASTMODDATETIME = newFixOrder.LASTMODDATETIME,
                    LASTMODUSERID = newFixOrder.LASTMODUSERID,
                    ORIGINALFIXORDERID = newFixOrder.ORIGINALFIXORDERID,
                    PARTIALFILLEDQUANTITY = newFixOrder.PARTIALFILLEDQUANTITY,
                    PARTIALFILLFIRSTFIXORDERID = newFixOrder.PARTIALFILLFIRSTFIXORDERID,
                    PRICE = newFixOrder.PRICE,
                    SESSIONID = newFixOrder.SESSIONID,
                    SHAREQUANTITY = newFixOrder.SHAREQUANTITY,
                    SIDE = newFixOrder.SIDE,
                    STATUS = newFixOrder.STATUS,
                    TICKERSYMBOL = newFixOrder.TICKERSYMBOL,
                    TIMESTAMP = DateTime.Now,
                    TRANSACTIONDATETIME = newFixOrder.TRANSACTIONDATETIME,
                    TRANSACTIONID = newFixOrder.TRANSACTIONID,
                    TRANSACTIONTYPEID = newFixOrder.TRANSACTIONTYPEID
                };
                CreateNewFixOrderLogMessage(newFixLogMsg, fixOrderId.Value);
            }
            else
            {
                existingFixOrder.STATUS = transactionEnumTranslator.TranslateFixOrderStatus(FixOrderStatus.Complete);
                existingFixOrder.BROKERSTATUS = "CANCELLED";
                existingFixOrder.STATUSMESSAGE = "Cancelled";
            }
            return CancelOrderResult.CreateSuccessResult(fixOrderId);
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
            if (order == null)
            {
                return OrderMessageProvider.OrderNotFound;
            }

            if (role != RoleEnum.Employee && role != RoleEnum.Broker_CSR)
            {
                return OrderMessageProvider.InvalidRole;
            }

            // Per Thierry/StockCross - if the Communication has been sent, but no responose (R Status) do not allow cancellations)
            if (order.EMS_FIX_ORDER?.STATUS == "S")
            {
                return OrderMessageProvider.NoFixResponse;
            }

            var partialFill = transactionEnumTranslator.TranslateOrderStatus(OrderStatus.PartialFill, useOracleCode: true);
            var pending = transactionEnumTranslator.TranslateOrderStatus(OrderStatus.Pending, useOracleCode: true);
            if (order.STATUS != partialFill && order.STATUS != pending)
            {
                return OrderMessageProvider.OrderStatusNotCancellable;
            }

            if (exchangeNextOpenDate > order.ORDEREXPIRATIONDATE)
            {
                return OrderMessageProvider.OrderExpired;
            }

            OrderActionType orderType = transactionEnumTranslator.TranslateOrderActionType(order.ACTION, useOracleCode: true);
            if (orderType != OrderActionType.GoodTillCancelled &&
                orderType != OrderActionType.Market &&
                orderType != OrderActionType.DayLimit)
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
                .Any(c => c.LIMITORDERCHANGETYPEID == (int)LimitOrderChangeType.LimitOrderPriceChange)
                ?? false;

            return new BrokerOrderSetup()
            {
                CompanyBrokerId = companyBroker.COMPANYBROKERID,
                GtcOrderEnabled = "Y".Equals(companyBroker.GTCLIMITORDERSUPPORTEDFLAG, StringComparison.InvariantCultureIgnoreCase),
                LimitOrderEnabled = "Y".Equals(companyBroker.DAYLIMITORDERSUPPORTEDFLAG, StringComparison.InvariantCultureIgnoreCase),
                TickSizeEnabled = "Y".Equals(companyBroker.SUPPORTMINPRICEINCREMENTFLAG, StringComparison.InvariantCultureIgnoreCase),
                UserDollarForMaxAmount = "D".Equals(companyBroker.SHAREORDOLLARAMOUNTCODE, StringComparison.InvariantCultureIgnoreCase),
                SupressFixMessage = "Y".Equals(companyBroker.STOPFIXEXPIRELIMITCANCELORDMSG, StringComparison.InvariantCultureIgnoreCase),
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

        public virtual bool BrokerHasFixSession(decimal? fixBrokerId)
        {
            if (!fixBrokerId.HasValue) { return false; }

            return dbContext.EMS_FIX_BROKER_SESSIONS
                .Any(x => x.BROKERID == fixBrokerId.Value && x.SESSIONID != null);
        }

        public virtual EMS_ORDER GetOrderByIdForEquityHolder(decimal orderId, decimal companyId, decimal equityHolderId)
        {
            return dbContext.EMS_ORDERS
                .Include(o => o.EMS_FIX_ORDER)
                .FirstOrDefault(o =>
                    o.ORDERID == orderId &&
                    o.COMPANYID == companyId &&
                    o.EQUITYHOLDERID == equityHolderId);
        }

        public virtual DateTime GetNextExchangeOpenDateTime(StockExchange stockExchange)
        {
            DateTime nextOpenDateTime = dbContext.Database.SqlQuery<DateTime>(
                @"select pkg_ems_stock_exchange.NEXT_EXCHANGE_OPEN_DATETIME_PT(:ExchangeID) from dual",
                new OracleParameter(":ExchangeId", stockExchange.ToString()))
                .FirstOrDefault();
            return nextOpenDateTime;
        }

        public virtual decimal CreateNewFixOrder(EMS_FIX_ORDER newFixOrder)
        {
            var newId = dbContext.Database.SqlQuery<decimal>(
                @"select seq_ems_fix_order.nextval from dual")
                .FirstOrDefault();
            newFixOrder.FIXORDERID = newId;
            dbContext.EMS_FIX_ORDERS.Add(newFixOrder);
            return newId;
        }

        public virtual void CreateNewFixOrderLogMessage(EMS_FIX_ORDER_LOG newFixLogMsg, decimal fixOrderId)
        {
            newFixLogMsg.FIXORDERID = fixOrderId;
            // magic alert, proper sequence number gets set by the before trigger T_BU_EMS_FIX_ORDER
            newFixLogMsg.SEQUENCENUMBER = 1;
            dbContext.EMS_FIX_ORDER_LOG.Add(newFixLogMsg);
        }
        #endregion
    }
}
