using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Awards;
using EM.DTO.Companies;
using EM.DTO.Plans;
using EM.Entities.Results;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using FluentAssertions;
using Newtonsoft.Json;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using Xunit;

namespace EM.Tests.APIControllerTests
{

    public class CompanyPlanRuleControllerTests : BaseTest
    {
        private const string InValidRule = "Invalid Rule.";
        private const string RuleNotFound = "Could not find the rule to delete.";
        private const string RuleCanNotBeDeleted = "Rule cannot be deleted.";
        private const string RuleAssociatedWithPlan = "Rule is linked to plan : {0} ";

        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA

        private readonly CompanyPlanRuleController _sut;
        private Random _random;
        public CompanyPlanRuleControllerTests()
        {
            HttpContext.Current = new HttpContext(
            new HttpRequest("", "http://tempuri.org", ""),
            new HttpResponse(new StringWriter())
            );
            AutomapperFixture.Initialize();
            _sut = GenerateCompanyPlanRuleController();
            _random = new Random();
        }

        // unit test commented out due to dependency on a live database.
        //[Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsyncTestWithMock()
        {
            //Arrange.
            var idToDelete = 1;
            var companyPlanRuleService = Substitute.For<ICompanyPlanRuleService>();
            var sut = GenerateCompanyPlanRuleController(companyPlanRuleService);

            // Mock
            companyPlanRuleService.DeleteCompanyLevelPlanRuleAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<long>())
                .Returns(new SaveResult());

            //Act.
            var response = await sut.DeleteCompanyLevelPlanRuleAsync(idToDelete.ToString());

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

        [Trait("TestCategory", "IntegrationTest")]
        [Theory]
        [MemberData(nameof(InvalidRules))]
        public async Task DeleteCompanyLevelPlanRuleAsync_Invalid_Test(string ruleId)
        {
            //Arrange.
            var errorMessage = InValidRule;
            if (long.TryParse(ruleId, out var id)) errorMessage = RuleNotFound;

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
                .BeEquivalentTo(errorMessage);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsync_AssociatedWithPlan_Test()
        {
            //Arrange.
            var (ruleId, planName) = await GetCompanyLevelPlanRuleWithPlanAsync();

            //Act.
            var response = await _sut.DeleteCompanyLevelPlanRuleAsync(ruleId.ToString());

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

            ruleDeleted.Errors.Count
                .Should()
                .Be(1);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsyncTest()
        {
            //Arrange.
            var ruleId = await GetCompanyLevelPlanRuleAsync();

            //Act.
            var response = await _sut.DeleteCompanyLevelPlanRuleAsync(ruleId.ToString());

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

        // unit test commented out due to dependency on a live database.
        //[Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task SetGrantRetirementEligibilityAsyncTestWithMock()
        {
            //Arrange.
            var dummyGrantRetirementEligibility = GetGrantRetirementEligibility();
            var companyPlanRuleService = Substitute.For<ICompanyPlanRuleService>();
            var sut = GenerateCompanyPlanRuleController(companyPlanRuleService);

            // Mock
            companyPlanRuleService.SetGrantRetirementEligibilityAsync(Arg.Any<List<int>>(), Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<int>(), Arg.Any<int>())
                .Returns(new SaveResult());

            //Act.
            var response = await sut.SetGrantRetirementEligibilityAsync(dummyGrantRetirementEligibility);

            // Assert.
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);

            var result = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            result.Successful
                .Should()
                .BeTrue();
        }

        // unit test commented out due to dependency on a live database.
        //[Trait("TestCategory", "UnitTest")]
        [Fact]
        public void GetDetail_Valid_Test()
        {
            //Arrange
            var ruleUID = "1";
            var companyPlanRuleService = Substitute.For<ICompanyPlanRuleService>();
            var sut = GenerateCompanyPlanRuleController(companyPlanRuleService);

            // Mock
            companyPlanRuleService.GetRule(Arg.Any<long>())
                .Returns(new CompanyRuleDTO());
            //Act
            var response = sut.Detail(ruleUID);

            //Assert
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task SetGrantRetirementEligibilityAsync_Invalid_Test()
        {
            //Arrange.
            var dummyGrantRetirementEligibility = GetGrantRetirementEligibility();
            var companyPlanRuleService = Substitute.For<ICompanyPlanRuleService>();
            var sut = GenerateCompanyPlanRuleController(companyPlanRuleService);

            //Act.
            var response = await sut.SetGrantRetirementEligibilityAsync(dummyGrantRetirementEligibility);

            // Assert.
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);
        }

        private static GrantRetirementEligibilityDto GetGrantRetirementEligibility()
        {
            return new GrantRetirementEligibilityDto
            {
                GrantIds = new List<int> { 1, 2, 3 },
                IsAward = false,
                PlanId = 1
            };
        }

        private async Task<long> GetCompanyLevelPlanRuleAsync()
        {
            var ruleId = await Database.BS__EMS_COMPANY_RULE
                .Where(x => x.COMPANYID == COMPANY_ID && !x.BS__EMS_PLAN_COMPANY_RULE.Any())
                .Select(s => s.RULEUID)
                .FirstOrDefaultAsync();

            return ruleId;
        }

        private async Task<(string, string)> GetCompanyLevelPlanRuleWithPlanAsync()
        {
            var data = await Database.BS__EMS_COMPANY_RULE
                .Where(x => x.COMPANYID == COMPANY_ID && x.BS__EMS_PLAN_COMPANY_RULE.Any())
                .Select(s => new { ruleId = s.RULEUID, planNames = s.BS__EMS_PLAN_COMPANY_RULE.Select(x => x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME) })
                .FirstOrDefaultAsync();

            return data == default ? (string.Empty, string.Empty) : (data.ruleId.ToString(), string.Join(", ", data.planNames));
        }

        private CompanyPlanRuleController GenerateCompanyPlanRuleController(ICompanyPlanRuleService companyPlanRuleService = null)
        {
            string sUId = string.Empty;
            if (companyPlanRuleService == null)
            {
                sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
                SessionScaffolder.Setup(sUId, ROLE_ID, (int)COMPANY_ID);
            }
            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId) ?
                controllerContextGenerator.GenerateEmptyControllerContext() :
                controllerContextGenerator.GenerateControllerContext(sUId);

            var controller = new CompanyPlanRuleController(companyPlanRuleService ?? CompanyPlanRuleService)
            {
                ControllerContext = context
            };

            return controller;
        }

        public static IEnumerable<object[]> InvalidRules()
        {
            return Data().Select(d => new object[] { d });
            IEnumerable<string> Data()
            {
                // RuleId as string.
                yield return "RuleIdAsString";

                // RuleId as 0
                yield return default;

                // RuleId as empty String
                yield return string.Empty;

                // RuleId as null
                yield return default;
            }
        }


        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetCalculatedGrantREDate_Test()
        {
            // Arrange
            var grantRetirementEligibility = new GrantRetirementEligibilityDto
            {
                GrantIds = new List<int> { 9465203 },
                IsAward = false,
                PlanId = 22038
            };

            // Act
            var response = await _sut.GetCalculatedGrantREDate(grantRetirementEligibility);

            // Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetGrantTypes_Test()
        {
            // Act
            var response = _sut.GetGrantTypes();

            // Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetRules_Test()
        {
            // Act
            var response = _sut.GetRules();

            // Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetPlanRules_Test()
        {
            // Arrange
            int planId = 22038;

            // Act
            var response = _sut.GetPlanRules(planId);

            // Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task SavePlanRule_Test()
        {
            // Arrange
            var savePlanRuleDto = new PlanRuleAndSettingDTO
            {
                SavePlanRuleDTO = new SavePlanRuleDTO
                {
                    IsToRecalculate = true,
                    StockOptionPlanId = 22038
                },
                PlanRetirementEligibilitySettingDTO = new PlanRetirementEligibilitySettingDTO
                {
                    PlanId = 22038,
                    ConstantRatioOf = 12,
                    TranchesProRate = "All"
                }
            };

            // Act
            var response = await _sut.SavePlanRule(savePlanRuleDto);

            // Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task RecalculateCompanyRules_Test()
        {
            // Arrange
            var ruleUids = new long[] { 1 };

            // Act
            var response = await _sut.RecalculateCompanyRules(ruleUids);

            // Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task CreateRule_Test()
        {
            // Arrange
            var companyRuleDto = new CompanyRuleDTO
            {
                CompanyId = COMPANY_ID,
                RuleId = "test" + _random.Next(0, 100),
                ApplyToFRRE = true,
                ApplyToTaxationRE = true,
                AgeRangeTo = 80,
                AgeRangeFrom = 0,
                AgeRangeDerivation = 20,
                AgeRangeType = "Y",
                AgeRangeTypeDerivation = "Y",
                CompanyRuleGrantTypeMappings = new List<CompanyRuleGrantTypeMappingDTO>
                    {
                        new CompanyRuleGrantTypeMappingDTO
                        {
                            EMSAwardTypeID = 1,
                            AwardTypeName = "ISO",
                            RuleUID = 1
                        }
                    },
                ParticipantAttributes = new List<EquityHolderAttributeDTO>()
            };

            // Act
            var response = _sut.CreateRule(companyRuleDto);

            // Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task UpdateRule_Test()
        {
            // Arrange
            var ruleId = await GetCompanyLevelPlanRuleAsync();
            var companyRuleDto = new CompanyRuleDTO
            {
                CompanyId = COMPANY_ID,
                RuleUID = ruleId,
                RuleId = "test" + _random.Next(0, 100),
                ApplyToFRRE = true,
                ApplyToTaxationRE = true,
                AgeRangeTo = 80,
                AgeRangeFrom = 0,
                AgeRangeDerivation = 20,
                AgeRangeType = "Y",
                AgeRangeTypeDerivation = "Y",
                CompanyRuleGrantTypeMappings = new List<CompanyRuleGrantTypeMappingDTO>
                    {
                        new CompanyRuleGrantTypeMappingDTO
                        {
                            EMSAwardTypeID = 1,
                            AwardTypeName = "ISO",
                            RuleUID = 1
                        }
                    },
                ParticipantAttributes = new List<EquityHolderAttributeDTO>()
            };

            // Act
            var response = await _sut.UpdateRule(companyRuleDto);

            // Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

        }
    }
}



