using EM.Entities;
using EM.Entities.Companies;
using EM.Entities.Plans;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class CompanyPlanRuleRepositoryTests : BaseTest
    {
        private const string RuleNotFound = "Could not find the rule(s) to delete.";
        private const string RuleAssociatedWithPlan = "RE rule is linked to {0} plan.";
        private const string PlanName = "MockStockOption";

        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IOracleContext _dbContextMock;
        public CompanyPlanRuleRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
        }

        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsync_Invalid_Test()
        {
            //Arrange.
            var idToDelete = new Guid[] { Guid.NewGuid() };
            _dbContextMock.WithMockData(x =>
                x.BS__EMS_Company_Rule, new BS__EMS_Company_Rule());

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.DeleteCompanyLevelPlanRuleAsync(COMPANY_ID, idToDelete);

            // Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .BeGreaterThan(0);

            result.Errors.SelectMany(s => s)
                .Should()
                .BeEquivalentTo(RuleNotFound);

            _dbContextMock.BS__EMS_Company_Rule.First().ISDELETED
                .Should()
                .BeNull();
        }

        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsync_AssociatedWithPlan_Test()
        {
            //Arrange.
            var companyPlanRuleId = Guid.NewGuid();
            var idToDelete = new Guid[] { companyPlanRuleId };
            _dbContextMock.WithMockData(x =>
                x.BS__EMS_Company_Rule, new BS__EMS_Company_Rule
                {
                    RULEUID = companyPlanRuleId,
                    COMPANYID = COMPANY_ID,
                    ISDELETED = "N",
                    BS__EMS_Plan_Company_Rules = new List<BS__EMS_Plan_Company_Rule>
                {
                    new BS__EMS_Plan_Company_Rule
                    {
                        BS__EMS_STOCK_OPTION_PLAN=new BS__EMS_STOCK_OPTION_PLAN
                        {
                            STOCKOPTIONPLANNAME=PlanName
                        }
                    }
                }
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.DeleteCompanyLevelPlanRuleAsync(COMPANY_ID, idToDelete);

            // Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .BeGreaterThan(0);

            result.Errors.SelectMany(s => s)
                .Should()
                .BeEquivalentTo(string.Format(RuleAssociatedWithPlan, PlanName));

            _dbContextMock.BS__EMS_Company_Rule.First().ISDELETED
                .Should()
                .BeEquivalentTo("N");
        }

        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsync_Test()
        {
            //Arrange.
            var companyPlanRuleId = Guid.NewGuid();
            var idToDelete = new Guid[] { companyPlanRuleId };
            _dbContextMock.WithMockData(x =>
                x.BS__EMS_Company_Rule, new BS__EMS_Company_Rule
                {
                    RULEUID = companyPlanRuleId,
                    COMPANYID = COMPANY_ID,
                    ISDELETED = "N"
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.DeleteCompanyLevelPlanRuleAsync(COMPANY_ID, idToDelete);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            _dbContextMock.BS__EMS_Company_Rule.First().ISDELETED
                .Should()
                .BeEquivalentTo("Y");
        }

        private static CompanyPlanRuleRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new CompanyPlanRuleRepository(oracleContext);
        }
    }
}
