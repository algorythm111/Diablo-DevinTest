using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Services;
using EM.Entities.Results;
using FluentAssertions;
using NSubstitute;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Services
{
    [Trait("TestCategory", "UnitTest")]
    public class CompanyPlanRuleServiceTests : BaseTest
    {
        private const string RuleNotFound = "Could not find the rule to delete.";
        private const string RuleCanNotBeDeleted = "Rule cannot be deleted.";
        private const string RuleAssociatedWithPlan = "Rule is linked to plan : {0} ";
        private const string PlanName = "MockStockOption";
        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly ICompanyPlanRuleRepository _companyPlanRuleRepo;
        private readonly int _userId;

        public CompanyPlanRuleServiceTests()
        {
            _companyPlanRuleRepo = Substitute.For<ICompanyPlanRuleRepository>();
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsync_Invalid_Test()
        {
            //Arrange.
            var idToDelete = Guid.Empty;
            var sut = CreateSubjectUnderTest(_companyPlanRuleRepo);

            // Mock
            _companyPlanRuleRepo.GetCompanyLevelPlanRuleAsync(Arg.Any<int>(), Arg.Any<Guid>()).Returns((Guid.Empty, string.Empty));

            // Act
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
        }

        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsync_AssociatedWithPlan_Test()
        {
            //Arrange.
            var idToDelete = Guid.NewGuid();
            var sut = CreateSubjectUnderTest(_companyPlanRuleRepo);

            // Mock
            _companyPlanRuleRepo.GetCompanyLevelPlanRuleAsync(Arg.Any<int>(), Arg.Any<Guid>()).Returns((idToDelete, PlanName));

            // Act
            var result = await sut.DeleteCompanyLevelPlanRuleAsync(COMPANY_ID, _userId, idToDelete);

            // Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(2);

            result.Errors[0]
                .Should()
                .BeEquivalentTo(RuleCanNotBeDeleted);

            result.Errors[1]
                .Should()
                .BeEquivalentTo(string.Format(RuleAssociatedWithPlan, PlanName));
        }

        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsync_Test()
        {
            //Arrange.
            var idToDelete = Guid.NewGuid();
            var sut = CreateSubjectUnderTest(_companyPlanRuleRepo);

            // Mock
            _companyPlanRuleRepo.GetCompanyLevelPlanRuleAsync(Arg.Any<int>(), Arg.Any<Guid>())
                .Returns((idToDelete, string.Empty));
            _companyPlanRuleRepo.DeleteCompanyLevelPlanRuleAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<Guid>())
                .Returns(new SaveResult());

            // Act
            var result = await sut.DeleteCompanyLevelPlanRuleAsync(COMPANY_ID, _userId, idToDelete);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        private static CompanyPlanRuleService CreateSubjectUnderTest(ICompanyPlanRuleRepository companyPlanRuleRepo = null, ICompanyRuleValidationRepository companyRuleValidationRepo = null, IPlanRuleValidationRepository planRuleValidationRepository = null)
        {
            return new CompanyPlanRuleService(companyPlanRuleRepo, companyRuleValidationRepo, planRuleValidationRepository);
        }
    }
}
