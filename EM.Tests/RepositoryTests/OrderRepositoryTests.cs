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

namespace EM.Tests.RepositoryTests
{
    public class OrderRepositoryTests : BaseTest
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
            var uut = Substitute.For<OrderRepository>(null, null);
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
            var brokerSetup = new EMS_COMPANY_BROKER()
            {
                COMPANYBROKERID = companyBrokerId,
                EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD = null
            };

            // act
            var uut = Substitute.For<OrderRepository>(null, null);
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
            var uut = Substitute.For<OrderRepository>(null, null);
            // substitute db access
            uut.GetCompanyBroker(default, default).ReturnsForAnyArgs(brokerSetup);
            var result = uut.GetBrokerSetupForOrders(1, 1);

            // assert
            Assert.Null(result);
        }
    }
}
