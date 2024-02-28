using EM.Entities;
using EM.Entities.Companies;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class CompanyPlanRuleRepositoryTests : BaseTest
    {
        private const string RuleNotFound = "Could not find the rule to delete.";
        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IOracleContext _dbContextMock;
        private readonly int _userId;

        public CompanyPlanRuleRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsync_Invalid_Test()
        {
            //Arrange.
            var idToDelete = Guid.NewGuid();
            _dbContextMock.WithMockData(x =>
                x.BS__EMS_Company_Rule, new BS__EMS_COMPANY_RULE());

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.DeleteCompanyLevelPlanRuleAsync(COMPANY_ID, _userId, idToDelete);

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
        public async Task DeleteCompanyLevelPlanRuleAsync_Test()
        {
            //Arrange.
            var companyPlanRuleId = Guid.NewGuid();
            _dbContextMock.WithMockData(x =>
                x.BS__EMS_Company_Rule, new BS__EMS_COMPANY_RULE
                {
                    RULEUID = companyPlanRuleId,
                    COMPANYID = COMPANY_ID,
                    ISDELETED = "N"
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.DeleteCompanyLevelPlanRuleAsync(COMPANY_ID, _userId, companyPlanRuleId);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            _dbContextMock.BS__EMS_Company_Rule.First().ISDELETED
                .Should()
                .BeEquivalentTo("Y");

            _dbContextMock.BS__EMS_Company_Rule.First().LASTMODUSERID
                .Should()
                .NotBeNull();

            _dbContextMock.BS__EMS_Company_Rule.First().LASTMODUSERID
                .Should()
                .Be(_userId);
        }

        private static CompanyPlanRuleRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new CompanyPlanRuleRepository(oracleContext);
        }
    }
}
