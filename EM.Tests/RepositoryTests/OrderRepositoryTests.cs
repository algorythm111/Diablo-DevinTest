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
            var brokerSetup = new EMS_COMPANY_BROKER()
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
            var uut = Substitute.For<OrderRepository>(null, null, null);
            // substitute db access
            uut.GetCompanyBroker(default, default).ReturnsForAnyArgs(brokerSetup);
            var result = uut.GetBrokerSetupForOrders(1, 1);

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
        public void CancelFixOrder_InvalidFIXOrder()
        {
            // arrange
            FixOrderDto fixOrder = new FixOrderDto();
            bool suppressFixMessage = false;

            // act
            var uut = Substitute.ForPartsOf<OrderRepository>(null, null, new Entities.Helpers.TransactionEnumTranslator());
            var result = uut.CancelFixOrder(fixOrder, -121m, suppressFixMessage);

            // assert
            Assert.False(result.Success);
            Assert.NotEmpty(result.Errors);
        }

        [Fact]
        public void GetBrokerSetupForOrdersWithoutLimitOrderChange()
        {
            // arrange
            decimal companyBrokerId = 1;
            var brokerSetup = new EMS_COMPANY_BROKER()
            {
                COMPANYBROKERID = companyBrokerId,
                EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD = null
            };

            // act
            var uut = Substitute.For<OrderRepository>(null, null, null);
            // substitute db access
            uut.GetCompanyBroker(default, default).ReturnsForAnyArgs(brokerSetup);
            var result = uut.GetBrokerSetupForOrders(1, 1);

            // assert
            Assert.NotNull(result);
            Assert.False(result.CanChangeLimitOrder);
            Assert.Equal(companyBrokerId, result.CompanyBrokerId);
        }

        [Fact]
        public void GetInvalidBrokerSetupForOrders()
        {
            // arrange
            EMS_COMPANY_BROKER brokerSetup = null;

            // act
            var uut = Substitute.For<OrderRepository>(null, null, null);
            // substitute db access
            uut.GetCompanyBroker(default, default).ReturnsForAnyArgs(brokerSetup);
            var result = uut.GetBrokerSetupForOrders(1, 1);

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
            EMS_ORDER order = new EMS_ORDER()
            {
                STATUS = enumTrans.TranslateOrderStatus(orderStatus, useOracleCode: true),
                EMS_FIX_ORDER = new EMS_FIX_ORDER()
                {
                    STATUS = "I"
                },
                ACTION = enumTrans.TranslateOrderActionType(orderActionType, useOracleCode: true),
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);

            // act
            var uut = new OrderRepository(null, null, enumTrans);
            string result = uut.CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);

            // assert
            Assert.Null(result);
        }

        [Fact]
        public void CheckIfOrderCanBeCancelled_OrderNotFound()
        {
            // arrange
            EMS_ORDER order = null;
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            RoleEnum role = RoleEnum.Employee;

            // act
            var uut = new OrderRepository(null, null, new Entities.Helpers.TransactionEnumTranslator());
            string result = uut.CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);

            // assert
            Assert.Equal(OrderMessageProvider.OrderNotFound, result);
        }

        [Fact]
        public void CheckIfOrderCanBeCancelled_InvalidRole()
        {
            // arrange
            var enumTrans = new Entities.Helpers.TransactionEnumTranslator();
            EMS_ORDER order = new EMS_ORDER()
            {
                STATUS = enumTrans.TranslateOrderStatus(OrderStatus.PartialFill, useOracleCode: true),
                EMS_FIX_ORDER = new EMS_FIX_ORDER()
                {
                    STATUS = "I"
                },
                ACTION = enumTrans.TranslateOrderActionType(OrderActionType.GoodTillCancelled, useOracleCode: true),
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            RoleEnum role = RoleEnum.Stock_Option_Admin;

            // act
            var uut = new OrderRepository(null, null, new Entities.Helpers.TransactionEnumTranslator());
            string result = uut.CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);

            // assert
            Assert.Equal(OrderMessageProvider.InvalidRole, result);
        }

        [Fact]
        public void CheckIfOrderCanBeCancelled_NoFixResponse()
        {
            // arrange
            EMS_ORDER order = new EMS_ORDER()
            {
                EMS_FIX_ORDER = new EMS_FIX_ORDER()
                {
                    STATUS = "S"
                },
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            RoleEnum role = RoleEnum.Employee;

            // act
            var uut = new OrderRepository(null, null, new Entities.Helpers.TransactionEnumTranslator());
            string result = uut.CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);

            // assert
            Assert.Equal(OrderMessageProvider.NoFixResponse, result);
        }

        [Fact]
        public void CheckIfOrderCanBeCancelled_OrderStatusNotCancellable()
        {
            // arrange
            var enumTrans = new Entities.Helpers.TransactionEnumTranslator();
            EMS_ORDER order = new EMS_ORDER()
            {
                STATUS = enumTrans.TranslateOrderStatus(OrderStatus.Filled, useOracleCode: true),
                EMS_FIX_ORDER = new EMS_FIX_ORDER()
                {
                    STATUS = "I"
                },
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            RoleEnum role = RoleEnum.Employee;

            // act
            var uut = new OrderRepository(null, null, enumTrans);
            string result = uut.CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);

            // assert
            Assert.Equal(OrderMessageProvider.OrderStatusNotCancellable, result);
        }

        [Fact]
        public void CheckIfOrderCanBeCancelled_OrderExpired()
        {
            // arrange
            var enumTrans = new Entities.Helpers.TransactionEnumTranslator();
            EMS_ORDER order = new EMS_ORDER()
            {
                STATUS = enumTrans.TranslateOrderStatus(OrderStatus.Pending, useOracleCode: true),
                EMS_FIX_ORDER = new EMS_FIX_ORDER()
                {
                    STATUS = "I"
                },
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(-10)

            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            RoleEnum role = RoleEnum.Employee;

            // act
            var uut = new OrderRepository(null, null, enumTrans);
            string result = uut.CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);

            // assert
            Assert.Equal(OrderMessageProvider.OrderExpired, result);
        }

        [Fact]
        public void CheckIfOrderCanBeCancelled_InvalidOrderType()
        {
            // arrange
            var enumTrans = new Entities.Helpers.TransactionEnumTranslator();
            EMS_ORDER order = new EMS_ORDER()
            {
                STATUS = enumTrans.TranslateOrderStatus(OrderStatus.Pending, useOracleCode: true),
                EMS_FIX_ORDER = new EMS_FIX_ORDER()
                {
                    STATUS = "I"
                },
                ACTION = "",
                ORDEREXPIRATIONDATE = DateTime.Now.AddDays(10)
            };
            DateTime exchangeNextOpenDate = DateTime.Now.AddDays(1);
            RoleEnum role = RoleEnum.Employee;

            // act
            var uut = new OrderRepository(null, null, enumTrans);
            string result = uut.CheckIfOrderCanBeCancelled(order, exchangeNextOpenDate, role);

            // assert
            Assert.Equal(OrderMessageProvider.InvalidOrderType, result);
        }
    }
}
