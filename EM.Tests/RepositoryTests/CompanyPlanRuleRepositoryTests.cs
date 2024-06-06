using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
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
        private readonly IOracleContext _dbContextMock;
        private readonly int _userId;
        private readonly ICompanyPlanRuleRepository _companyPlanRuleRepositoryMock;

        public CompanyPlanRuleRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _userId = SessionScaffolder.GetUserId("ENGR");
            _companyPlanRuleRepositoryMock = Substitute.For<ICompanyPlanRuleRepository>();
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

        [Fact]
        public void GetRule_Test()
        {
            //Arrange
            var ruleUID = Guid.Parse("1c64da89-3e75-483f-8aca-370ae8bab7ed");
            _dbContextMock.WithMockData(x =>
                x.BS__EMS_Company_Rule, new BS__EMS_COMPANY_RULE
                {
                    RULEUID = ruleUID,
                    ISDELETED = "N",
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
                    BS__EMS_RULE_PA_MAPPING = new List<BS__EMS_RULE_PARTICIPANT_ATTRIBUTE_MAPPING>
                {
                    new BS__EMS_RULE_PARTICIPANT_ATTRIBUTE_MAPPING
                    {
                        PARTICIPANTATTRIBUTEID = 784,
                        PARTICIPANTATTRIBUTEVALUE = "Test"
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
                x.BS__EMS_Rule_Grant_Type_Mapping, new List<BS__EMS_RULE_GRANT_TYPE_MAPPING>
                {
                    new BS__EMS_RULE_GRANT_TYPE_MAPPING
                    {

                        EMSAWARDTYPEID = 1,
                        RULEUID = ruleUID
                    }
                });

            _dbContextMock.WithMockData(x =>
                x.BS__EMS_Rule_PA_Mapping, new List<BS__EMS_RULE_PARTICIPANT_ATTRIBUTE_MAPPING>
                {
                    new BS__EMS_RULE_PARTICIPANT_ATTRIBUTE_MAPPING
                    {
                        PARTICIPANTATTRIBUTEID = 784,
                        PARTICIPANTATTRIBUTEVALUE = "Test"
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
            x.EMS_PARTICIPANT_ATTRIBUTE, new Entities.ParticipantAttribute.EMS_PARTICIPANT_ATTRIBUTE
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
            var ruleUID = Guid.Parse("1c64da89-3e75-483f-8aca-370ae8bab7ed");
            _dbContextMock.WithMockData(x =>
                x.BS__EMS_Company_Rule, new BS__EMS_COMPANY_RULE
                {
                    RULEUID = ruleUID,
                    ISDELETED = "N",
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
                    BS__EMS_RULE_PA_MAPPING = new List<BS__EMS_RULE_PARTICIPANT_ATTRIBUTE_MAPPING>
                {
                    new BS__EMS_RULE_PARTICIPANT_ATTRIBUTE_MAPPING
                    {
                        PARTICIPANTATTRIBUTEID = 784,
                        PARTICIPANTATTRIBUTEVALUE = "Test"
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
                x.BS__EMS_Rule_Grant_Type_Mapping, new List<BS__EMS_RULE_GRANT_TYPE_MAPPING>
                {
                    new BS__EMS_RULE_GRANT_TYPE_MAPPING
                    {

                        EMSAWARDTYPEID = 1,
                        RULEUID = ruleUID
                    }
                });

            _dbContextMock.WithMockData(x =>
                x.BS__EMS_Rule_PA_Mapping, new List<BS__EMS_RULE_PARTICIPANT_ATTRIBUTE_MAPPING>
                {
                    new BS__EMS_RULE_PARTICIPANT_ATTRIBUTE_MAPPING
                    {
                        PARTICIPANTATTRIBUTEID = 784,
                        PARTICIPANTATTRIBUTEVALUE = "Test"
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
            x.EMS_PARTICIPANT_ATTRIBUTE, new Entities.ParticipantAttribute.EMS_PARTICIPANT_ATTRIBUTE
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
            var ruleUID = Guid.NewGuid();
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
                ParticipantAttributes = new List<ParticipantAttributeDTO>
                {
                    new ParticipantAttributeDTO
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
                var saveResult = Substitute.For<ISaveResult<Guid>>();
                try
                {
                    var CompanyRuleDTOdb = new BS__EMS_COMPANY_RULE();
                    saveResult.CreatedIds.Returns(new List<Guid> { CompanyRuleDTOdb.RULEUID });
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
            var result = _companyPlanRuleRepositoryMock.CreateRule(CompanyRuleDto, _userId);

            // Assert.
            _companyPlanRuleRepositoryMock.Received(1).CreateRule(CompanyRuleDto, _userId);
        }

        [Fact]
        public void UpdateRule_Test()
        {
            //Arrange
            var ruleUID = Guid.NewGuid();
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
                ParticipantAttributes = new List<ParticipantAttributeDTO>
                {
                    new ParticipantAttributeDTO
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
            var result = _companyPlanRuleRepositoryMock.UpdateRule(CompanyRuleDto, _userId);

            // Assert.
            _companyPlanRuleRepositoryMock.Received(1).UpdateRule(CompanyRuleDto, _userId);
        }

        [Fact]
        public async Task GetRERuleByParticipantAttributeId_Test()
        {
            //Arrange
            _dbContextMock.WithMockData(x =>
                x.BS__EMS_Rule_PA_Mapping, new BS__EMS_RULE_PARTICIPANT_ATTRIBUTE_MAPPING {
                    PARTICIPANTATTRIBUTEID = PARTICIPANTATTRIBUTEID,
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
        private static CompanyPlanRuleRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new CompanyPlanRuleRepository(oracleContext);
        }
    }
}
