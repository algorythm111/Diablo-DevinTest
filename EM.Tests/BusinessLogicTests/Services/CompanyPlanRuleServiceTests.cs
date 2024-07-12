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
            _companyPlanRuleRepo.DeleteCompanyLevelPlanRuleAsync(COMPANY_ID, _userId, idToDelete)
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
        public void CreateRule_ValidationFailure_IfCompanyIdIsEmpty_ThrowsValidationException()
        {
            // Arrange
            var ruleUID = Guid.NewGuid();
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
            Action act = () => service.CreateRule(companyRuleDto, _userId);
            act.Should().Throw<ValidationException>();
        }

        [Fact]
        public void CreateRule_ValidationFailure_IfRuleIdIsEmpty_ThrowsValidationException()
        {
            // Arrange
            var ruleUID = Guid.NewGuid();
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
            Action act = () => service.CreateRule(companyRuleDto, _userId);
            act.Should().Throw<ValidationException>();
        }


        [Fact]
        public void CreateRule_ValidationSuccess_CallsRepositoryMethod()
        {
            // Arrange
            var ruleUID = Guid.NewGuid();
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
            _companyPlanRuleRepo.CreateRule(companyRuleDto, _userId).Returns(new SaveResult<Guid>());
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = service.CreateRule(companyRuleDto, _userId);

            // Assert
            validatorResult.IsValid.Should().BeTrue();
            result.Should().NotBeNull();
            _companyPlanRuleRepo.Received(1).CreateRule(companyRuleDto, _userId);
        }

        [Fact]
        public void GetRule_ValidRuleId_ReturnsCompanyRuleDto()
        {
            // Arrange
            var ruleUid = Guid.Parse("0B800FDC6A3B7B4AB8C0862712D20991");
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
            var ruleUID = Guid.NewGuid();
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
            Func<Task> act = async () => await service.UpdateRule(companyRuleDto, _userId);
            await act.Should().ThrowAsync<ValidationException>();
        }

        [Fact]
        public async Task UpdateRule_ValidationFailure_IfCompanyIdIsEmpty_ThrowsValidationException()
        {
            // Arrange
            var ruleUID = Guid.NewGuid();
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
            Func<Task> act = async () => await service.UpdateRule(companyRuleDto, _userId);
            await act.Should().ThrowAsync<ValidationException>();
        }


        [Fact]
        public async Task UpdateRule_ValidationSuccess_CallsRepositoryMethod()
        {
            // Arrange
            var ruleUID = Guid.NewGuid();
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
            _companyPlanRuleRepo.UpdateRule(companyRuleDto, _userId).Returns(new SaveResult());
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = await service.UpdateRule(companyRuleDto, _userId);

            // Assert
            validatorResult.IsValid.Should().BeTrue();
            result.Should().NotBeNull();          
            await _companyPlanRuleRepo.Received(1).UpdateRule(companyRuleDto, _userId);
        }

        [Fact]
        public void GetPlanRules_ValidPlanId_ReturnsListOfPlanRuleDTOs()
        {
            // Arrange
            var planId = 1442884;
            _companyPlanRuleRepo.GetPlanRules(planId).Returns(new List<PlanRuleDTO>());
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = service.GetPlanRules(planId);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<List<PlanRuleDTO>>();
        }

        [Fact]
        public async Task SavePlanRuleAndRecalculate_ValidData_CallsRepositoryMethods()
        {
            // Arrange
            var savePlanRuleDto = new SavePlanRuleDTO
            {
                StockOptionPlanId = 1443125,
                IsToRecalculate = true,
                UpdatedRules = new List<PlanRuleDTO>(),
                RemovedRules = new List<PlanRuleDTO>(),
                NewRules = new List<PlanRuleDTO>()
            };
            var expectedCompanyId = 153600;
            var expectedUserId = 3821265;
            var expectedPlanId = savePlanRuleDto.StockOptionPlanId;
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
            var ruleUids = new[] { Guid.Parse("FD2BE685A1653C41A4F3E5734F2459D1"), Guid.Parse("D9E511F01256F14B87AD2300DC3C7EB8") };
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

            Guid? expectedRuleId = Guid.Parse("0B800FDC6A3B7B4AB8C0862712D20991");
            _companyPlanRuleRepo.GetCalculatedGrantREDate(planId, grantOrAwardId, isAward, isTaxRe)
            .Returns(Tuple.Create(expectedDate, expectedRuleId));
            _companyPlanRuleRepo.GetRuleId(Arg.Any<Guid>()).Returns("QARE120#@!");
            var service = new CompanyPlanRuleService(_companyPlanRuleRepo, _companyRuleValidationRepo);

            // Act
            var result = service.GetCalculatedGrantREDate(planId, grantOrAwardId, isAward, isTaxRe);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<GrantRetirementEligibilityRecalRuleMappingDTO>();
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
            _companyPlanRuleRepo.GetCalculatedGrantREDate(planId, grantOrAwardId, isAward, isTaxRe).ReturnsNull();
            _companyPlanRuleRepo.GetRuleId(Arg.Any<Guid>()).ReturnsNull();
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
            var savePlanRuleDto = new SavePlanRuleDTO
            {
                UpdatedRules = new List<PlanRuleDTO>(),
                RemovedRules = new List<PlanRuleDTO>(),
                NewRules = new List<PlanRuleDTO>()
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
            var savePlanRuleDto = new SavePlanRuleDTO
            {
                UpdatedRules = new List<PlanRuleDTO>(),
                RemovedRules = new List<PlanRuleDTO>(),
                NewRules = new List<PlanRuleDTO>(),
                StockOptionPlanId = 1443125,
                IsToRecalculate = true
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
            var savePlanRuleDto = new SavePlanRuleDTO
            {
                UpdatedRules = new List<PlanRuleDTO>(),
                RemovedRules = new List<PlanRuleDTO>(),
                NewRules = new List<PlanRuleDTO>(),
                StockOptionPlanId = 0,
                IsToRecalculate = false
            };
            var expectedCompanyId = 153600;
            var expectedUserId = 3821265;
            var expectedPlanId = savePlanRuleDto.StockOptionPlanId;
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
