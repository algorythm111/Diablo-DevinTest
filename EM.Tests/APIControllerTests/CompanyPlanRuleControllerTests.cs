using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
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
        private const string RuleNotFound = "Could not find the rule to delete.";
        private const string RuleAssociatedWithPlan = "RE rule is linked to {0} plan.";

        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA

        private readonly CompanyPlanRuleController _sut;
        public CompanyPlanRuleControllerTests()
        {
            AutomapperFixture.Initialize();
            var companyPlanRuleService = Substitute.For<ICompanyPlanRuleService>();
            _sut = GenerateCompanyPlanRuleController(companyPlanRuleService);
        }


        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsync_Invalid_Test()
        {
            //Arrange.
            var ruleId = Guid.Empty;

            //Act.
            var response = await _sut.DeleteCompanyLevelPlanRuleAsync(ruleId);

            // Assert.
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);

            var ruleDeleted = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());
            ruleDeleted
                .Should()
                .NotBeNull();

            ruleDeleted
                .Successful
                .Should()
                .BeFalse();

            ruleDeleted.Errors.SelectMany(s => s)
                .Should()
                .BeEquivalentTo(RuleNotFound);
        }

        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsync_AssociatedWithPlan_Test()
        {
            //Arrange.
            var (ruleId, planName) = await GetCompanyLevelPlanRuleWithPlanAsync();

            //Act.
            var response = await _sut.DeleteCompanyLevelPlanRuleAsync(ruleId);

            // Assert.
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);

            var ruleDeleted = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());
            ruleDeleted
                .Should()
                .NotBeNull();

            ruleDeleted
                .Successful
                .Should()
                .BeFalse();

            ruleDeleted.Errors.SelectMany(s => s)
                .Should()
                .BeEquivalentTo(string.Format(RuleAssociatedWithPlan, planName));
        }

        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsyncTest()
        {
            //Arrange.
            var ruleId = await GetCompanyLevelPlanRuleAsync();

            //Act.
            var response = await _sut.DeleteCompanyLevelPlanRuleAsync(ruleId);

            // Assert.
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);

            var ruleDeleted = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());
            ruleDeleted
                .Should()
                .NotBeNull();

            ruleDeleted.Successful
                .Should()
                .BeTrue();
        }

        private async Task<Guid> GetCompanyLevelPlanRuleAsync()
        {
            var ruleId = await Database.BS__EMS_Company_Rule
                .Where(x => x.ISDELETED == "N" && !x.BS__EMS_Plan_Company_Rules.Any())
                .Select(s => s.RULEUID)
                .FirstOrDefaultAsync();

            return ruleId;
        }

        private async Task<(Guid, string)> GetCompanyLevelPlanRuleWithPlanAsync()
        {
            var data = await Database.BS__EMS_Company_Rule
                .Where(x => x.ISDELETED == "N" && x.BS__EMS_Plan_Company_Rules.Any())
                .Select(s => new { ruleId = s.RULEUID, PlanName = s.BS__EMS_Plan_Company_Rules.First().BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME })
                .FirstOrDefaultAsync();

            return data == default ? (Guid.Empty, string.Empty) : (data.ruleId, data.PlanName);
        }


        private CompanyPlanRuleController GenerateCompanyPlanRuleController(ICompanyPlanRuleService companyPlanRuleService, ICompanyPlanRuleRepository companyPlanRuleRepository = null)
        {
            var sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
            SessionScaffolder.Setup(sUId, ROLE_ID, COMPANY_ID);
            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId) ?
                controllerContextGenerator.GenerateEmptyControllerContext() :
                controllerContextGenerator.GenerateControllerContext(sUId);

            var controller = new CompanyPlanRuleController(companyPlanRuleService, companyPlanRuleRepository ?? CompanyPlanRuleRepository)
            {
                ControllerContext = context
            };

            return controller;
        }
    }
}
