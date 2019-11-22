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

namespace EM.Tests.RepositoryTests
{
    public class OrderRepositoryTests
    {
        [Fact]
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
            var enumTrans = new Entities.Helpers.TransactionEnumTranslator();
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

        [Fact]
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
            Assert.Equal(OrderMessageProvider.OrderNotFound, result);
        }

        [Fact]
        public void CheckIfOrderCanBeCancelled_InvalidRole()
        {
            // arrange
            var enumTrans = new Entities.Helpers.TransactionEnumTranslator();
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
            Assert.Equal(OrderMessageProvider.InvalidRole, result);
        }

        [Fact]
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
            Assert.Equal(OrderMessageProvider.NoFixResponse, result);
        }

        [Fact]
        public void CheckIfOrderCanBeCancelled_OrderStatusNotCancellable()
        {
            // arrange
            var enumTrans = new Entities.Helpers.TransactionEnumTranslator();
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
            Assert.Equal(OrderMessageProvider.OrderStatusNotCancellable, result);
        }

        [Fact]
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
            Assert.Equal(OrderMessageProvider.OrderExpired, result);
        }

        [Theory]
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
            Assert.Equal(OrderMessageProvider.InvalidOrderType, result);
        }

        [Fact]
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
    }
}
