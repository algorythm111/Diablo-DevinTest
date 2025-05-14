using EM.BusinessLogic.Companies.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Services;
using EM.DTO.Awards;
using EM.DTO.Companies;
using EM.DTO.Plans;
using EM.Entities.Results;
using FluentAssertions;
using FluentValidation;
using NSubstitute;
using NSubstitute.ReturnsExtensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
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
        private const int USER_ID = 1;

        private readonly ICompanyPlanRuleRepository _companyPlanRuleRepo;
        private readonly ICompanyRuleValidationRepository _companyRuleValidationRepo;

        public CompanyPlanRuleServiceTests()
        {
            _companyPlanRuleRepo = Substitute.For<ICompanyPlanRuleRepository>();
            _companyRuleValidationRepo = Substitute.For<ICompanyRuleValidationRepository>();
        }

        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsync_Invalid_Test()
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_companyPlanRuleRepo);

            // Mock
            _companyPlanRuleRepo.GetCompanyLevelPlanRuleAsync(Arg.Any<int>(), Arg.Any<long>()).Returns((0, string.Empty));

            // Act
            var result = await sut.DeleteCompanyLevelPlanRuleAsync(COMPANY_ID, USER_ID, 0);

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
            var idToDelete = 1;
            var sut = CreateSubjectUnderTest(_companyPlanRuleRepo);

            // Mock
            _companyPlanRuleRepo.GetCompanyLevelPlanRuleAsync(Arg.Any<int>(), Arg.Any<long>()).Returns((idToDelete, PlanName));

            // Act
            var result = await sut.DeleteCompanyLevelPlanRuleAsync(COMPANY_ID, USER_ID, idToDelete);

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
            var idToDelete = 1;
            var sut = CreateSubjectUnderTest(_companyPlanRuleRepo);

            // Mock
            _companyPlanRuleRepo.GetCompanyLevelPlanRuleAsync(Arg.Any<int>(), Arg.Any<long>())
                .Returns((idToDelete, string.Empty));
            _companyPlanRuleRepo.DeleteCompanyLevelPlanRuleAsync(COMPANY_ID, USER_ID, idToDelete)
                .Returns(new SaveResult());

            // Act
            var result = await sut.DeleteCompanyLevelPlanRuleAsync(COMPANY_ID, USER_ID, idToDelete);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }
        [Fact]
        public void CreateRule_ValidationFailure_IfCompanyIdIsEmpty_ThrowsValidationException()
        {
            // Arrange
            var ruleUID = 1;
            var companyRuleDto = new CompanyRuleDTO
            {
                RuleUID = ruleUID,
                CompanyId = 0,
                RuleId = "",
                AgeRangeType = "Y",
                AgeRangeFrom = 20,
                AgeRangeTo = 60,
                YearsOfServiceType = "D",
                YearsOfServiceFrom = 1,
                YearsOfServiceTo = 99,
                GrantHoldingPeriodType = "D",
                GrantHoldingPeriodFrom = 1,
                GrantHoldingPeriodTo = 999,
                ApplyToFRRE = true,
                ApplyToTaxationRE = true,
                CompanyRuleGrantTypeMappings = new List<CompanyRuleGrantTypeMappingDTO>
            {
                new CompanyRuleGrantTypeMappingDTO
                {
                    EMSAwardTypeID = 1,
                    AwardTypeName = "ISO",
                    RuleUID = ruleUID
                }
            },
                ParticipantAttributes = new List<EquityHolderAttributeDTO>
            {
                new EquityHolderAttributeDTO
                {
                    ParticipantAttributeId = 784,
                    ParticipantAttributeValues = new List<string>
                    {
                        "Test",
                        "Test2"
                    }
                }
            },
                AgeRangeDerivation = 65,
                AgeRangeTypeDerivation = "Y",
                YearsOfServiceDerivation = 35,
                YearsOfServiceTypeDerivation = "Y",
                GrantHoldingPeriodDerivation = 35,
                GrantHoldingPeriodTypeDerivation = "Y",
                GrantDateSelectionType = null
            };
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act & Assert
            Action act = () => service.CreateRule(companyRuleDto, USER_ID);
            act.Should().Throw<ValidationException>();
        }

        [Fact]
        public void CreateRule_ValidationFailure_IfRuleIdIsEmpty_ThrowsValidationException()
        {
            // Arrange
            var ruleUID = 1;
            var companyRuleDto = new CompanyRuleDTO
            {
                RuleUID = ruleUID,
                CompanyId = 1,
                RuleId = "",
                AgeRangeType = "Y",
                AgeRangeFrom = 20,
                AgeRangeTo = 60,
                YearsOfServiceType = "D",
                YearsOfServiceFrom = 1,
                YearsOfServiceTo = 99,
                GrantHoldingPeriodType = "D",
                GrantHoldingPeriodFrom = 1,
                GrantHoldingPeriodTo = 999,
                ApplyToFRRE = true,
                ApplyToTaxationRE = true,
                CompanyRuleGrantTypeMappings = new List<CompanyRuleGrantTypeMappingDTO>
            {
                new CompanyRuleGrantTypeMappingDTO
                {
                    EMSAwardTypeID = 1,
                    AwardTypeName = "ISO",
                    RuleUID = ruleUID
                }
            },
                ParticipantAttributes = new List<EquityHolderAttributeDTO>
            {
                new EquityHolderAttributeDTO
                {
                    ParticipantAttributeId = 784,
                    ParticipantAttributeValues = new List<string>
                    {
                        "Test",
                        "Test2"
                    }
                }
            },
                AgeRangeDerivation = 65,
                AgeRangeTypeDerivation = "Y",
                YearsOfServiceDerivation = 35,
                YearsOfServiceTypeDerivation = "Y",
                GrantHoldingPeriodDerivation = 35,
                GrantHoldingPeriodTypeDerivation = "Y",
                GrantDateSelectionType = null
            };
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act & Assert
            Action act = () => service.CreateRule(companyRuleDto, USER_ID);
            act.Should().Throw<ValidationException>();
        }


        [Fact]
        public void CreateRule_ValidationSuccess_CallsRepositoryMethod()
        {
            // Arrange
            var ruleUID = 1;
            var companyRuleDto = new CompanyRuleDTO
            {
                RuleUID = ruleUID,
                CompanyId = COMPANY_ID,
                RuleId = "xUnitTest",
                AgeRangeType = "Y",
                AgeRangeFrom = 20,
                AgeRangeTo = 60,
                YearsOfServiceType = "D",
                YearsOfServiceFrom = 1,
                YearsOfServiceTo = 99,
                GrantHoldingPeriodType = "D",
                GrantHoldingPeriodFrom = 1,
                GrantHoldingPeriodTo = 999,
                ApplyToFRRE = true,
                ApplyToTaxationRE = true,
                CompanyRuleGrantTypeMappings = new List<CompanyRuleGrantTypeMappingDTO>
                {
                    new CompanyRuleGrantTypeMappingDTO
                    {
                        EMSAwardTypeID = 1,
                        AwardTypeName = "ISO",
                        RuleUID = ruleUID
                    }
                },
                ParticipantAttributes = new List<EquityHolderAttributeDTO>
                {
                    new EquityHolderAttributeDTO
                    {
                        ParticipantAttributeId = 784,
                        ParticipantAttributeValues = new List<string>
                        {
                            "Test",
                            "Test2"
                        }
                    }
                },
                AgeRangeDerivation = 65,
                AgeRangeTypeDerivation = "Y",
                YearsOfServiceDerivation = 35,
                YearsOfServiceTypeDerivation = "Y",
                GrantHoldingPeriodDerivation = 35,
                GrantHoldingPeriodTypeDerivation = "Y",
                GrantDateSelectionType = null
            };
            CompanyRuleValidator validator = new CompanyRuleValidator(_companyRuleValidationRepo);
            var validatorResult = validator.Validate(companyRuleDto);
            _companyPlanRuleRepo.CreateRule(companyRuleDto, USER_ID).Returns(new SaveResult<long>());
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = service.CreateRule(companyRuleDto, USER_ID);

            // Assert
            validatorResult.IsValid.Should().BeTrue();
            result.Should().NotBeNull();
            _companyPlanRuleRepo.Received(1).CreateRule(companyRuleDto, USER_ID);
        }

        [Fact]
        public void GetRule_ValidRuleId_ReturnsCompanyRuleDto()
        {
            // Arrange
            var ruleUid = long.Parse("2");
            _companyPlanRuleRepo.GetRule(ruleUid).Returns(new CompanyRuleDTO());
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = service.GetRule(ruleUid);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdateRule_ValidationFailure_IfRuleIdIsEmpty_ThrowsValidationException()
        {
            // Arrange
            var ruleUID = 1;
            var companyRuleDto = new CompanyRuleDTO
            {
                RuleUID = ruleUID,
                CompanyId = 1,
                RuleId = "",
                AgeRangeType = "Y",
                AgeRangeFrom = 20,
                AgeRangeTo = 60,
                YearsOfServiceType = "D",
                YearsOfServiceFrom = 1,
                YearsOfServiceTo = 99,
                GrantHoldingPeriodType = "D",
                GrantHoldingPeriodFrom = 1,
                GrantHoldingPeriodTo = 999,
                ApplyToFRRE = true,
                ApplyToTaxationRE = true,
                CompanyRuleGrantTypeMappings = new List<CompanyRuleGrantTypeMappingDTO>
            {
                new CompanyRuleGrantTypeMappingDTO
                {
                    EMSAwardTypeID = 1,
                    AwardTypeName = "ISO",
                    RuleUID = ruleUID
                }
            },
                ParticipantAttributes = new List<EquityHolderAttributeDTO>
            {
                new EquityHolderAttributeDTO
                {
                    ParticipantAttributeId = 784,
                    ParticipantAttributeValues = new List<string>
                    {
                        "Test",
                        "Test2"
                    }
                }
            },
                AgeRangeDerivation = 65,
                AgeRangeTypeDerivation = "Y",
                YearsOfServiceDerivation = 35,
                YearsOfServiceTypeDerivation = "Y",
                GrantHoldingPeriodDerivation = 35,
                GrantHoldingPeriodTypeDerivation = "Y",
                GrantDateSelectionType = null
            };
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act & Assert
            Func<Task> act = async () => await service.UpdateRule(companyRuleDto, USER_ID);
            await act.Should().ThrowAsync<ValidationException>();
        }

        [Fact]
        public async Task UpdateRule_ValidationFailure_IfCompanyIdIsEmpty_ThrowsValidationException()
        {
            // Arrange
            var ruleUID = 1;
            var companyRuleDto = new CompanyRuleDTO
            {
                RuleUID = ruleUID,
                CompanyId = 0,
                RuleId = "validrule3",
                AgeRangeType = "Y",
                AgeRangeFrom = 20,
                AgeRangeTo = 60,
                YearsOfServiceType = "D",
                YearsOfServiceFrom = 1,
                YearsOfServiceTo = 99,
                GrantHoldingPeriodType = "D",
                GrantHoldingPeriodFrom = 1,
                GrantHoldingPeriodTo = 999,
                ApplyToFRRE = true,
                ApplyToTaxationRE = true,
                CompanyRuleGrantTypeMappings = new List<CompanyRuleGrantTypeMappingDTO>
            {
                new CompanyRuleGrantTypeMappingDTO
                {
                    EMSAwardTypeID = 1,
                    AwardTypeName = "ISO",
                    RuleUID = ruleUID
                }
            },
                ParticipantAttributes = new List<EquityHolderAttributeDTO>
            {
                new EquityHolderAttributeDTO
                {
                    ParticipantAttributeId = 784,
                    ParticipantAttributeValues = new List<string>
                    {
                        "Test",
                        "Test2"
                    }
                }
            },
                AgeRangeDerivation = 65,
                AgeRangeTypeDerivation = "Y",
                YearsOfServiceDerivation = 35,
                YearsOfServiceTypeDerivation = "Y",
                GrantHoldingPeriodDerivation = 35,
                GrantHoldingPeriodTypeDerivation = "Y",
                GrantDateSelectionType = null
            };
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act & Assert
            Func<Task> act = async () => await service.UpdateRule(companyRuleDto, USER_ID);
            await act.Should().ThrowAsync<ValidationException>();
        }


        [Fact]
        public async Task UpdateRule_ValidationSuccess_CallsRepositoryMethod()
        {
            // Arrange
            var ruleUID = 1;
            var companyRuleDto = new CompanyRuleDTO
            {
                RuleUID = ruleUID,
                CompanyId = COMPANY_ID,
                RuleId = "validrule3",
                AgeRangeType = "Y",
                AgeRangeFrom = 20,
                AgeRangeTo = 60,
                YearsOfServiceType = "D",
                YearsOfServiceFrom = 1,
                YearsOfServiceTo = 99,
                GrantHoldingPeriodType = "D",
                GrantHoldingPeriodFrom = 1,
                GrantHoldingPeriodTo = 999,
                ApplyToFRRE = true,
                ApplyToTaxationRE = true,
                CompanyRuleGrantTypeMappings = new List<CompanyRuleGrantTypeMappingDTO>
                {
                    new CompanyRuleGrantTypeMappingDTO
                    {
                        EMSAwardTypeID = 1,
                        AwardTypeName = "ISO",
                        RuleUID = ruleUID
                    }
                },
                ParticipantAttributes = new List<EquityHolderAttributeDTO>
                {
                    new EquityHolderAttributeDTO
                    {
                        ParticipantAttributeId = 784,
                        ParticipantAttributeValues = new List<string>
                        {
                            "Test",
                            "Test2"
                        }
                    }
                },
                AgeRangeDerivation = 65,
                AgeRangeTypeDerivation = "Y",
                YearsOfServiceDerivation = 35,
                YearsOfServiceTypeDerivation = "Y",
                GrantHoldingPeriodDerivation = 35,
                GrantHoldingPeriodTypeDerivation = "Y",
                GrantDateSelectionType = null
            };
            CompanyRuleValidator validator = new CompanyRuleValidator(_companyRuleValidationRepo);
            var validatorResult = validator.Validate(companyRuleDto);
            _companyPlanRuleRepo.UpdateRule(companyRuleDto, USER_ID).Returns(new SaveResult());
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = await service.UpdateRule(companyRuleDto, USER_ID);

            // Assert
            validatorResult.IsValid.Should().BeTrue();
            result.Should().NotBeNull();
            await _companyPlanRuleRepo.Received(1).UpdateRule(companyRuleDto, USER_ID);
        }

        [Fact]
        public void GetPlanRules_ValidPlanId_ReturnsListOfPlanRuleDTOs()
        {
            // Arrange
            var planId = 1442884;
            _companyPlanRuleRepo.GetPlanRules(planId).Returns(new PlanSettingDTO());
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = service.GetPlanRules(planId);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<PlanSettingDTO>();
        }

        [Fact]
        public async Task SavePlanRuleAndRecalculate_ValidData_CallsRepositoryMethods()
        {
            // Arrange
            var savePlanRuleDto = new PlanRuleAndSettingDTO
            {
                SavePlanRuleDTO = new SavePlanRuleDTO
                {
                    StockOptionPlanId = 1443125,
                    IsToRecalculate = true,
                    UpdatedRules = new List<PlanRuleDTO>(),
                    RemovedRules = new List<PlanRuleDTO>(),
                    NewRules = new List<PlanRuleDTO>()
                }
            };
            var expectedCompanyId = 153600;
            var expectedUserId = 3821265;
            var expectedPlanId = savePlanRuleDto.SavePlanRuleDTO.StockOptionPlanId;
            var expectedResult = new SaveResult();
            var errors = new StringBuilder();

            _companyPlanRuleRepo.SavePlanRuleAndRecalculate(
                Arg.Any<List<PlanRuleDTO>>(),
                Arg.Any<List<PlanRuleDTO>>(),
                Arg.Any<List<PlanRuleDTO>>(),
                expectedCompanyId,
                expectedUserId,
                Arg.Any<StringBuilder>()
            ).Returns((Tuple.Create(true, errors)));

            _companyPlanRuleRepo.ReCalculateAll(expectedCompanyId, expectedPlanId).Returns(Task.CompletedTask);
            _companyPlanRuleRepo.InitiateRuleEngine(expectedPlanId, expectedCompanyId, expectedUserId).Returns(await Task.FromResult(expectedResult));
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = await service.SavePlanRuleAndRecalculate(savePlanRuleDto, expectedCompanyId, expectedUserId);

            // Assert
            result.Should().NotBeNull();
            result.Should().Be(expectedResult);
            await _companyPlanRuleRepo.Received(1).SavePlanRuleAndRecalculate(
                Arg.Any<List<PlanRuleDTO>>(),
                Arg.Any<List<PlanRuleDTO>>(),
                Arg.Any<List<PlanRuleDTO>>(),
                expectedCompanyId,
                expectedUserId,
                Arg.Any<StringBuilder>()
            );
            await _companyPlanRuleRepo.Received(1).ReCalculateAll(expectedCompanyId, expectedPlanId);
            await _companyPlanRuleRepo.Received(1).InitiateRuleEngine(expectedPlanId, expectedCompanyId, expectedUserId);
        }


        [Fact]
        public async Task RecalculateCompanyRules_ValidData_CallsRepositoryMethod()
        {
            // Arrange
            var companyId = 153600;
            var userId = 3821265;
            var ruleUids = new[] { long.Parse("1"), long.Parse("2") };
            var expectedResult = new SaveResult();
            _companyPlanRuleRepo.RecalculateCompanyRules(companyId, userId, ruleUids).Returns(expectedResult);
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = await service.RecalculateCompanyRules(companyId, userId, ruleUids);

            // Assert
            result.Should().NotBeNull();
            result.Should().Be(expectedResult);
            await _companyPlanRuleRepo.Received(1).RecalculateCompanyRules(companyId, userId, ruleUids);
        }

        [Fact]
        public void GetCalculatedGrantREDate_ValidData_ReturnsGrantRERecalRuleMappingDTO()
        {
            // Arrange
            var planId = 1442884;
            var grantOrAwardId = 10504910;
            var isAward = false;
            var isTaxRe = false;
            DateTime? expectedDate;
            string dateString = "2043/07/29 12:00:00";
            string format = "yyyy/MM/dd HH:mm:ss";
            DateTime parsedDate;

            if (DateTime.TryParseExact(dateString, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
            {
                expectedDate = parsedDate;
            }
            else
            {
                // Handle parsing failure
                expectedDate = null;
            }

            long? expectedRuleId = long.Parse("1");
            _companyPlanRuleRepo.GetCalculatedGrantREDate(planId, grantOrAwardId, isAward, isTaxRe)
            .Returns(Tuple.Create(expectedDate, expectedRuleId));
            _companyPlanRuleRepo.GetRuleId(Arg.Any<long>()).Returns("QARE120#@!");
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = service.GetCalculatedGrantREDate(planId, grantOrAwardId, isAward, isTaxRe);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<GrantRetirementEligibilityRecalRuleMappingDTO>();
            _companyPlanRuleRepo.Received(1).GetCalculatedGrantREDate(planId, grantOrAwardId, isAward, isTaxRe);
            _companyPlanRuleRepo.Received(1).GetRuleId(Arg.Any<long>());
        }

        [Fact]
        public void GetCalculatedGrantREDate_InvalidData_ReturnsGrantRERecalRuleMappingDTO()
        {
            // Arrange
            var planId = 1442884;
            var grantOrAwardId = 10504891;
            var isAward = false;
            var isTaxRe = false;
            _companyPlanRuleRepo.GetCalculatedGrantREDate(planId, grantOrAwardId, isAward, isTaxRe).ReturnsNull();
            _companyPlanRuleRepo.GetRuleId(Arg.Any<long>()).ReturnsNull();
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = service.GetCalculatedGrantREDate(planId, grantOrAwardId, isAward, isTaxRe);

            // Assert
            result.Should().BeOfType<GrantRetirementEligibilityRecalRuleMappingDTO>();
        }

        [Fact]
        public async Task SavePlanRule_ValidData_CallsRepositoryMethods()
        {
            // Arrange
            var savePlanRuleDto = new PlanRuleAndSettingDTO
            {
                SavePlanRuleDTO = new SavePlanRuleDTO()
                {
                    UpdatedRules = new List<PlanRuleDTO>(),
                    RemovedRules = new List<PlanRuleDTO>(),
                    NewRules = new List<PlanRuleDTO>()
                }
            };
            var expectedCompanyId = 153600;
            var expectedUserId = 3821265;
            var errors = new StringBuilder();

            _companyPlanRuleRepo.SavePlanRuleAndRecalculate(
                Arg.Any<List<PlanRuleDTO>>(),
                Arg.Any<List<PlanRuleDTO>>(),
                Arg.Any<List<PlanRuleDTO>>(),
                expectedCompanyId,
                expectedUserId,
                Arg.Any<StringBuilder>()
            ).Returns((Tuple.Create(true, errors)));

            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = await service.SavePlanRule(savePlanRuleDto, expectedCompanyId, expectedUserId);

            // Assert
            result.Should().BeNull();
            await _companyPlanRuleRepo.Received(1).SavePlanRuleAndRecalculate(
                Arg.Any<List<PlanRuleDTO>>(),
                Arg.Any<List<PlanRuleDTO>>(),
                Arg.Any<List<PlanRuleDTO>>(),
                expectedCompanyId,
                expectedUserId,
                Arg.Any<StringBuilder>()
            );
        }

        [Fact]
        public async Task SavePlanRuleAndRecalculate_ValidationFailure_ReturnsErrorResult()
        {
            // Arrange
            var savePlanRuleDto = new PlanRuleAndSettingDTO
            {
                SavePlanRuleDTO = new SavePlanRuleDTO()
                {
                    UpdatedRules = new List<PlanRuleDTO>(),
                    RemovedRules = new List<PlanRuleDTO>(),
                    NewRules = new List<PlanRuleDTO>(),
                    StockOptionPlanId = 1443125,
                    IsToRecalculate = true
                }
            };
            var expectedCompanyId = 153600;
            var expectedUserId = 3821265;
            var errors = new StringBuilder("Validation error");

            _companyPlanRuleRepo.SavePlanRuleAndRecalculate(
                Arg.Any<List<PlanRuleDTO>>(),
                Arg.Any<List<PlanRuleDTO>>(),
                Arg.Any<List<PlanRuleDTO>>(),
                expectedCompanyId,
                expectedUserId,
                Arg.Any<StringBuilder>()
            ).Returns(Task.FromResult(Tuple.Create(false, errors)));

            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = await service.SavePlanRuleAndRecalculate(savePlanRuleDto, expectedCompanyId, expectedUserId);

            // Assert
            result.Should().NotBeNull();
            result.Successful.Should().BeFalse();
            result.Errors.Should().NotBeNull();
        }

        [Fact]
        public async Task SavePlanRuleAndRecalculate_NoRulesToUpdate_ReturnsErrorResult()
        {
            // Arrange
            var savePlanRuleDto = new PlanRuleAndSettingDTO
            {
                SavePlanRuleDTO = new SavePlanRuleDTO()
                {
                    UpdatedRules = new List<PlanRuleDTO>(),
                    RemovedRules = new List<PlanRuleDTO>(),
                    NewRules = new List<PlanRuleDTO>(),
                    StockOptionPlanId = 0,
                    IsToRecalculate = false
                }
            };
            var expectedCompanyId = 153600;
            var expectedUserId = 3821265;
            var expectedPlanId = savePlanRuleDto.SavePlanRuleDTO.StockOptionPlanId;
            var errors = new StringBuilder();

            _companyPlanRuleRepo.SavePlanRuleAndRecalculate(
                Arg.Any<List<PlanRuleDTO>>(),
                Arg.Any<List<PlanRuleDTO>>(),
                Arg.Any<List<PlanRuleDTO>>(),
                expectedCompanyId,
                expectedUserId,
                Arg.Any<StringBuilder>()
            ).Returns((Tuple.Create(true, errors)));

            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = await service.SavePlanRuleAndRecalculate(savePlanRuleDto, expectedCompanyId, expectedUserId);

            // Assert
            result.Should().NotBeNull();
            result.Successful.Should().BeFalse();
            result.Errors.Should().Contain("No Change in rules and priorities detected to save.");
        }

        private static CompanyPlanRuleService CreateSubjectUnderTest(ICompanyPlanRuleRepository companyPlanRuleRepo = null, ICompanyRuleValidationRepository companyRuleValidationRepo = null)
        {
            return new CompanyPlanRuleService(companyPlanRuleRepo, companyRuleValidationRepo);
        }
    }
}
