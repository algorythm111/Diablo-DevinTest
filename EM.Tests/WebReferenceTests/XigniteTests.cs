using System.Linq;
using Xunit;

namespace EM.Tests.WebReferenceTests
{
    public class XigniteTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        void IsTickerSymbolValidTest()
        {
            var tickerSymbol = "BA";
            var exchangeid = "XNYS";
            string marketName = null;

            var userName = Database.EMS_APP_DEPLOYMENTS.Where(x=>x.KEYNAME == "XIGNITEUSERNAME").Select(x=>x.KEYVALUE).FirstOrDefault();
            var password = Database.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME == "XIGNITEPASSWORD").Select(x => x.KEYVALUE).FirstOrDefault();
            var isTickerSymbolValid = Xiginite.IsTickerSymbolValid(userName, password, tickerSymbol, exchangeid, ref tickerSymbol, ref marketName);
            Assert.Equal(true, isTickerSymbolValid);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        void CombineTest()
        {
            var tickerSymbol1 = "ba";
            var exchangeId1 = "XNYS";
            var tickerSymbol2 = "ba";
            var exchangeId2 = "";
            var combined1 = Xiginite.Combine(tickerSymbol1, exchangeId1);
            var combined2 = Xiginite.Combine(tickerSymbol2, exchangeId2);
            Assert.Equal("BA.XNYS", combined1);
            Assert.Equal("BA", combined2);
        }
    }
}
