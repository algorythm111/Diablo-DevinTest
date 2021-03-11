using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using EM.DTO;
using EM.DTO.Plans;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class PlanControllerTests : BaseTest
    {
        private int _testCompany = 106371; // ABCC Sample Company
        private int _testRole = 22; // SOA

        public PlanControllerTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void PlansWithoutFMVRecordsExistTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, _testRole, _testCompany);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new PlanController(PlanRepository, CompanyRepository, UserRepository, AwardRepository) { ControllerContext = context };

            var response = controller.PlanValidation();
            var result = response.Content.ReadAsAsync<MetaData<string>>().Result;
            setup.CleanupSession(suid);

            // with our test environment that tokengenerator calls (engr/abcc) this should be false
            Assert.Equal(false, result.Data.Length > 20);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPlanListTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, _testRole, _testCompany);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new PlanController(PlanRepository, CompanyRepository, UserRepository,AwardRepository) { ControllerContext = context };

            var response = controller.GetPlanList();
            var result = response.Content.ReadAsAsync<MetaData<List<StockIncentivePlanDTO>>>().Result;
            setup.CleanupSession(suid);

            Assert.NotNull(result.Data);
            var plans = result.Data;
            Assert.Equal(true, plans.Any(x => x.PlanName == "RSA Reg"));
            Assert.Equal(true, plans.Any(x => x.PlanName == "RSA - Exp. at Vest"));
            Assert.Equal(true, plans.Any(x => x.PlanName == "Employee Plan"));
            Assert.Equal(true, plans.Any(x => x.PlanName == "RSU"));
            Assert.Equal(true, plans.Any(x => x.PlanName == "PSU 2015"));
            Assert.Equal(true, plans.Any(x => x.PlanName == "Ax - Kelly"));

        }


    }
}
