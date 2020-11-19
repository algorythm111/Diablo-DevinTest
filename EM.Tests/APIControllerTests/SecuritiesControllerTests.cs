using System.Linq;
using System.Net.Http;
using EM.DTO;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    
    public class SecuritiesControllerTests : BaseTest
    {
        
        public SecuritiesControllerTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SecuritiesWithoutDefaultMarketPriceExistTest()
        {
            int companyId = 106371; // abcc
            int roleId = 22; // SOA

            // stage data
            var security = Database.BS__EMS_SECURITIES.FirstOrDefault(x => x.COMPANYID == companyId && x.SECURITYID == 20253);
            Assert.NotNull(security);
            security.DEFAULTMARKETPRICECOLUMN = null;
            Database.SaveChanges();

            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, roleId, companyId);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new SecuritiesController(AnalyticsRepository, SecuritiesRepository, UserRepository, null) { ControllerContext = context };

            var response = controller.SecuritiesValidation();
            var result = response.Content.ReadAsAsync<MetaData<string>>().Result;
            setup.CleanupSession(suid);

            // with our test environment that tokengenerator calls (engr/abcc) this should be true
            Assert.Equal(true,result.Data.Length > 20);

            // cleanup
            Database.Entry(security).Reload();
            security.DEFAULTMARKETPRICECOLUMN = "C";
            Database.SaveChanges();

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SecuritiesWithoutDefaultMarketPriceDontExistTest()
        {
            int testRole = 22;
            var setup = SessionScaffolder;
            int companyIdWithNoWarning = 152507;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, testRole, companyIdWithNoWarning);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new SecuritiesController(AnalyticsRepository, SecuritiesRepository, UserRepository, null) { ControllerContext = context };

            var response = controller.SecuritiesValidation();
            var result = response.Content.ReadAsAsync<MetaData<string>>().Result;
            setup.CleanupSession(suid);

            Assert.Equal(false, result.Data.Length > 20);

        }

    }
}
