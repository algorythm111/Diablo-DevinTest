using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Results;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using FluentAssertions;
using Newtonsoft.Json;
using NSubstitute;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    [Trait("TestCategory", "IntegrationTest")]
    public class CompanyPlanRuleControllerTests : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA

        private readonly ICompanyPlanRuleRepository _companyPlanRuleRepo;
        private readonly CompanyPlanRuleController _sut;
        public CompanyPlanRuleControllerTests()
        {
            AutomapperFixture.Initialize();
            _companyPlanRuleRepo = Substitute.For<ICompanyPlanRuleRepository>();
            _sut = GenerateCompanyPlanRuleController(_companyPlanRuleRepo);
        }


        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsyncTest()
        {
            //Arrange.
            var latestRuleId = await GetLatestCompanyLevelPlanRuleAsync();
            Guid[] ruleIds = { latestRuleId };

            //Act.
            var response = await _sut.DeleteCompanyLevelPlanRuleAsync(ruleIds);

            // Assert.
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var ruleDeleted = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());
            ruleDeleted.Should().NotBeNull();
            ruleDeleted.Successful.Should().BeTrue();
        }

        private async Task<Guid> GetLatestCompanyLevelPlanRuleAsync()
        {
            var latestRuleId = await Database.BS__EMS_Plan_Company_Rule
                .OrderByDescending(o => o.LASTMODDATETIME)
                .Take(1)
                .Select(s => s.RULEUID)
                .FirstOrDefaultAsync();

            return latestRuleId;
        }

        private CompanyPlanRuleController GenerateCompanyPlanRuleController(ICompanyPlanRuleRepository companyPlanRuleRepository = null)
        {
            var sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
            SessionScaffolder.Setup(sUId, ROLE_ID, COMPANY_ID);
            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId) ?
                controllerContextGenerator.GenerateEmptyControllerContext() :
                controllerContextGenerator.GenerateControllerContext(sUId);

            var controller = new CompanyPlanRuleController(companyPlanRuleRepository ?? CompanyPlanRuleRepository)
            {
                ControllerContext = context
            };

            return controller;
        }
    }
}
