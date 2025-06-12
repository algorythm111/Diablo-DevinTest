using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using EM.Entities.Repositories;
using NSubstitute;
using EM.BusinessLogic.Orders;
using EM.Entities.Brokers;
using EM.BusinessLogic.Orders.Enums;
using EM.Entities.Exercises;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Orders;
using EM.Entities.Helpers;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.FIXServiceReference;

namespace EM.Tests.RepositoryTests
{
    public class OrderRepositoryTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetValidBrokerSetupForOrders()
        {
            // arrange
            decimal maxFixValue = 100000;
            decimal tickSize = 0.05m;
            string tickSizeErr = "TickSizeError";
            decimal companyBrokerId = 1;
            var entity = new EMS_COMPANY_BROKER()
            {
                COMPANYBROKERID = companyBrokerId,
                GTCLIMITORDERSUPPORTEDFLAG = "Y",
                DAYLIMITORDERSUPPORTEDFLAG = "Y",
                SUPPORTMINPRICEINCREMENTFLAG = "Y",
                SHAREORDOLLARAMOUNTCODE = "D",
                STOPFIXEXPIRELIMITCANCELORDMSG = "Y",
                MAXVALUEFIXTRANSACTION = maxFixValue,
                MINPRICEINCREMENT = tickSize,
                MINPRICEINCREMENTERRORMSG = tickSizeErr,
                EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD = new List<EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD>
                {
                    new EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD
                    {
                        LIMITORDERCHANGETYPEID = (int)LimitOrderChangeType.LimitOrderPriceChange,
                        COMPANYBROKERID = companyBrokerId
                    }
                }
            };

            // act
            var uut = new OrderRepository(
                null, null, new TransactionEnumTranslator(), new ExerciseEnumTranslator());
            // substitute db access
            var result = uut.MapCompanyBrokerModel(entity);

            // assert
            Assert.NotNull(result);
            Assert.True(result.GtcOrderEnabled);
            Assert.True(result.LimitOrderEnabled);
            Assert.True(result.TickSizeEnabled);
            Assert.True(result.UserDollarForMaxAmount);
            Assert.True(result.CanChangeLimitOrder);
            Assert.True(result.SupressFixMessage);
            Assert.Equal(maxFixValue, result.MaxTransactionAmount);
            Assert.Equal(tickSize, result.TickSize);
            Assert.Equal(tickSizeErr, result.TickSizeError);
            Assert.Equal(companyBrokerId, result.CompanyBrokerId);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetBrokerSetupForOrdersWithoutLimitOrderChange()
        {
            // arrange
            decimal companyBrokerId = 1;
            var entity = new EMS_COMPANY_BROKER()
            {
                COMPANYBROKERID = companyBrokerId,
                EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD = null
            };

            // act
            var uut = new OrderRepository(
                null, null, new TransactionEnumTranslator(), new ExerciseEnumTranslator());
            // substitute db access
            var result = uut.MapCompanyBrokerModel(entity);

            // assert
            Assert.NotNull(result);
            Assert.False(result.CanChangeLimitOrder);
            Assert.Equal(companyBrokerId, result.CompanyBrokerId);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetInvalidBrokerSetupForOrders()
        {
            // arrange
            EMS_COMPANY_BROKER entity = null;

            // act
            var uut = new OrderRepository(
                null, null, new TransactionEnumTranslator(), new ExerciseEnumTranslator());
            // substitute db access
            var result = uut.MapCompanyBrokerModel(entity);

            // assert
            Assert.Null(result);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(OrderActionType.Market, OrderStatus.Pending, RoleEnum.Employee)]
        [InlineData(OrderActionType.DayLimit, OrderStatus.Pending, RoleEnum.Employee)]
        [InlineData(OrderActionType.GoodTillCancelled, OrderStatus.Pending, RoleEnum.Employee)]
        [InlineData(OrderActionType.Market, OrderStatus.PartialFill, RoleEnum.Employee)]
        [InlineData(OrderActionType.DayLimit, OrderStatus.PartialFill, RoleEnum.Employee)]
        [InlineData(OrderActionType.GoodTillCancelled, OrderStatus.PartialFill, RoleEnum.Employee)]
        [InlineData(OrderActionType.Market, OrderStatus.Pending, RoleEnum.Broker_CSR)]
        [InlineData(OrderActionType.DayLimit, OrderStatus.Pending, RoleEnum.Broker_CSR)]
        [InlineData(OrderActionType.GoodTillCancelled, OrderStatus.Pending, RoleEnum.Broker_CSR)]
        [InlineData(OrderActionType.Market, OrderStatus.PartialFill, RoleEnum.Broker_CSR)]
        [InlineData(OrderActionType.DayLimit, OrderStatus.PartialFill, RoleEnum.Broker_CSR)]
        [InlineData(OrderActionType.GoodTillCancelled, OrderStatus.PartialFill, RoleEnum.Broker_CSR)]
        public void CheckIfOrderCanBeCancelled(OrderActionType orderActionType, OrderStatus orderStatus, RoleEnum role)
        {
            // arrange
            var enumTrans = new TransactionEnumTranslator();
            var order = new Order()
            {
                STATUS = orderStatus,
                FIXORDER = new FixOrder()
                {
                    STATUS = FixOrderStatus.Pending
                },
                ACTION = orderActionType,
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);

            // act
            var uut = new OrderRepository(null, null, enumTrans, null);
            string result = uut.CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);

            // assert
            Assert.Null(result);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(true, true, null)]      // expired but also expiring today
        [InlineData(false, true, null)]     // not expired but also expiring today
        [InlineData(false, false, null)]    // not expired and not expiring today
        [InlineData(true, false, OrderServiceConstProvider.OrderExpired)]   // expired in the past
        public void CheckIfOrderCanBeCancelled_ExpireToday(bool hasExpired, bool expiringToday, string expectedError)
        {
            // arrange
            var enumTrans = new TransactionEnumTranslator();
            int expiringOffset = expiringToday ? 0 : 1;
            int hasExpiredOffset = hasExpired ? 2 : 0;
            var order = new Order()
            {
                STATUS = OrderStatus.Pending,
                FIXORDER = new FixOrder()
                {
                    STATUS = FixOrderStatus.Pending
                },
                ACTION = OrderActionType.Market,
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(expiringOffset)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(hasExpiredOffset);

            // act
            var uut = new OrderRepository(null, null, enumTrans, null);
            string result = uut.CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, RoleEnum.Employee);

            // assert
            Assert.Equal(expectedError, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CheckIfOrderCanBeCancelled_OrderNotFound()
        {
            // arrange
            Order order = null;
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            RoleEnum role = RoleEnum.Employee;

            // act
            var uut = new OrderRepository(null, null, new TransactionEnumTranslator(), null);
            string result = uut.CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);

            // assert
            Assert.Equal(OrderServiceConstProvider.OrderNotFound, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CheckIfOrderCanBeCancelled_InvalidRole()
        {
            // arrange
            var order = new Order()
            {
                STATUS = OrderStatus.PartialFill,
                FIXORDER = new FixOrder()
                {
                    STATUS = FixOrderStatus.Pending
                },
                ACTION = OrderActionType.GoodTillCancelled,
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            RoleEnum role = RoleEnum.Stock_Option_Admin;

            // act
            var uut = new OrderRepository(null, null, new TransactionEnumTranslator(), null);
            string result = uut.CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);

            // assert
            Assert.Equal(OrderServiceConstProvider.InvalidRole, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CheckIfOrderCanBeCancelled_NoFixResponse()
        {
            // arrange
            var order = new Order()
            {
                FIXORDER = new FixOrder()
                {
                    STATUS = FixOrderStatus.Submitted
                },
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            RoleEnum role = RoleEnum.Employee;

            // act
            var uut = new OrderRepository(null, null, new TransactionEnumTranslator(), null);
            string result = uut.CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);

            // assert
            Assert.Equal(OrderServiceConstProvider.NoFixResponse, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CheckIfOrderCanBeCancelled_OrderStatusNotCancellable()
        {
            // arrange
            var enumTrans = new TransactionEnumTranslator();
            var order = new Order()
            {
                STATUS = OrderStatus.Filled,
                FIXORDER = new FixOrder()
                {
                    STATUS = FixOrderStatus.Complete
                },
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            RoleEnum role = RoleEnum.Employee;

            // act
            var uut = new OrderRepository(null, null, enumTrans, null);
            string result = uut.CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);

            // assert
            Assert.Equal(OrderServiceConstProvider.OrderStatusNotCancellable, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CheckIfOrderCanBeCancelled_OrderExpired()
        {
            // arrange
            var enumTrans = new TransactionEnumTranslator();
            var order = new Order()
            {
                STATUS = OrderStatus.Pending,
                FIXORDER = new FixOrder()
                {
                    STATUS = FixOrderStatus.Pending
                },
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(-10)

            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            RoleEnum role = RoleEnum.Employee;

            // act
            var uut = new OrderRepository(null, null, enumTrans, null);
            string result = uut.CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);

            // assert
            Assert.Equal(OrderServiceConstProvider.OrderExpired, result);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(OrderActionType.None)]
        [InlineData(OrderActionType.NonMarketSale)]
        public void CheckIfOrderCanBeCancelled_InvalidOrderType(OrderActionType actionType)
        {
            // arrange
            var enumTrans = new TransactionEnumTranslator();
            var order = new Order()
            {
                STATUS = OrderStatus.Pending,
                FIXORDER = new FixOrder()
                {
                    STATUS = FixOrderStatus.Pending
                },
                ACTION = actionType,
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            RoleEnum role = RoleEnum.Employee;

            // act
            var uut = new OrderRepository(null, null, enumTrans, null);
            string result = uut.CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);

            // assert
            Assert.Equal(OrderServiceConstProvider.InvalidOrderType, result);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CancelFixOrder_InvalidFIXOrder()
        {
            // arrange
            var fixOrder = new FixOrder();
            bool suppressFixMessage = false;

            // act
            var uut = Substitute.ForPartsOf<OrderRepository>(
                null, null, new TransactionEnumTranslator(), new ExerciseEnumTranslator());
            var result = uut.CancelFixOrder(fixOrder, suppressFixMessage);

            // assert
            Assert.False(result.Success);
            Assert.NotEmpty(result.Errors);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(RoleEnum.Employee)]
        [InlineData(RoleEnum.Broker_CSR)]
        public void CancelOrder_UserCancelledOrder(RoleEnum role)
        {
            // arrange
            decimal fixOrderId = -888;
            decimal orderId = 1;
            decimal companyId = 2;
            decimal eqId = 3;
            ExerciseCancellationReason reason = ExerciseCancellationReason.UserCancelledOrder;
            var order = new Order()
            {
                ORDERID = orderId,
                COMPANYID = companyId,
                STATUS = OrderStatus.Pending,
                FIXORDER = new FixOrder()
                {
                    STATUS = FixOrderStatus.Pending,
                    ORDERID = orderId
                },
                ACTION = OrderActionType.GoodTillCancelled,
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            CompanyBroker brokerSetup = new CompanyBroker()
            {
                CanChangeLimitOrder = true,
                CompanyBrokerId = 1,
                GtcOrderEnabled = true,
                LimitOrderEnabled = true,
                MaxTransactionAmount = 100000m,
                SupressFixMessage = true,
                TickSize = 0.05m,
                TickSizeEnabled = true,
                TickSizeError = "ticksizeerror",
                UserDollarForMaxAmount = true
            };
            CancelOrderResult fixCancelResult = CancelOrderResult.CreateSuccessResult(
                OrderServiceConstProvider.SystemCancelUserId, fixOrderId);

            // act
            var uut = GetMockedOrderRepository(order, exchangeNextOpenDate, brokerSetup, string.Empty, fixCancelResult);
            var result = uut.CancelOrder(orderId, companyId, eqId, role, reason);

            // assert
            Assert.True(result.Success);
            Assert.Equal(fixOrderId, result.FixOrderId);
            Assert.Equal(OrderServiceConstProvider.SystemCancelUserId, result.ActingUserId);
            uut.Received()
                .UpdateOrderFromModel(Arg.Is<Order>(o =>
                    o.CANCELLATIONREASON == reason &&
                    o.STATUS == OrderStatus.PendingCancellation &&
                    string.IsNullOrEmpty(o.STATUSMESSAGE) &&
                    o.LASTMODUSERID == OrderServiceConstProvider.SystemCancelUserId
                ));
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(RoleEnum.Employee)]
        [InlineData(RoleEnum.Broker_CSR)]
        public void CancelOrder_NoFixUserCancelledOrder(RoleEnum role)
        {
            // arrange
            decimal orderId = 1;
            decimal companyId = 2;
            decimal eqId = 3;
            ExerciseCancellationReason reason = ExerciseCancellationReason.UserCancelledOrder;
            var order = new Order()
            {
                ORDERID = orderId,
                COMPANYID = companyId,
                STATUS = OrderStatus.Pending,
                FIXORDER = null,
                ACTION = OrderActionType.GoodTillCancelled,
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            CompanyBroker brokerSetup = new CompanyBroker()
            {
                CanChangeLimitOrder = true,
                CompanyBrokerId = 1,
                GtcOrderEnabled = true,
                LimitOrderEnabled = true,
                MaxTransactionAmount = 100000m,
                SupressFixMessage = true,
                TickSize = 0.05m,
                TickSizeEnabled = true,
                TickSizeError = "ticksizeerror",
                UserDollarForMaxAmount = true
            };
            CancelOrderResult fixCancelResult = CancelOrderResult.CreateSuccessResult(
                OrderServiceConstProvider.SystemCancelUserId, 0);

            // act
            var uut = GetMockedOrderRepository(order, exchangeNextOpenDate, brokerSetup, string.Empty, fixCancelResult);
            var result = uut.CancelOrder(orderId, companyId, eqId, role, reason);

            // assert
            Assert.True(result.Success);
            Assert.Null(result.FixOrderId);
            Assert.Equal(OrderServiceConstProvider.SystemCancelUserId, result.ActingUserId);
            uut.Received()
                .UpdateOrderFromModel(Arg.Is<Order>(o =>
                    o.CANCELLATIONREASON == reason &&
                    o.STATUS == OrderStatus.Cancelled &&
                    string.IsNullOrEmpty(o.STATUSMESSAGE) &&
                    o.LASTMODUSERID == OrderServiceConstProvider.SystemCancelUserId
                ));
            uut.Received().CheckIfOrderCanBeCancelled(Arg.Is(order), Arg.Is(exchangeNextOpenDate), Arg.Is(role));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CancelOrder_InternalJobOrderExpired()
        {
            // arrange
            decimal orderId = 1;
            decimal companyId = 2;
            decimal eqId = 3;
            RoleEnum role = RoleEnum.System_Administrator;
            ExerciseCancellationReason reason = ExerciseCancellationReason.OrderExpired;
            var order = new Order()
            {
                ORDERID = orderId,
                COMPANYID = companyId,
                STATUS = OrderStatus.Pending,
                FIXORDER = new FixOrder()
                {
                    STATUS = FixOrderStatus.Pending,
                    ORDERID = orderId
                },
                ACTION = OrderActionType.GoodTillCancelled,
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            CompanyBroker brokerSetup = new CompanyBroker()
            {
                CanChangeLimitOrder = true,
                CompanyBrokerId = 1,
                GtcOrderEnabled = true,
                LimitOrderEnabled = true,
                MaxTransactionAmount = 100000m,
                SupressFixMessage = true,
                TickSize = 0.05m,
                TickSizeEnabled = true,
                TickSizeError = "ticksizeerror",
                UserDollarForMaxAmount = true
            };
            CancelOrderResult fixCancelResult = CancelOrderResult.CreateSuccessResult(
                OrderServiceConstProvider.SystemCancelUserId, 0);

            // act
            var uut = GetMockedOrderRepository(order, exchangeNextOpenDate, brokerSetup, string.Empty, fixCancelResult);
            var result = uut.CancelOrder(orderId, companyId, eqId, role, reason);

            // assert
            Assert.True(result.Success);
            Assert.NotNull(result.FixOrderId);
            Assert.Equal(OrderServiceConstProvider.SystemCancelUserId, result.ActingUserId);
            uut.Received()
                .UpdateOrderFromModel(Arg.Is<Order>(o =>
                    o.CANCELLATIONREASON == reason &&
                    o.STATUS == OrderStatus.Cancelled &&
                    string.IsNullOrEmpty(o.STATUSMESSAGE) &&
                    o.LASTMODUSERID == OrderServiceConstProvider.SystemCancelUserId
                ));
            uut.DidNotReceive().CheckIfOrderCanBeCancelled(Arg.Any<Order>(), Arg.Any<DateTime>(), Arg.Any<RoleEnum>());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CancelOrder_InternalJobOtherReason()
        {
            // arrange
            decimal orderId = 1;
            decimal companyId = 2;
            decimal eqId = 3;
            RoleEnum role = RoleEnum.System_Administrator;
            ExerciseCancellationReason reason = ExerciseCancellationReason.AdvisorCancelledOrder;
            var order = new Order()
            {
                ORDERID = orderId,
                COMPANYID = companyId,
                STATUS = OrderStatus.Pending,
                FIXORDER = new FixOrder()
                {
                    STATUS = FixOrderStatus.Pending,
                    ORDERID = orderId
                },
                ACTION = OrderActionType.GoodTillCancelled,
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            CompanyBroker brokerSetup = new CompanyBroker()
            {
                CanChangeLimitOrder = true,
                CompanyBrokerId = 1,
                GtcOrderEnabled = true,
                LimitOrderEnabled = true,
                MaxTransactionAmount = 100000m,
                SupressFixMessage = true,
                TickSize = 0.05m,
                TickSizeEnabled = true,
                TickSizeError = "ticksizeerror",
                UserDollarForMaxAmount = true
            };
            CancelOrderResult fixCancelResult = CancelOrderResult.CreateSuccessResult(
                OrderServiceConstProvider.SystemCancelUserId, 0);

            // act
            var uut = GetMockedOrderRepository(order, exchangeNextOpenDate, brokerSetup, string.Empty, fixCancelResult);
            var result = uut.CancelOrder(orderId, companyId, eqId, role, reason);

            // assert
            Assert.True(result.Success);
            Assert.NotNull(result.FixOrderId);
            Assert.Equal(OrderServiceConstProvider.SystemCancelUserId, result.ActingUserId);
            uut.Received()
                .UpdateOrderFromModel(Arg.Is<Order>(o =>
                    o.CANCELLATIONREASON == reason &&
                    o.STATUS == OrderStatus.PendingCancellation &&
                    string.IsNullOrEmpty(o.STATUSMESSAGE) &&
                    o.LASTMODUSERID == OrderServiceConstProvider.SystemCancelUserId
                ));
            uut.DidNotReceive().CheckIfOrderCanBeCancelled(Arg.Any<Order>(), Arg.Any<DateTime>(), Arg.Any<RoleEnum>());
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(RoleEnum.Employee)]
        [InlineData(RoleEnum.Broker_CSR)]
        public void CancelOrder_FixErrorUserCancelledOrder(RoleEnum role)
        {
            // arrange
            decimal orderId = 1;
            decimal companyId = 2;
            decimal eqId = 3;
            string fixCancelError = "test_error";
            ExerciseCancellationReason reason = ExerciseCancellationReason.UserCancelledOrder;
            var order = new Order()
            {
                ORDERID = orderId,
                COMPANYID = companyId,
                STATUS = OrderStatus.Pending,
                FIXORDER = new FixOrder()
                {
                    STATUS = FixOrderStatus.Pending,
                    ORDERID = orderId
                },
                ACTION = OrderActionType.GoodTillCancelled,
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            CompanyBroker brokerSetup = new CompanyBroker()
            {
                CanChangeLimitOrder = true,
                CompanyBrokerId = 1,
                GtcOrderEnabled = true,
                LimitOrderEnabled = true,
                MaxTransactionAmount = 100000m,
                SupressFixMessage = true,
                TickSize = 0.05m,
                TickSizeEnabled = true,
                TickSizeError = "ticksizeerror",
                UserDollarForMaxAmount = true
            };
            CancelOrderResult fixCancelResult = CancelOrderResult.CreateErrorResult(
                OrderServiceConstProvider.SystemCancelUserId, fixCancelError);

            // act
            var uut = GetMockedOrderRepository(order, exchangeNextOpenDate, brokerSetup, string.Empty, fixCancelResult);
            var result = uut.CancelOrder(orderId, companyId, eqId, role, reason);

            // assert
            Assert.True(result.Success);
            Assert.Null(result.FixOrderId);
            Assert.Equal(OrderServiceConstProvider.SystemCancelUserId, result.ActingUserId);
            uut.Received()
                .UpdateOrderFromModel(Arg.Is<Order>(o =>
                    o.CANCELLATIONREASON == ExerciseCancellationReason.SystemError &&
                    o.STATUS == OrderStatus.ErroredOut &&
                    o.STATUSMESSAGE == fixCancelError &&
                    o.LASTMODUSERID == OrderServiceConstProvider.SystemCancelUserId
                ));
            uut.Received().CheckIfOrderCanBeCancelled(Arg.Is(order), Arg.Is(exchangeNextOpenDate), Arg.Is(role));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CancelOrder_NoOrder()
        {
            // arrange
            Order order = null;

            // act
            var uut = GetMockedOrderRepository(order, DateTime.Now, null, string.Empty, null);
            var result = uut.CancelOrder(-1, -1, -1, RoleEnum.AAA, ExerciseCancellationReason.BlackoutPeriod);

            // assert
            Assert.False(result.Success);
            Assert.Null(result.FixOrderId);
            Assert.Collection(result.Errors,
                (err) => Assert.Equal(OrderServiceConstProvider.OrderNotFound, err));
            uut.DidNotReceive().UpdateOrderFromModel(Arg.Any<Order>());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CancelOrder_InvalidRoleUserCancelledOrder()
        {
            // arrange
            decimal orderId = 1;
            decimal companyId = 2;
            decimal eqId = 3;
            string fixCancelError = "invalid role";
            RoleEnum role = RoleEnum.System_Administrator;
            ExerciseCancellationReason reason = ExerciseCancellationReason.UserCancelledOrder;
            var order = new Order()
            {
                ORDERID = orderId,
                COMPANYID = companyId,
                STATUS = OrderStatus.Pending,
                FIXORDER = new FixOrder()
                {
                    STATUS = FixOrderStatus.Pending,
                    ORDERID = orderId
                },
                ACTION = OrderActionType.GoodTillCancelled,
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            CompanyBroker brokerSetup = new CompanyBroker()
            {
                CanChangeLimitOrder = true,
                CompanyBrokerId = 1,
                GtcOrderEnabled = true,
                LimitOrderEnabled = true,
                MaxTransactionAmount = 100000m,
                SupressFixMessage = true,
                TickSize = 0.05m,
                TickSizeEnabled = true,
                TickSizeError = "ticksizeerror",
                UserDollarForMaxAmount = true
            };
            CancelOrderResult fixCancelResult = CancelOrderResult.CreateErrorResult(
                OrderServiceConstProvider.SystemCancelUserId, fixCancelError);

            // act
            var uut = GetMockedOrderRepository(order, exchangeNextOpenDate, brokerSetup, fixCancelError, fixCancelResult);
            var result = uut.CancelOrder(orderId, companyId, eqId, role, reason);

            // assert
            Assert.False(result.Success);
            Assert.Null(result.FixOrderId);
            Assert.Collection(result.Errors,
                (err) => Assert.False(string.IsNullOrEmpty(err)));
            Assert.Equal(OrderServiceConstProvider.SystemCancelUserId, result.ActingUserId);
            uut.DidNotReceive().UpdateOrderFromModel(Arg.Any<Order>());
            uut.Received().CheckIfOrderCanBeCancelled(Arg.Is(order), Arg.Is(exchangeNextOpenDate), Arg.Is(role));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ChangeLimitOrder()
        {
            // arrange
            decimal orderId = 1;
            decimal companyId = 2;
            decimal eqHolderId = 3;
            decimal originalLimitPrice = 5;
            decimal newLimitPrice = 10;
            string suid = "suid";
            string host = "host";
            RoleEnum role = RoleEnum.Employee;
            var order = new Order()
            {
                ORDERID = orderId,
                COMPANYID = companyId,
                STATUS = OrderStatus.Pending,
                FIXORDER = new FixOrder()
                {
                    STATUS = FixOrderStatus.Pending,
                    FIXORDERID = 999,
                    ORDERID = orderId,
                    BROKERID = 10,
                    ACCOUNTNUMBER = "account number",
                    TICKERSYMBOL = "ticker symbol",
                    SHAREQUANTITY = 20
                },
                ACTION = OrderActionType.GoodTillCancelled,
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10),
                REQUESTEDLIMITPRICE = originalLimitPrice,
                REQUESTEDSHAREQUANTITY = 100
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            CompanyBroker brokerSetup = new CompanyBroker()
            {
                CanChangeLimitOrder = true,
                CompanyBrokerId = 1,
                GtcOrderEnabled = true,
                LimitOrderEnabled = true,
                MaxTransactionAmount = 100000m,
                SupressFixMessage = true,
                TickSize = 0.05m,
                TickSizeEnabled = true,
                TickSizeError = "tick size error",
                UserDollarForMaxAmount = true,
                DaysUntilOrderExpire = 1,
                MonthsUntilOrderExpire = 2,
            };

            // mocks
            var fixSvc = Substitute.For<IFIXService>();
            fixSvc.CancelReplaceOrder(default, default, default, default, default, default, default, default, default)
                .ReturnsForAnyArgs(((int)order.FIXORDER.FIXORDERID, (string)null, FIXEngineReturnCode.Success));
            var uut = GetMockedOrderRepository(order, DateTime.Now, brokerSetup, null, null, fixSvc);
            uut.CheckIfLimitPriceCanBeChanged(order, brokerSetup, exchangeNextOpenDate, role).Returns((string)null);
            uut.GetLimitPriceValidation(order, brokerSetup, newLimitPrice).Returns((string)null);
            uut.ValidateMaxTransactionLimitForExistingOrders(brokerSetup, order.REQUESTEDSHAREQUANTITY, newLimitPrice).Returns((string)null);
            uut.When(x => x.UpdateOrderFromModel(order)).DoNotCallBase();

            // act
            var result = uut.ChangeLimitOrder(host, suid, orderId, companyId, eqHolderId, role, newLimitPrice);

            // assert
            Assert.True(result.Success);
            fixSvc.Received().CancelReplaceOrder(
                Arg.Is(host),
                Arg.Is(suid),
                Arg.Is(order.FIXORDER.FIXORDERID),
                Arg.Is(order.FIXORDER.BROKERID.GetValueOrDefault()),
                Arg.Is(order.FIXORDER.ACCOUNTNUMBER),
                Arg.Is(order.FIXORDER.TICKERSYMBOL),
                Arg.Is(order.FIXORDER.SHAREQUANTITY),
                Arg.Is(newLimitPrice),
                Arg.Any<DateTime>());
            uut.Received().UpdateOrderFromModel(
                Arg.Is<Order>(x => x.REQUESTEDLIMITPRICE == newLimitPrice));
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        // positive
        [InlineData(OrderStatus.Pending, FixOrderStatus.Report, RoleEnum.Employee, false, true, 0, true)]
        [InlineData(OrderStatus.PartialFill, FixOrderStatus.Report, RoleEnum.Employee, false, true, 0, true)]
        [InlineData(OrderStatus.Pending, FixOrderStatus.Report, RoleEnum.Broker_CSR, false, true, 0, true)]
        [InlineData(OrderStatus.PartialFill, FixOrderStatus.Report, RoleEnum.Broker_CSR, false, true, 0, true)]
        // negative
        [InlineData(OrderStatus.PartialFill, FixOrderStatus.Report, RoleEnum.Broker_CSR, false, true, 1, false)]
        [InlineData(OrderStatus.Filled, FixOrderStatus.Pending, RoleEnum.Employee, false, true, 0, false)]
        [InlineData(OrderStatus.Pending, null, RoleEnum.Employee, false, true, 0, false)]
        [InlineData(OrderStatus.Pending, FixOrderStatus.Submitted, RoleEnum.Employee, false, true, 0, false)]
        [InlineData(OrderStatus.Pending, FixOrderStatus.Pending, RoleEnum.AAA, false, true, 0, false)]
        [InlineData(OrderStatus.Pending, FixOrderStatus.Pending, RoleEnum.Employee, true, true, 0, false)]
        [InlineData(OrderStatus.Pending, FixOrderStatus.Pending, RoleEnum.Employee, false, false, 0, false)]
        public void CheckIfLimitPriceCanBeChanged(
            OrderStatus orderStatus, FixOrderStatus? fixOrderStatus, RoleEnum role, bool expired, bool canChangeLimitPrice, decimal filledShares, bool expected)
        {
            // arrange
            var fixOrder = fixOrderStatus.HasValue ?
                new FixOrder()
                {
                    STATUS = fixOrderStatus.GetValueOrDefault(),
                    FIXORDERID = 999,
                    ORDERID = 3,
                    BROKERID = 10,
                    ACCOUNTNUMBER = "account number",
                    TICKERSYMBOL = "ticker symbol",
                    SHAREQUANTITY = 20,
                    FILLEDQUANTITY = filledShares,
                    PARTIALFILLEDQUANTITY = filledShares
                } : null;
            var orderExpiration = expired ?
                DateTime.Now.AddDays(-1000) :
                DateTime.Now.AddDays(1000);
            var order = new Order()
            {
                ORDERID = 1,
                COMPANYID = 2,
                STATUS = orderStatus,
                FIXORDER = fixOrder,
                ACTION = OrderActionType.GoodTillCancelled,
                ORDEREXPIRATIONDATE = orderExpiration,
                REQUESTEDLIMITPRICE = 10
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            CompanyBroker brokerSetup = new CompanyBroker()
            {
                CanChangeLimitOrder = canChangeLimitPrice,
                CompanyBrokerId = 1,
                GtcOrderEnabled = true,
                LimitOrderEnabled = true,
                MaxTransactionAmount = 100000m,
                SupressFixMessage = true,
                TickSize = 0.05m,
                TickSizeEnabled = true,
                TickSizeError = "tick size error",
                UserDollarForMaxAmount = true,
                DaysUntilOrderExpire = 1,
                MonthsUntilOrderExpire = 2,
            };

            // act
            var uut = new OrderRepository(null, null, null, null);
            var result = uut.CheckIfLimitPriceCanBeChanged(order, brokerSetup, exchangeNextOpenDate, role);

            // assert
            Assert.Equal(expected, string.IsNullOrEmpty(result));
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        // positive
        [InlineData(10, 11.05, false, 0, true)]
        [InlineData(10, 11.05, true, 0.05, true)]
        // negative
        [InlineData(10, 0, true, 0.05, false)]
        [InlineData(10, 10, true, 0.05, false)]
        [InlineData(10, 11.05, true, 0.03, false)]
        public void ValidateLimitPrice(
            decimal oldLimitPrice, decimal newLimitPrice, bool tickSizeEnabled, decimal tickSize, bool expected)
        {
            // arrange
            var order = new Order()
            {
                ORDERID = 1,
                COMPANYID = 2,
                STATUS = OrderStatus.Pending,
                FIXORDER = new FixOrder()
                {
                    STATUS = FixOrderStatus.Pending,
                    FIXORDERID = 999,
                    ORDERID = 1,
                    BROKERID = 10,
                    ACCOUNTNUMBER = "account number",
                    TICKERSYMBOL = "ticker symbol",
                    SHAREQUANTITY = 20
                },
                ACTION = OrderActionType.GoodTillCancelled,
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10),
                REQUESTEDLIMITPRICE = oldLimitPrice
            };
            CompanyBroker brokerSetup = new CompanyBroker()
            {
                TickSizeEnabled = tickSizeEnabled,
                TickSize = tickSize,

                CanChangeLimitOrder = true,
                CompanyBrokerId = 1,
                GtcOrderEnabled = true,
                LimitOrderEnabled = true,
                MaxTransactionAmount = 100000m,
                SupressFixMessage = true,
                TickSizeError = "tick size error",
                UserDollarForMaxAmount = true,
                DaysUntilOrderExpire = 1,
                MonthsUntilOrderExpire = 2,
            };

            // act
            var uut = new OrderRepository(null, null, null, null);
            var result = uut.GetLimitPriceValidation(order, brokerSetup, newLimitPrice);

            // assert
            Assert.Equal(expected, string.IsNullOrEmpty(result));
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(null, OrderActionType.Market, false, false)]
        [InlineData(10, OrderActionType.GoodTillCancelled, false, true)]
        [InlineData(10, OrderActionType.DayLimit, true, false)]
        public void ValidateNewOrderRequest(int? limitPrice, OrderActionType orderActionType, bool dayEnabled, bool gtcEnabled)
        {
            // arrange
            var brokerSetup = new CompanyBroker
            {
                GtcOrderEnabled = gtcEnabled,
                LimitOrderEnabled = dayEnabled
            };

            // act
            var uut = new OrderRepository(null, null, null, null);
            var result = uut.ValidateNewOrderRequest(limitPrice, orderActionType, brokerSetup);

            // assert
            Assert.Null(result);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(null, OrderActionType.DayLimit, true, true)]
        [InlineData(10, OrderActionType.Market, false, false)]
        [InlineData(10, OrderActionType.DayLimit, false, false)]
        [InlineData(10, OrderActionType.GoodTillCancelled, false, false)]
        [InlineData(10, OrderActionType.None, false, false)]
        [InlineData(10, OrderActionType.NonMarketSale, false, false)]
        public void ValidateNewOrderRequest_Invalid(int? limitPrice, OrderActionType orderActionType, bool dayEnabled, bool gtcEnabled)
        {
            // arrange
            var brokerSetup = new CompanyBroker
            {
                GtcOrderEnabled = gtcEnabled,
                LimitOrderEnabled = dayEnabled
            };

            // act
            var uut = new OrderRepository(null, null, null, null);
            var result = uut.ValidateNewOrderRequest(limitPrice, orderActionType, brokerSetup);

            // assert
            Assert.NotNull(result);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(true, 1000, 10, 0, 10)]
        [InlineData(true, 1000, 10, 10, 0)]
        [InlineData(true, 1000, 10, 10, 100)]
        [InlineData(false, 1000, 1000, 0, 10)]
        [InlineData(false, 1000, 1000, 10, 0)]
        [InlineData(false, 1000, 1000, 10, 100)]
        public void ValidateMaxTransactionLimitForNewOrders(bool useDollarForMaxAmount, decimal maxTransactionAmount, decimal requestedShares, decimal limitPrice, double fmv)
        {
            // arrange
            var brokerSetup = new CompanyBroker
            {
                UserDollarForMaxAmount = useDollarForMaxAmount,
                MaxTransactionAmount = maxTransactionAmount
            };

            // act
            var uut = new OrderRepository(null, null, null, null);
            var result = uut.ValidateMaxTransactionLimitForNewOrders(brokerSetup, requestedShares, limitPrice, fmv);

            // assert
            Assert.Null(result);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(true, 1000, 10, 0, 1000)]
        [InlineData(true, 1000, 10, 1000, 1000)]
        [InlineData(true, 1000, 10, 1000, 0)]
        [InlineData(false, 1000, 10000, 1000, 0)]
        [InlineData(false, 1000, 10000, 0, 0)]
        [InlineData(false, 1000, 10000, 0, 1000)]
        [InlineData(false, 0, 1, 0, 1)]
        [InlineData(true, 0, 1, 0, 1)]
        public void ValidateMaxTransactionLimitForNewOrders_Invalid(bool useDollarForMaxAmount, decimal maxTransactionAmount, decimal requestedShares, decimal limitPrice, double fmv)
        {
            // arrange
            var brokerSetup = new CompanyBroker
            {
                UserDollarForMaxAmount = useDollarForMaxAmount,
                MaxTransactionAmount = maxTransactionAmount
            };

            // act
            var uut = new OrderRepository(null, null, null, null);
            var result = uut.ValidateMaxTransactionLimitForNewOrders(brokerSetup, requestedShares, limitPrice, fmv);

            // assert
            Assert.NotNull(result);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(true, 1000, 1000, 1000)]
        [InlineData(false, 1000, 1000, 0)]
        [InlineData(false, 1000, 1000, 10)]
        public void ValidateMaxTransactionLimitForExistingOrders(bool useDollarForMaxAmount, decimal maxTransactionAmount, decimal requestedShares, decimal limitPrice)
        {
            // arrange
            var brokerSetup = new CompanyBroker
            {
                UserDollarForMaxAmount = useDollarForMaxAmount,
                MaxTransactionAmount = maxTransactionAmount
            };

            // act
            var uut = new OrderRepository(null, null, null, null);
            var result = uut.ValidateMaxTransactionLimitForExistingOrders(brokerSetup, requestedShares, limitPrice);

            // assert
            Assert.Null(result);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(OrderActionType.Market, false)]
        [InlineData(OrderActionType.DayLimit, false)]
        [InlineData(OrderActionType.GoodTillCancelled, true)]
        public void CreateOrder_ExpDateCalc(OrderActionType orderActionType, bool expectDifferentExpDate)
        {
            // arrange
            decimal orderId = 1;
            decimal companyId = 2;
            decimal? limitPrice = orderActionType == OrderActionType.Market ? (decimal?)null : 123;
            var order = new Order()
            {
                ORDERID = orderId,
                COMPANYID = companyId,
                STATUS = OrderStatus.Pending,
                FIXORDER = new FixOrder()
                {
                    STATUS = FixOrderStatus.Pending,
                    ORDERID = orderId
                },
                ACTION = OrderActionType.GoodTillCancelled,
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            CompanyBroker brokerSetup = new CompanyBroker()
            {
                CanChangeLimitOrder = true,
                CompanyBrokerId = 1,
                GtcOrderEnabled = true,
                LimitOrderEnabled = true,
                MaxTransactionAmount = 100000m,
                SupressFixMessage = true,
                TickSize = 0.05m,
                TickSizeEnabled = true,
                TickSizeError = "ticksizeerror",
                UserDollarForMaxAmount = true,
                DaysUntilOrderExpire = 10
            };

            var fixSvcSub = Substitute.For<IFIXService>();

            var uut = GetMockedOrderRepository(order, exchangeNextOpenDate, brokerSetup, string.Empty, null, fixSvcSub);
            DateTime expDate = new DateTime(2000, 1, 1);
            fixSvcSub.CreateFIXOrder(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<decimal>(), Arg.Any<string>(), Arg.Any<string>(),
                Arg.Any<decimal>(), Arg.Any<decimal>(),
                Arg.Do<DateTime>(d => expDate = d),
                Arg.Any<FixOrderType>(), Arg.Any<FixTimeInForce>(), Arg.Any<FixTransactionType>(), Arg.Any<string>(), Arg.Any<string>()).Returns((-1, null));

            // act
            uut.CreateOrder("host", 123, 123, limitPrice, orderActionType, DateTime.Today, "suid", 123, 123, 123, "ticker", "123", 123, 123, 123, 123, "JSmith");

            fixSvcSub.Received(1).CreateFIXOrder(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<decimal>(), Arg.Any<string>(), Arg.Any<string>(),
                Arg.Any<decimal>(), Arg.Any<decimal>(), Arg.Any<DateTime>(), Arg.Any<FixOrderType>(), Arg.Any<FixTimeInForce>(),
                Arg.Any<FixTransactionType>(), Arg.Any<string>(), Arg.Any<string>());

            Assert.Equal(expectDifferentExpDate, Math.Truncate((expDate - DateTime.Today).TotalDays) > 0);
        }

        private static OrderRepository GetMockedOrderRepository(
            Order order = null,
            DateTime? exchangeNextOpenDate = null,
            CompanyBroker brokerSetup = null,
            string cannotCancelReason = null,
            CancelOrderResult fixCancelResult = null,
            IFIXService fixService = null)
        {
            var uut = Substitute.For<OrderRepository>(null, fixService, null, null);
            // mocks
            uut.GetOrderByIdForEquityHolder(default, default, default)
                .ReturnsForAnyArgs(order);
            uut.GetNextExchangeOpenDateTime(default).ReturnsForAnyArgs(exchangeNextOpenDate.GetValueOrDefault());
            uut.GetBrokerSetupForOrders(default, default).ReturnsForAnyArgs(brokerSetup);
            uut.CheckIfOrderCanBeCancelled(default, default, default).ReturnsForAnyArgs(cannotCancelReason);
            uut.CancelFixOrder(default, default).ReturnsForAnyArgs(fixCancelResult);
            uut.WhenForAnyArgs(x => x.UpdateOrderFromModel(default)).DoNotCallBase();
            uut.WhenForAnyArgs(x => x.UpdateFixOrderFromModel(default)).DoNotCallBase();
            return uut;
        }
    }
}
