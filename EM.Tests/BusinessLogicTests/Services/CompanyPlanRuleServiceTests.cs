using EM.BusinessLogic.Companies.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Services;
using EM.DTO.Awards;
using EM.DTO.Companies;
using EM.DTO.Plans;
using EM.Entities.Repositories.Validation;
using EM.Entities.Results;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ReturnsExtensions;
using System;
using System.Collections.Generic;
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
        private readonly ICompanyRuleValidationRepository _companyRuleValidationRepo;

        public CompanyPlanRuleServiceTests()
        {
            _companyPlanRuleRepo = Substitute.For<ICompanyPlanRuleRepository>();
            _companyRuleValidationRepo = Substitute.For<ICompanyRuleValidationRepository>();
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
        [Fact]
        public void CreateRule_ValidationFailure_ReturnsErrorResult()
        {
            // Arrange
            var companyRuleDto = new CompanyRuleDTO();
            var validationResult = new FluentValidation.Results.ValidationResult(new[] { new FluentValidation.Results.ValidationFailure("Property", "Error message") });
            CompanyRuleValidator validator = new CompanyRuleValidator(_companyRuleValidationRepo);
            validator.Validate(Arg.Any<CompanyRuleDTO>()).Returns(validationResult);
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = service.CreateRule(companyRuleDto, _userId);

            // Assert
            result.Should().NotBeNull();
            result.Successful.Should().BeFalse();
        }

        [Fact]
        public void CreateRule_ValidationSuccess_CallsRepositoryMethod()
        {
            // Arrange
            var companyRuleDto = new CompanyRuleDTO();
            var validationResult = new FluentValidation.Results.ValidationResult();
            CompanyRuleValidator validator = new CompanyRuleValidator(_companyRuleValidationRepo);
            validator.Validate(Arg.Any<CompanyRuleDTO>()).Returns(validationResult);
            _companyPlanRuleRepo.CreateRule(Arg.Any<CompanyRuleDTO>(), _userId).Returns(new SaveResult<Guid>());
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = service.CreateRule(companyRuleDto, _userId);

            // Assert
            result.Should().NotBeNull();
            validator.Received(1).Validate(companyRuleDto);
            _companyPlanRuleRepo.Received(1).CreateRule(companyRuleDto, _userId);
        }

        [Fact]
        public void GetRule_ValidRuleId_ReturnsCompanyRuleDto()
        {
            // Arrange
            var ruleUid = Guid.Parse("0B800FDC6A3B7B4AB8C0862712D20991");
            var expectedDto = Arg.Any<CompanyRuleDTO>();
            _companyPlanRuleRepo.GetRule(ruleUid).Returns(expectedDto);
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = service.GetRule(ruleUid);

            // Assert
            result.Should().Be(expectedDto);
        }

        [Fact]
        public async Task UpdateRule_ValidationFailure_ReturnsErrorResult()
        {
            // Arrange
            var companyRuleDto = new CompanyRuleDTO();
            var validationResult = new FluentValidation.Results.ValidationResult(new[] { new FluentValidation.Results.ValidationFailure("Property", "Error message") });
            CompanyRuleValidator validator = new CompanyRuleValidator(_companyRuleValidationRepo);
            validator.Validate(Arg.Any<CompanyRuleDTO>()).Returns(validationResult);
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = await service.UpdateRule(companyRuleDto, _userId);

            // Assert
            result.Should().NotBeNull();
            result.Successful.Should().BeFalse();
        }

        [Fact]
        public async Task UpdateRule_ValidationSuccess_CallsRepositoryMethod()
        {
            // Arrange
            var companyRuleDto = new CompanyRuleDTO();
            var validationResult = new FluentValidation.Results.ValidationResult();
            CompanyRuleValidator validator = new CompanyRuleValidator(_companyRuleValidationRepo);
            validator.Validate(Arg.Any<CompanyRuleDTO>()).Returns(validationResult);
            _companyPlanRuleRepo.UpdateRule(Arg.Any<CompanyRuleDTO>(), _userId).Returns(new SaveResult());
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = await service.UpdateRule(companyRuleDto, _userId);

            // Assert
            result.Should().NotBeNull();
            validator.Received(1).Validate(companyRuleDto);
            _companyPlanRuleRepo.Received(1).UpdateRule(companyRuleDto, _userId);
        }

        [Fact]
        public async Task GetPlanRules_ValidPlanId_ReturnsListOfPlanRuleDTOs()
        {
            // Arrange
            var planId = 1442884;
            var expectedPlanRules = Arg.Any<List<PlanRuleDTO>>();
            _companyPlanRuleRepo.GetPlanRules(planId).Returns(expectedPlanRules);
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = service.GetPlanRules(planId);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedPlanRules);
        }

        [Fact]
        public async Task SavePlanRuleAndRecalculate_ValidData_CallsRepositoryMethods()
        {
            // Arrange
            var savePlanRuleDto = new SavePlanRuleDTO();
            var expectedCompanyId = 153600;
            var expectedUserId = 3821265;
            var expectedPlanId = 1443125;
            var expectedResult = new SaveResult();
            _companyPlanRuleRepo.UpdateGrantRule(Arg.Any<List<PlanRuleDTO>>(), expectedCompanyId, expectedUserId, true).Returns(expectedResult);
            _companyPlanRuleRepo.UpdateGrantRule(Arg.Any<List<PlanRuleDTO>>(), expectedCompanyId, expectedUserId, false).Returns(expectedResult);
            _companyPlanRuleRepo.AddRule(Arg.Any<List<PlanRuleDTO>>(), expectedUserId).Returns(expectedResult);
            _companyPlanRuleRepo.ReCalculateAll(expectedCompanyId, expectedPlanId).Returns(Task.CompletedTask);
            _companyPlanRuleRepo.InitiateRuleEngine(expectedPlanId, expectedCompanyId, expectedUserId, true).Returns(expectedResult);
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = await service.SavePlanRuleAndRecalculate(savePlanRuleDto, expectedCompanyId, expectedUserId);

            // Assert
            result.Should().NotBeNull();
            result.Should().Be(expectedResult);
            _companyPlanRuleRepo.Received(1).UpdateGrantRule(Arg.Any<List<PlanRuleDTO>>(), expectedCompanyId, expectedUserId, true);
            _companyPlanRuleRepo.Received(1).UpdateGrantRule(Arg.Any<List<PlanRuleDTO>>(), expectedCompanyId, expectedUserId, false);
            _companyPlanRuleRepo.Received(1).AddRule(Arg.Any<List<PlanRuleDTO>>(), expectedUserId);
            _companyPlanRuleRepo.Received(1).ReCalculateAll(expectedCompanyId, expectedPlanId);
            _companyPlanRuleRepo.Received(1).InitiateRuleEngine(expectedPlanId, expectedCompanyId, expectedUserId, true);
        }

        [Fact]
        public async Task RecalculateCompanyRules_ValidData_CallsRepositoryMethod()
        {
            // Arrange
            var companyId = 153600;
            var userId = 3821265;
            var ruleUids = new[] { Guid.Parse("FD2BE685A1653C41A4F3E5734F2459D1"), Guid.Parse("D9E511F01256F14B87AD2300DC3C7EB8") };
            var expectedResult = new SaveResult();
            _companyPlanRuleRepo.RecalculateCompanyRules(companyId, userId, ruleUids).Returns(expectedResult);
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = await service.RecalculateCompanyRules(companyId, userId, ruleUids);

            // Assert
            result.Should().NotBeNull();
            result.Should().Be(expectedResult);
            _companyPlanRuleRepo.Received(1).RecalculateCompanyRules(companyId, userId, ruleUids);
        }

        [Fact]
        public void GetCalculatedGrantREDate_ValidData_ReturnsGrantRERecalRuleMappingDTO()
        {
            // Arrange
            var planId = 1442884;
            var grantOrAwardId = 10504910; 
            var isAward = false;
            var isTaxRe = false;
            var expectedGrantRERecalRule = new GrantRERecalRuleMappingDTO();
            DateTime? expectedDate = DateTime.Parse("29-07-2043");
            Guid? expectedRuleId = Guid.Parse("0B800FDC6A3B7B4AB8C0862712D20991");
            _companyPlanRuleRepo.GetCalculatedGrantREDate(planId, grantOrAwardId, isAward, isTaxRe)
            .Returns(Tuple.Create(expectedDate, expectedRuleId));
            _companyPlanRuleRepo.GetRuleId(Arg.Any<Guid>()).Returns("QARE120#@!");
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = service.GetCalculatedGrantREDate(planId, grantOrAwardId, isAward, isTaxRe);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedGrantRERecalRule);
            _companyPlanRuleRepo.Received(1).GetCalculatedGrantREDate(planId, grantOrAwardId, isAward, isTaxRe);
            _companyPlanRuleRepo.Received(1).GetRuleId(Arg.Any<Guid>());
        }

        [Fact]
        public void GetCalculatedGrantREDate_InvalidData_ReturnsGrantRERecalRuleMappingDTO()
        {
            // Arrange
            var planId = 1442884;
            var grantOrAwardId = 10504891;
            var isAward = false;
            var isTaxRe = false;
            var expectedGrantRERecalRule = new GrantRERecalRuleMappingDTO();
            _companyPlanRuleRepo.GetCalculatedGrantREDate(planId, grantOrAwardId, isAward, isTaxRe).ReturnsNull();
            _companyPlanRuleRepo.GetRuleId(Arg.Any<Guid>()).ReturnsNull();
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = service.GetCalculatedGrantREDate(planId, grantOrAwardId, isAward, isTaxRe);

            // Assert
            result.Should().BeNull();
        }

        private static CompanyPlanRuleService CreateSubjectUnderTest(ICompanyPlanRuleRepository companyPlanRuleRepo = null, ICompanyRuleValidationRepository companyRuleValidationRepo = null)
        {
            return new CompanyPlanRuleService(companyPlanRuleRepo, companyRuleValidationRepo);
        }
    }
}
