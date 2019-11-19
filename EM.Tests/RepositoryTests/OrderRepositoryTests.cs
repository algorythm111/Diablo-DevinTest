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
            var brokerSetup = new EMS_COMPANY_BROKER()
            {
                GTCLIMITORDERSUPPORTEDFLAG = "Y",
                DAYLIMITORDERSUPPORTEDFLAG = "Y",
                SUPPORTMINPRICEINCREMENTFLAG = "Y",
                SHAREORDOLLARAMOUNTCODE = "D",
                MAXVALUEFIXTRANSACTION = maxFixValue,
                MINPRICEINCREMENT = 0.05m,
                MINPRICEINCREMENTERRORMSG = tickSizeErr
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
            Assert.Equal(maxFixValue, result.MaxTransactionAmount);
            Assert.Equal(tickSize, result.TickSize);
            Assert.Equal(tickSizeErr, result.TickSizeError);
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
