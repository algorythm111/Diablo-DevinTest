using System;
using System.Collections.Generic;
using System.Linq;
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
using EM.Utilities.Extensions;

namespace EM.Entities.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        public OrderRepository(IOracleContext dbCtx, IFIXService fixSvc,
            TransactionEnumTranslator trxEnumTranslator, ExerciseEnumTranslator exerEnumTranslator)
        {
            fixService = fixSvc;
            dbContext = dbCtx;
            transactionEnumTranslator = trxEnumTranslator;
            exerciseEnumTranslator = exerEnumTranslator;
        }

        #region Business Service layer
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IFIXService fixService;

        public CancelOrderResult CancelOrder(
            decimal orderId, decimal companyId, decimal equityHolderId, RoleEnum role, ExerciseCancellationReason reason)
        {
            Order order = GetOrderByIdForEquityHolder(orderId, companyId, equityHolderId);
            if (order == null)
            {
                Log.Warn($"Cannot cancel the order. Order id {orderId} for eqid {equityHolderId} compid {companyId} not found.");
                return CancelOrderResult.CreateErrorResult(
                    OrderServiceConstProvider.SystemCancelUserId, OrderServiceConstProvider.OrderNotFound);
            }

            // check if order can be cancelled if triggered by the participant
            if (reason == ExerciseCancellationReason.UserCancelledOrder)
            {
                DateTime exchangeNextOpenDate = GetNextExchangeOpenDateTime(StockExchange.NYSE);
                string cancellationValidationMessage = CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);
                if (!string.IsNullOrEmpty(cancellationValidationMessage))
                {
                    Log.Warn($"Cannot cancel the order. Order id {orderId} for eqid {equityHolderId} reason: {cancellationValidationMessage}.");
                    return CancelOrderResult.CreateErrorResult(
                        OrderServiceConstProvider.SystemCancelUserId, OrderServiceConstProvider.OrderCannotBeCanceled);
                }
            }

            // Cancel both ems order and fix order together
            order.CANCELLATIONREASON = reason;
            order.LASTMODDATETIME = DateTime.Now;
            order.LASTMODUSERID = OrderServiceConstProvider.SystemCancelUserId;
            order.STATUS = OrderStatus.Cancelled;
            if (order.FIXORDER == null)
            {
                UpdateOrderFromModel(order);
                return CancelOrderResult.CreateSuccessResult(OrderServiceConstProvider.SystemCancelUserId);
            }

            var brokerSetup = GetBrokerSetupForOrders(
                order.COMPANYID,
                order.BROKERID.GetValueOrDefault());
            //FIX messages are not sent if...
            //   Canceled reason is the order has expired
            //   AND "STOPFIXEXPIRELIMITCANCELORDMSG" is 'Y' (default in 'N')
            var suppressFixMessage = (brokerSetup?.SupressFixMessage ?? false) &&
                reason == ExerciseCancellationReason.OrderExpired;
            var cancelFixResult = CancelFixOrder(order.FIXORDER, suppressFixMessage);
            if (cancelFixResult.Success)
            {
                if (cancelFixResult.FixOrderId.HasValue && reason != ExerciseCancellationReason.OrderExpired)
                {
                    //Pending cancels only occur if a fix message was sent AND the cancel reason is NOT expired
                    order.STATUS = OrderStatus.PendingCancellation;
                }
            }
            else
            {
                order.CANCELLATIONREASON = ExerciseCancellationReason.SystemError;
                order.STATUS = OrderStatus.ErroredOut;
                order.STATUSMESSAGE = string.Join(", ", cancelFixResult.Errors);
            }
            UpdateOrderFromModel(order);

            return CancelOrderResult.CreateSuccessResult(
                cancelFixResult.ActingUserId, cancelFixResult.FixOrderId);
        }

        public ChangeLimitOrderResult ChangeLimitOrder(
            string webserviceHost, string SUID, decimal orderId, decimal companyId, decimal equityHolderId, RoleEnum role, decimal newLimitPrice)
        {
            Order order = GetOrderByIdForEquityHolder(orderId, companyId, equityHolderId);
            if (order == null)
            {
                Log.Warn($"Cannot change limit price on the order. Order id {orderId} for eqid {equityHolderId} compid {companyId} not found.");
                return ChangeLimitOrderResult.CreateErrorResult(OrderServiceConstProvider.OrderNotFound);
            }

            // check if order limit price can be updated
            var brokerSetup = GetBrokerSetupForOrders(
                order.COMPANYID,
                order.BROKERID.GetValueOrDefault());
            DateTime exchangeNextOpenDate = GetNextExchangeOpenDateTime(StockExchange.NYSE);
            string limitChangeValidationError = CheckIfLimitPriceCanBeChanged(order, brokerSetup, exchangeNextOpenDate, role);
            if (!string.IsNullOrEmpty(limitChangeValidationError))
            {
                Log.Warn($"Cannot change limit price on the order. Order id {orderId} for eqid {equityHolderId} reason: {limitChangeValidationError}.");
                return ChangeLimitOrderResult.CreateErrorResult(OrderServiceConstProvider.LimitPriceChangeNotAllowed);
            }

            // validate limit price
            string newLimitPriceValidationError = GetLimitPriceValidation(order, brokerSetup, newLimitPrice);
            if (!string.IsNullOrEmpty(newLimitPriceValidationError))
            {
                Log.Warn($"Cannot change limit price on the order. Order id {orderId} for eqid {equityHolderId} reason: {newLimitPriceValidationError}.");
                return ChangeLimitOrderResult.CreateErrorResult(OrderServiceConstProvider.InvalidNewLimitPriceRequested);
            }

            // try to change limit price on the fix order
            DateTime limitOrderExpirationDate = DateTime.Now
                .AddMonths(brokerSetup.MonthsUntilOrderExpire)
                .AddDays(brokerSetup.DaysUntilOrderExpire);
            (int fixOrderId, string fixError, FIXEngineReturnCode returnCode) = fixService.CancelReplaceOrder(
                webserviceHost,
                SUID,
                order.FIXORDER.FIXORDERID,
                order.FIXORDER.BROKERID.GetValueOrDefault(),
                order.FIXORDER.ACCOUNTNUMBER,
                order.FIXORDER.TICKERSYMBOL,
                order.FIXORDER.SHAREQUANTITY,
                newLimitPrice,
                limitOrderExpirationDate);
            if (!string.IsNullOrEmpty(fixError))
            {
                Log.Warn($"Cannot change limit price on the order. Order id {orderId} for eqid {equityHolderId} encountered FIX error: {fixError}.");
                var errRes = ChangeLimitOrderResult.CreateErrorResult(OrderServiceConstProvider.LimitPriceChangeFixError);
                errRes.FixErrorMessage = fixError;
                errRes.FixErrorCode = returnCode.ToString();
                return errRes;
            }

            // update order state if fix was successful
            order.REQUESTEDLIMITPRICE = newLimitPrice;
            UpdateOrderFromModel(order);

            return ChangeLimitOrderResult.CreateSuccessResult();
        }
        #endregion

        #region Internal implementation of business methods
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
        public virtual string CheckIfOrderCanBeCancelled(Order order, DateTime exchangeNextOpenDate, RoleEnum role)
        {
            if (order == null)
            {
                return OrderServiceConstProvider.OrderNotFound;
            }

            if (role != RoleEnum.Employee && role != RoleEnum.Broker_CSR)
            {
                return OrderServiceConstProvider.InvalidRole;
            }

            // Per Thierry/StockCross - if the Communication has been sent, but no responose (R Status) do not allow cancellations
            if (order.FIXORDER?.STATUS == FixOrderStatus.Submitted)
            {
                return OrderServiceConstProvider.NoFixResponse;
            }

            if (order.STATUS != OrderStatus.PartialFill && order.STATUS != OrderStatus.Pending)
            {
                return OrderServiceConstProvider.OrderStatusNotCancellable;
            }

            if (exchangeNextOpenDate > order.ORDEREXPIRATIONDATE)
            {
                return OrderServiceConstProvider.OrderExpired;
            }

            if (order.ACTION != OrderActionType.GoodTillCancelled &&
                order.ACTION != OrderActionType.Market &&
                order.ACTION != OrderActionType.DayLimit)
            {
                return OrderServiceConstProvider.InvalidOrderType;
            }

            return null;
        }

        public virtual string GetLimitPriceValidation(Order order, CompanyBroker brokerSetup, decimal newLimitPrice)
        {
            if (newLimitPrice <= 0 || newLimitPrice == order.REQUESTEDLIMITPRICE)
            {
                return OrderServiceConstProvider.InvalidNewLimitPriceRequested;
            }

            bool checkForPriceIncrement = brokerSetup?.TickSizeEnabled ?? false;
            if (checkForPriceIncrement && 
                brokerSetup.TickSize > 0 &&
                newLimitPrice % brokerSetup.TickSize.GetValueOrDefault() > 0)
            {
                return OrderServiceConstProvider.NewLimitPriceTickSizeError;
            }

            return null;
        }

        public virtual string CheckIfLimitPriceCanBeChanged(Order order, CompanyBroker brokerSetup, DateTime exchangeNextOpenDate, RoleEnum role)
        {
            if (order == null)
            {
                return OrderServiceConstProvider.OrderNotFound;
            }

            if (role != RoleEnum.Employee && role != RoleEnum.Broker_CSR)
            {
                return OrderServiceConstProvider.InvalidRole;
            }

            if (order.FIXORDER == null)
            {
                return OrderServiceConstProvider.FIXOrderNotFound;
            }

            var brokerSetupAllowsLimitChange = brokerSetup?.CanChangeLimitOrder ?? false;
            if (!brokerSetupAllowsLimitChange)
            {
                return OrderServiceConstProvider.LimitPriceChangeNotAllowed;
            }

            // Per Thierry/StockCross - if the Communication has been sent, but no responose (R Status) do not allow limit changes
            if (order.FIXORDER?.STATUS == FixOrderStatus.Submitted)
            {
                return OrderServiceConstProvider.NoFixResponse;
            }

            if (order.STATUS != OrderStatus.PartialFill && order.STATUS != OrderStatus.Pending)
            {
                return OrderServiceConstProvider.OrderStatusLimitPriceChangeNotAllowed;
            }

            if (exchangeNextOpenDate > order.ORDEREXPIRATIONDATE)
            {
                return OrderServiceConstProvider.OrderExpired;
            }

            if (order.ACTION != OrderActionType.GoodTillCancelled &&
                order.ACTION != OrderActionType.Market &&
                order.ACTION != OrderActionType.DayLimit)
            {
                return OrderServiceConstProvider.InvalidOrderType;
            }

            return null;
        }

        public virtual CancelOrderResult CancelFixOrder(FixOrder existingFixOrder, bool suppressFixMessage)
        {
            var messages = new List<string>();
            if (existingFixOrder == null)
            {
                throw new ArgumentNullException(nameof(existingFixOrder));
            }
            bool successful = true;
            if (existingFixOrder.FIXMESSAGETYPE == FixMessageType.OrderCancel)
            {
                successful = false;
                messages.Add($"Cancellation of FIX order message type {existingFixOrder.FIXMESSAGETYPE} ({nameof(FixMessageType.OrderCancel)}) prohibited.");
            }
            if (existingFixOrder.STATUS == FixOrderStatus.Complete)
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
                return CancelOrderResult.CreateErrorResult(
                    OrderServiceConstProvider.SystemCancelUserId, messages.ToArray());
            }

            decimal? fixOrderId = null;
            if (existingFixOrder.STATUS != FixOrderStatus.Pending && !suppressFixMessage)
            {
                var newFixOrder = new FixOrder()
                {
                    ACCOUNTNUMBER = existingFixOrder.ACCOUNTNUMBER,
                    BROKERID = existingFixOrder.BROKERID,
                    BROKERNAME = existingFixOrder.BROKERNAME,
                    COMPANYID = existingFixOrder.COMPANYID,
                    FIXMESSAGETYPE = FixMessageType.OrderCancel,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = OrderServiceConstProvider.SystemCancelUserId,
                    ORDERID = existingFixOrder.ORDERID,
                    ORIGINALFIXORDERID = existingFixOrder.FIXORDERID,
                    PARTIALFILLEDQUANTITY = 0,
                    PARTIALFILLFIRSTFIXORDERID = existingFixOrder.FIXORDERID,
                    PRICE = existingFixOrder.PRICE,
                    SESSIONID = existingFixOrder.SESSIONID,
                    SHAREQUANTITY = existingFixOrder.SHAREQUANTITY,
                    SIDE = FixSide.Sell,
                    STATUS = FixOrderStatus.Pending,
                    TICKERSYMBOL = existingFixOrder.TICKERSYMBOL,
                    TRANSACTIONDATETIME = DateTime.Now,
                    TRANSACTIONID = existingFixOrder.TRANSACTIONID,
                    TRANSACTIONTYPEID = existingFixOrder.TRANSACTIONTYPEID
                };
                fixOrderId = CreateNewFixOrder(newFixOrder);

                var newFixLogMsg = new FixOrderLog()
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
                existingFixOrder.STATUS = FixOrderStatus.Complete;
                existingFixOrder.BROKERSTATUS = "CANCELLED";
                existingFixOrder.STATUSMESSAGE = "Cancelled";
                UpdateFixOrderFromModel(existingFixOrder);
            }
            return CancelOrderResult.CreateSuccessResult(
                OrderServiceConstProvider.SystemCancelUserId, fixOrderId);
        }
        #endregion

        #region data access - infrastructure layer
        private readonly IOracleContext dbContext;
        private readonly TransactionEnumTranslator transactionEnumTranslator;
        private readonly ExerciseEnumTranslator exerciseEnumTranslator;

        public virtual Order GetOrderByIdForEquityHolder(decimal orderId, decimal companyId, decimal equityHolderId)
        {
            var entity = dbContext.EMS_ORDERS
                .Include(o => o.EMS_FIX_ORDER)
                .Where(o => o.ORDERID == orderId && o.COMPANYID == companyId && o.EQUITYHOLDERID == equityHolderId)
                .FirstOrDefault();

            if (entity == null)
            {
                return null;
            }

            var orderModel = MapOrderModel(entity);
            orderModel.FIXORDER = MapFixOrderModel(entity.EMS_FIX_ORDER);

            return orderModel;
        }

        #region Map EF entities to Business Objects
        public virtual Order MapOrderModel(EMS_ORDER entity)
        {
            if (entity == null) { return null; }

            return new Order()
            {
                ORDERID = entity.ORDERID,

                ACTION = transactionEnumTranslator.TranslateOrderActionType(entity.ACTION, true),
                BROKERID = entity.BROKERID,
                CANCELLATIONREASON = entity.CANCELLATIONREASONID.HasValue ?
                    exerciseEnumTranslator.TranslateExerciseCancellationReason(
                        entity.CANCELLATIONREASONID.GetValueOrDefault().ToInt()) :
                    (ExerciseCancellationReason?)null,
                COMPANYID = entity.COMPANYID,
                LASTMODDATETIME = entity.LASTMODDATETIME,
                LASTMODUSERID = entity.LASTMODUSERID,
                ORDEREXPIRATIONDATE = entity.ORDEREXPIRATIONDATE,
                STATUS = transactionEnumTranslator.TranslateOrderStatus(entity.STATUS, true),
                STATUSMESSAGE = entity.STATUSMESSAGE,
                REQUESTEDLIMITPRICE = entity.REQUESTEDLIMITPRICE
            };
        }

        public virtual FixOrder MapFixOrderModel(EMS_FIX_ORDER entity)
        {
            if (entity == null) { return null; }

            return new FixOrder()
            {
                ORDERID = entity.ORDERID,
                FIXORDERID = entity.FIXORDERID,

                ACCOUNTNUMBER = entity.ACCOUNTNUMBER,
                BROKERID = entity.BROKERID,
                BROKERNAME = entity.BROKERNAME,
                COMPANYID = entity.COMPANYID,
                FIXMESSAGETYPE = transactionEnumTranslator.TranslateFixMessageType(entity.FIXMESSAGETYPE),
                LASTMODDATETIME = entity.LASTMODDATETIME,
                LASTMODUSERID = entity.LASTMODUSERID,
                ORIGINALFIXORDERID = entity.ORIGINALFIXORDERID,
                PARTIALFILLEDQUANTITY = entity.PARTIALFILLEDQUANTITY,
                PARTIALFILLFIRSTFIXORDERID = entity.PARTIALFILLFIRSTFIXORDERID,
                PRICE = entity.PRICE,
                SESSIONID = entity.SESSIONID,
                SHAREQUANTITY = entity.SHAREQUANTITY,
                SIDE = transactionEnumTranslator.TranslateFixSide(entity.SIDE),
                STATUS = transactionEnumTranslator.TranslateFixOrderStatus(entity.STATUS),
                TICKERSYMBOL = entity.TICKERSYMBOL,
                TRANSACTIONDATETIME = entity.TRANSACTIONDATETIME,
                TRANSACTIONID = entity.TRANSACTIONID,
                TRANSACTIONTYPEID = entity.TRANSACTIONTYPEID
            };
        }

        public virtual CompanyBroker MapCompanyBrokerModel(EMS_COMPANY_BROKER entity)
        {
            if (entity == null) { return null; }

            bool canChangeLimitOrder = entity.EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD?
                .Any(c => c.LIMITORDERCHANGETYPEID == (int)LimitOrderChangeType.LimitOrderPriceChange)
                ?? false;

            return new CompanyBroker()
            {
                CompanyBrokerId = entity.COMPANYBROKERID,
                GtcOrderEnabled = "Y".Equals(entity.GTCLIMITORDERSUPPORTEDFLAG, StringComparison.InvariantCultureIgnoreCase),
                LimitOrderEnabled = "Y".Equals(entity.DAYLIMITORDERSUPPORTEDFLAG, StringComparison.InvariantCultureIgnoreCase),
                TickSizeEnabled = "Y".Equals(entity.SUPPORTMINPRICEINCREMENTFLAG, StringComparison.InvariantCultureIgnoreCase),
                UserDollarForMaxAmount = "D".Equals(entity.SHAREORDOLLARAMOUNTCODE, StringComparison.InvariantCultureIgnoreCase),
                SupressFixMessage = "Y".Equals(entity.STOPFIXEXPIRELIMITCANCELORDMSG, StringComparison.InvariantCultureIgnoreCase),
                MaxTransactionAmount = entity.MAXVALUEFIXTRANSACTION,
                TickSize = entity.MINPRICEINCREMENT,
                TickSizeError = entity.MINPRICEINCREMENTERRORMSG,
                CanChangeLimitOrder = canChangeLimitOrder,
                MonthsUntilOrderExpire = entity.GTCMONTHSUNTILEXPIRE.ToInt(),
                DaysUntilOrderExpire = entity.GTCDAYSUNTILEXPIRE.ToInt()
            };
        }
        #endregion

        #region Map Business Models to EF entities
        public virtual EMS_FIX_ORDER MapFixOrderModelToEntity(FixOrder model)
        {
            if (model == null) { return null; }

            return new EMS_FIX_ORDER()
            {
                ACCOUNTNUMBER = model.ACCOUNTNUMBER,
                BROKERID = model.BROKERID,
                BROKERNAME = model.BROKERNAME,
                COMPANYID = model.COMPANYID,
                FIXMESSAGETYPE = transactionEnumTranslator.TranslateFixMessageType(model.FIXMESSAGETYPE),
                LASTMODDATETIME = model.LASTMODDATETIME,
                LASTMODUSERID = model.LASTMODUSERID,
                ORDERID = model.ORDERID,
                ORIGINALFIXORDERID = model.ORIGINALFIXORDERID,
                PARTIALFILLEDQUANTITY = model.PARTIALFILLEDQUANTITY,
                PARTIALFILLFIRSTFIXORDERID = model.PARTIALFILLFIRSTFIXORDERID,
                PRICE = model.PRICE,
                SESSIONID = model.SESSIONID,
                SHAREQUANTITY = model.SHAREQUANTITY,
                SIDE = transactionEnumTranslator.TranslateFixSide(model.SIDE),
                STATUS = transactionEnumTranslator.TranslateFixOrderStatus(model.STATUS),
                TICKERSYMBOL = model.TICKERSYMBOL,
                TRANSACTIONDATETIME = model.TRANSACTIONDATETIME,
                TRANSACTIONID = model.TRANSACTIONID,
                TRANSACTIONTYPEID = model.TRANSACTIONTYPEID
            };
        }

        public virtual EMS_FIX_ORDER_LOG MapFixOrderModelToEntity(FixOrderLog model)
        {
            if (model == null) { return null; }

            return new EMS_FIX_ORDER_LOG()
            {
                ACCOUNTNUMBER = model.ACCOUNTNUMBER,
                BROKERID = model.BROKERID,
                BROKERNAME = model.BROKERNAME,
                COMPANYID = model.COMPANYID,
                FIXMESSAGETYPE = transactionEnumTranslator.TranslateFixMessageType(model.FIXMESSAGETYPE),
                LASTMODDATETIME = model.LASTMODDATETIME,
                LASTMODUSERID = model.LASTMODUSERID.GetValueOrDefault(),
                ORIGINALFIXORDERID = model.ORIGINALFIXORDERID,
                PARTIALFILLEDQUANTITY = model.PARTIALFILLEDQUANTITY,
                PARTIALFILLFIRSTFIXORDERID = model.PARTIALFILLFIRSTFIXORDERID,
                PRICE = model.PRICE,
                SESSIONID = model.SESSIONID,
                SHAREQUANTITY = model.SHAREQUANTITY,
                SIDE = transactionEnumTranslator.TranslateFixSide(model.SIDE),
                STATUS = transactionEnumTranslator.TranslateFixOrderStatus(model.STATUS),
                TICKERSYMBOL = model.TICKERSYMBOL,
                TIMESTAMP = model.TIMESTAMP,
                TRANSACTIONDATETIME = model.TRANSACTIONDATETIME,
                TRANSACTIONID = model.TRANSACTIONID,
                TRANSACTIONTYPEID = model.TRANSACTIONTYPEID
            };
        }
        #endregion

        public virtual void UpdateOrderFromModel(Order model)
        {
            EMS_ORDER entity = dbContext.EMS_ORDERS
                .Find(model.ORDERID);

            entity.ACTION = transactionEnumTranslator.TranslateOrderActionType(model.ACTION, true);
            entity.BROKERID = model.BROKERID;
            entity.CANCELLATIONREASONID = model.CANCELLATIONREASON.HasValue ?
                exerciseEnumTranslator.TranslateExerciseCancellationReason(
                    model.CANCELLATIONREASON.GetValueOrDefault()) :
                (decimal?)null;
            entity.COMPANYID = model.COMPANYID;
            entity.LASTMODDATETIME = model.LASTMODDATETIME;
            entity.LASTMODUSERID = model.LASTMODUSERID;
            entity.ORDEREXPIRATIONDATE = model.ORDEREXPIRATIONDATE;
            entity.STATUS = transactionEnumTranslator.TranslateOrderStatus(model.STATUS, true);
            entity.STATUSMESSAGE = model.STATUSMESSAGE;
            entity.REQUESTEDLIMITPRICE = model.REQUESTEDLIMITPRICE;
        }

        public virtual void UpdateFixOrderFromModel(FixOrder model)
        {
            EMS_FIX_ORDER entity = dbContext.EMS_FIX_ORDERS
                .Find(model.FIXORDERID);

            entity.ACCOUNTNUMBER = model.ACCOUNTNUMBER;
            entity.BROKERID = model.BROKERID;
            entity.BROKERNAME = model.BROKERNAME;
            entity.COMPANYID = model.COMPANYID;
            entity.FIXMESSAGETYPE = transactionEnumTranslator.TranslateFixMessageType(model.FIXMESSAGETYPE);
            entity.LASTMODDATETIME = model.LASTMODDATETIME;
            entity.LASTMODUSERID = model.LASTMODUSERID;
            entity.ORIGINALFIXORDERID = model.ORIGINALFIXORDERID;
            entity.PARTIALFILLEDQUANTITY = model.PARTIALFILLEDQUANTITY;
            entity.PARTIALFILLFIRSTFIXORDERID = model.PARTIALFILLFIRSTFIXORDERID;
            entity.PRICE = model.PRICE;
            entity.SESSIONID = model.SESSIONID;
            entity.SHAREQUANTITY = model.SHAREQUANTITY;
            entity.SIDE = transactionEnumTranslator.TranslateFixSide(model.SIDE);
            entity.STATUS = transactionEnumTranslator.TranslateFixOrderStatus(model.STATUS);
            entity.TICKERSYMBOL = model.TICKERSYMBOL;
            entity.TRANSACTIONDATETIME = model.TRANSACTIONDATETIME;
            entity.TRANSACTIONID = model.TRANSACTIONID;
            entity.TRANSACTIONTYPEID = model.TRANSACTIONTYPEID;
        }

        public virtual CompanyBroker GetBrokerSetupForOrders(decimal companyId, decimal brokerId)
        {
            EMS_COMPANY_BROKER companyBroker =  dbContext.EMS_COMPANY_BROKERS.AsNoTracking()
                .Include(cb => cb.EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD)
                .FirstOrDefault(cb => cb.COMPANYID == companyId && cb.BROKERID == brokerId);

            return MapCompanyBrokerModel(companyBroker);
        }

        public virtual bool BrokerHasFixSession(decimal? fixBrokerId)
        {
            if (!fixBrokerId.HasValue) { return false; }

            return dbContext.EMS_FIX_BROKER_SESSIONS
                .Any(x => x.BROKERID == fixBrokerId.Value && x.SESSIONID != null);
        }

        public virtual DateTime GetNextExchangeOpenDateTime(StockExchange stockExchange)
        {
            DateTime nextOpenDateTime = dbContext.Database.SqlQuery<DateTime>(
                @"select pkg_ems_stock_exchange.NEXT_EXCHANGE_OPEN_DATETIME_PT(:ExchangeID) from dual",
                new OracleParameter(":ExchangeId", stockExchange.ToString()))
                .FirstOrDefault();
            return nextOpenDateTime;
        }

        public virtual decimal CreateNewFixOrder(FixOrder fixOrderModel)
        {
            var entity = MapFixOrderModelToEntity(fixOrderModel);
            var newId = dbContext.Database.SqlQuery<decimal>(
                @"select seq_ems_fix_order.nextval from dual")
                .FirstOrDefault();
            entity.FIXORDERID = newId;
            fixOrderModel.FIXORDERID = newId;
            dbContext.EMS_FIX_ORDERS.Add(entity);
            return newId;
        }

        public virtual void CreateNewFixOrderLogMessage(FixOrderLog newFixLog, decimal fixOrderId)
        {
            EMS_FIX_ORDER_LOG entity = MapFixOrderModelToEntity(newFixLog);

            entity.FIXORDERID = fixOrderId;
            newFixLog.FIXORDERID = fixOrderId;
            // magic alert, proper sequence number gets set by the before trigger T_BU_EMS_FIX_ORDER
            entity.SEQUENCENUMBER = 1;
            newFixLog.SEQUENCENUMBER = 1;
            dbContext.EMS_FIX_ORDER_LOG.Add(entity);
        }
        #endregion
    }
}
