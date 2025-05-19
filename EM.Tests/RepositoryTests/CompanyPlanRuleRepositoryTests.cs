using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.DTO.Companies;
using EM.Entities;
using EM.Entities.Awards;
using EM.Entities.Companies;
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
        private const string RuleNotFound = "Could not find the rule to delete.";
        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const decimal PARTICIPANTATTRIBUTEID = 1;
        private const int USER_ID = 1;

        private readonly IOracleContext _dbContextMock;
        private readonly ICompanyPlanRuleRepository _companyPlanRuleRepositoryMock;

        public CompanyPlanRuleRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _companyPlanRuleRepositoryMock = Substitute.For<ICompanyPlanRuleRepository>();
        }

        [Fact]
        public async Task DeleteCompanyLevelPlanRuleAsync_Invalid_Test()
        {
            //Arrange.

            _dbContextMock.WithMockData(x =>
                x.BS__EMS_COMPANY_RULE, new BS__EMS_COMPANY_RULE());

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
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
        public async Task DeleteCompanyLevelPlanRuleAsync_Test()
        {
            //Arrange.
            var companyPlanRuleId = 1;
            _dbContextMock.WithMockData(x =>
                x.BS__EMS_COMPANY_RULE, new BS__EMS_COMPANY_RULE
                {
                    RULEUID = companyPlanRuleId,
                    COMPANYID = COMPANY_ID
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.DeleteCompanyLevelPlanRuleAsync(COMPANY_ID, USER_ID, companyPlanRuleId);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();
        }

        [Fact]
        public void GetRule_Test()
        {
            //Arrange
            var ruleUID = 1;
            _dbContextMock.WithMockData(x =>
                x.BS__EMS_COMPANY_RULE, new BS__EMS_COMPANY_RULE
                {
                    RULEUID = ruleUID,
                    COMPANYID = COMPANY_ID,
                    RULEID = "validrule3",
                    AGERANGETYPE = "Y",
                    AGERANGEFROM = 20,
                    AGERANGETO = 60,
                    GRANTDATE = DateTime.Now,
                    YEARSOFSERVICETYPE = "D",
                    YEARSOFSERVICEFROM = 1,
                    YEARSOFSERVICETO = 99,
                    GRANTHOLDINGPERIODTYPE = "D",
                    GRANTHOLDINGPERIODFROM = 1,
                    GRANTHOLDINGPERIODTO = 999,
                    APPLYTOFRRE = "true",
                    APPLYTOTAXATIONRE = "true",
                    BS__EMS_RULE_GRANT_TYPE_MAPPING = new List<BS__EMS_RULE_GRANT_TYPE_MAPPING>
                {
                    new BS__EMS_RULE_GRANT_TYPE_MAPPING
                    {

                        EMSAWARDTYPEID = 1,
                        RULEUID = ruleUID
                    }
                },
                    BS__EMS_RULE_PA_MAPPING = new List<BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING>
                {
                    new BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING
                    {
                        EQUITYHOLDERATTRIBUTEID = 784,
                        EQUITYHOLDERATTRIBUTEVALUE = "Test"
                    }
                },
                    AGERANGEDERIVATION = 65,
                    AGERANGETYPEDERIVATION = "Y",
                    YEARSOFSERVICEDERIVATION = 35,
                    YEARSOFSERVICETYPEDERIVATION = "Y",
                    GRANTHOLDINGPERIODDERIVATION = 35,
                    GRANTHOLDINGPERIODTYPEDERIVATION = "Y",
                    GRANTDATESELECTIONTYPE = null
                });

            _dbContextMock.WithMockData(x =>
                x.BS__EMS_RULE_GRANT_TYPE_MAPPING, new List<BS__EMS_RULE_GRANT_TYPE_MAPPING>
                {
                    new BS__EMS_RULE_GRANT_TYPE_MAPPING
                    {

                        EMSAWARDTYPEID = 1,
                        RULEUID = ruleUID
                    }
                });

            _dbContextMock.WithMockData(x =>
                x.BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING, new List<BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING>
                {
                    new BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING
                    {
                        EQUITYHOLDERATTRIBUTEID = 784,
                        EQUITYHOLDERATTRIBUTEVALUE = "Test"
                    }
                });

            _dbContextMock.WithMockData(x =>
            x.EMS_AWARD_TYPES, new List<EMS_AWARD_TYPE>
            {
                new EMS_AWARD_TYPE
                {
                    EMSAWARDTYPEID = 1,
                    SECONDARYCODE = "Test"
                }
            });

            _dbContextMock.WithMockData(x =>
            x.EMS_EQUITYHOLDER_ATTRIBUTE, new Entities.EquityHolderAttribute.EMS_EQUITYHOLDER_ATTRIBUTE
            {
                ID = 784,
                ATTRIBUTENAME = "TestName",
            });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = sut.GetRule(ruleUID);

            // Assert.
            result.Should().NotBeNull();
        }

        [Fact]
        public void GetRules_Test()
        {
            //Arrange
            var ruleUID = 1;
            _dbContextMock.WithMockData(x =>
                x.BS__EMS_COMPANY_RULE, new BS__EMS_COMPANY_RULE
                {
                    RULEUID = ruleUID,
                    COMPANYID = COMPANY_ID,
                    RULEID = "validrule3",
                    AGERANGETYPE = "Y",
                    AGERANGEFROM = 20,
                    AGERANGETO = 60,
                    GRANTDATE = DateTime.Now,
                    YEARSOFSERVICETYPE = "D",
                    YEARSOFSERVICEFROM = 1,
                    YEARSOFSERVICETO = 99,
                    GRANTHOLDINGPERIODTYPE = "D",
                    GRANTHOLDINGPERIODFROM = 1,
                    GRANTHOLDINGPERIODTO = 999,
                    APPLYTOFRRE = "true",
                    APPLYTOTAXATIONRE = "true",
                    BS__EMS_RULE_GRANT_TYPE_MAPPING = new List<BS__EMS_RULE_GRANT_TYPE_MAPPING>
                {
                    new BS__EMS_RULE_GRANT_TYPE_MAPPING
                    {

                        EMSAWARDTYPEID = 1,
                        RULEUID = ruleUID
                    }
                },
                    BS__EMS_RULE_PA_MAPPING = new List<BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING>
                {
                    new BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING
                    {
                        EQUITYHOLDERATTRIBUTEID = 784,
                        EQUITYHOLDERATTRIBUTEVALUE = "Test"
                    }
                },
                    AGERANGEDERIVATION = 65,
                    AGERANGETYPEDERIVATION = "Y",
                    YEARSOFSERVICEDERIVATION = 35,
                    YEARSOFSERVICETYPEDERIVATION = "Y",
                    GRANTHOLDINGPERIODDERIVATION = 35,
                    GRANTHOLDINGPERIODTYPEDERIVATION = "Y",
                    GRANTDATESELECTIONTYPE = null
                });

            _dbContextMock.WithMockData(x =>
                x.BS__EMS_RULE_GRANT_TYPE_MAPPING, new List<BS__EMS_RULE_GRANT_TYPE_MAPPING>
                {
                    new BS__EMS_RULE_GRANT_TYPE_MAPPING
                    {

                        EMSAWARDTYPEID = 1,
                        RULEUID = ruleUID
                    }
                });

            _dbContextMock.WithMockData(x =>
                x.BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING, new List<BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING>
                {
                    new BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING
                    {
                        EQUITYHOLDERATTRIBUTEID = 784,
                        EQUITYHOLDERATTRIBUTEVALUE = "Test"
                    }
                });

            _dbContextMock.WithMockData(x =>
            x.EMS_AWARD_TYPES, new List<EMS_AWARD_TYPE>
            {
                new EMS_AWARD_TYPE
                {
                    EMSAWARDTYPEID = 1,
                    SECONDARYCODE = "Test"
                }
            });

            _dbContextMock.WithMockData(x =>
            x.EMS_EQUITYHOLDER_ATTRIBUTE, new Entities.EquityHolderAttribute.EMS_EQUITYHOLDER_ATTRIBUTE
            {
                ID = 784,
                ATTRIBUTENAME = "TestName",
            });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = sut.GetRules(COMPANY_ID);

            // Assert.
            result.Should().NotBeNull();
        }

        [Fact]
        public void CreateRule_Test()
        {
            //Arrange
            var ruleUID = 1;
            var CompanyRuleDto = new CompanyRuleDTO
            {
                RuleUID = ruleUID,
                CompanyId = COMPANY_ID,
                RuleId = "xUnitTest909",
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

            _companyPlanRuleRepositoryMock.CreateRule(Arg.Any<CompanyRuleDTO>(), Arg.Any<int>()).ReturnsForAnyArgs(ci =>
            {
                var saveResult = Substitute.For<ISaveResult<long>>();
                try
                {
                    var CompanyRuleDTOdb = new BS__EMS_COMPANY_RULE();
                    saveResult.CreatedIds.Returns(new List<long> { CompanyRuleDTOdb.RULEUID });
                    saveResult.Errors.Returns(new List<string>());
                    saveResult.Messages.Returns(new List<string>());
                    saveResult.RecordsChanged.Returns(1);
                    saveResult.Successful.Returns(true);
                    saveResult.Warnings.Returns(new List<string>());
                }
                catch (Exception)
                {
                    saveResult.Successful.Returns(false);
                }
                return saveResult;
            });

            // Act
            var result = _companyPlanRuleRepositoryMock.CreateRule(CompanyRuleDto, USER_ID);

            // Assert.
            _companyPlanRuleRepositoryMock.Received(1).CreateRule(CompanyRuleDto, USER_ID);
        }

        [Fact]
        public void UpdateRule_Test()
        {
            //Arrange
            var ruleUID = 1;
            var CompanyRuleDto = new CompanyRuleDTO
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

            _companyPlanRuleRepositoryMock.UpdateRule(Arg.Any<CompanyRuleDTO>(), Arg.Any<int>()).ReturnsForAnyArgs(ci =>
            {
                var saveResult = Substitute.For<ISaveResult>();
                try
                {
                    var CompanyRuleDTOdb = new BS__EMS_COMPANY_RULE();
                    saveResult.Errors.Returns(new List<string>());
                    saveResult.Messages.Returns(new List<string>());
                    saveResult.RecordsChanged.Returns(1);
                    saveResult.Successful.Returns(true);
                    saveResult.Warnings.Returns(new List<string>());
                }
                catch (Exception)
                {
                    saveResult.Successful.Returns(false);
                }
                return saveResult;
            });

            // Act
            var result = _companyPlanRuleRepositoryMock.UpdateRule(CompanyRuleDto, USER_ID);

            // Assert.
            _companyPlanRuleRepositoryMock.Received(1).UpdateRule(CompanyRuleDto, USER_ID);
        }

        [Fact]
        public async Task GetRERuleByParticipantAttributeId_Test()
        {
            //Arrange
            _dbContextMock.WithMockData(x =>
                x.BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING, new BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING
                {
                    EQUITYHOLDERATTRIBUTEID = (long)PARTICIPANTATTRIBUTEID,
                    BS__EMS_Company_Rule = new BS__EMS_COMPANY_RULE()
                    {
                        RULEID = "Rule1"
                    }
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetRERuleByParticipantAttributeId(PARTICIPANTATTRIBUTEID);

            // Assert.
            result.Count
                .Should()
                .BeGreaterThan(0);
        }

        [Fact]
        public async Task SaveShareSettings_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PLAN_RETIREMENT_ELIGIBLE_SETTINGS, new EMS_PLAN_RETIREMENT_ELIGIBLE_SETTINGS
            {
                PLANID = 1,
                ELIGIBLESHARESSETTING = "O",
                PRORATIONTYPE = "",
                CONSTANTRATIOOF = 1,
                DENOMINATORENDDATE = "",
                DENOMINATORENDDATETYPE = "",
                DENOMINATORROUNDING = "",
                DENOMINATORSTARTDATE = "",
                DENOMINATORSTARTDATETYPE = "",
                NUMERATORENDDATE = "",
                NUMERATORROUNDING = "",
                NUMERATORSTARTDATE = "",
                NUMERATORSTARTDATETYPE = "",
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = USER_ID,
                BS__EMS_STOCK_OPTION_PLAN = new Entities.Plans.BS__EMS_STOCK_OPTION_PLAN
                {
                    BS__EMS_SECURITIES = new Entities.Securities.BS__EMS_SECURITIES
                    {
                        COMPANYID = COMPANY_ID,
                    }
                }
            });

            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var saveShareSettingResult = await sut.SaveShareSettings(new PlanRetirementEligibilitySetting
            {
                PlanId = 1,
                TranchesProRate = TranchesProRate.OnlyNextVestingDate,
                ProrationType = null
            }, COMPANY_ID, USER_ID);

            //Assert
            saveShareSettingResult.Successful.Should().BeTrue();
            saveShareSettingResult.Errors.Count.Should().Be(0);
        }

        private static CompanyPlanRuleRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new CompanyPlanRuleRepository(oracleContext);
        }
    }
}
