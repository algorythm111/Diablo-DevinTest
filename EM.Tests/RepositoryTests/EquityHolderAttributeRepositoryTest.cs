using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities;
using EM.Entities.EquityHolderAttribute;
using EM.Entities.FieldLevelRestriction;
using EM.Entities.Repositories;
using EM.Tests.Helpers;
using FluentAssertions;
using NSubstitute;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class EquityHolderAttributeRepositoryTest : BaseTest
    {
        private const string InvalidEquityHolderAttributeDefinition = "Invalid participant attribute definition.";
        private const string EquityHolderExistInMapping = "The Participant Attribute cannot be deleted as it contains participant data.";

        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int PARTICIPANT_ATTRIBUTE_ID = 1;

        private readonly IOracleContext _dbContextMock;
        private readonly ICompanyPlanRuleRepository _companyPlanRuleRepository;
        private readonly IFieldLevelRestrictionMaskingRepository _fieldLevelRestrictionMaskingRepository;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;

        private readonly int _userId;

        public EquityHolderAttributeRepositoryTest()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _companyPlanRuleRepository = Substitute.For<ICompanyPlanRuleRepository>();
            _fieldLevelRestrictionMaskingRepository = Substitute.For<IFieldLevelRestrictionMaskingRepository>();
            _fieldLevelRestrictionFilterRepository = Substitute.For<IFieldLevelRestrictionFilterRepository>();
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Fact]
        public async Task CreateEquityHolderAttributeAsync_Fail_Test()
        {
            //Arrange.

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.CreateEquityHolderAttributeAsync(_userId, COMPANY_ID, default);

            //Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(InvalidEquityHolderAttributeDefinition);
        }

        [Fact]
        public async Task CreateEquityHolderAttributeAsync_Test()
        {
            //Arrange.
            var entityToCreate = new EquityHolderAttributeToCreate
            {
                Name = "Participant Attribute",
                Description = "Participant Attribute Description",
                DisplayOrder = 1,
                IsTracked = false,
                SecurityMatrixEnabled = false
            };

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_EQUITYHOLDER_ATTRIBUTE, new EMS_EQUITYHOLDER_ATTRIBUTE());

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.CreateEquityHolderAttributeAsync(_userId, COMPANY_ID, entityToCreate);

            //Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task GetAllEquityHolderAttributesAsync_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE, new EMS_EQUITYHOLDER_ATTRIBUTE
            {
                COMPANYID = COMPANY_ID,
                ISTRACKED = "Y",
                SECURITYMATRIXENABLED = "N",
                DISABLE = "N"
            });
            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetAllEquityHolderAttributesAsync(COMPANY_ID);

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCountGreaterThan(0);
            result.Should().ContainSingle(x => x.CompanyId == COMPANY_ID);

        }

        [Fact]
        public async Task GetEquityHolderAttributesByIdAsync_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE, new EMS_EQUITYHOLDER_ATTRIBUTE
            {
                ID = 1,
                COMPANYID = COMPANY_ID,
                ISTRACKED = "Y",
                SECURITYMATRIXENABLED = "N",
                DISABLE = "N"
            });
            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetEquityHolderAttributeByIdAsync(1, COMPANY_ID);

            //Assert.
            result.Should().NotBeNull();

        }

        [Fact]
        public async Task DeleteEquityHolderAttributeAsync_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE,
                new EMS_EQUITYHOLDER_ATTRIBUTE { ID = PARTICIPANT_ATTRIBUTE_ID, DISPLAYORDER = 1, COMPANYID = COMPANY_ID });

            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING,
                new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                {
                    EQUITYHOLDERATTRIBUTEID = PARTICIPANT_ATTRIBUTE_ID + 1,
                    DISABLE = "N",
                    COMPANYID = COMPANY_ID
                });

            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES, new EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUE
            {
                EQUITYHOLDERATTRIBUTEID = PARTICIPANT_ATTRIBUTE_ID
            });
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE, new EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE

            {
                EQUITYHOLDERATTRIBUTEID = PARTICIPANT_ATTRIBUTE_ID
            });

            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock, _companyPlanRuleRepository,_fieldLevelRestrictionMaskingRepository,_fieldLevelRestrictionFilterRepository);
            var result = await sut.DeleteEquityHolderAttributeAsync(PARTICIPANT_ATTRIBUTE_ID, COMPANY_ID);

            //Assert
            result.Errors.Count().Should().Be(0);
        }

        [Fact]
        public async Task DeleteEquityHolderAttributeAsync_WithMapping_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE,
                new EMS_EQUITYHOLDER_ATTRIBUTE
                {
                    ID = PARTICIPANT_ATTRIBUTE_ID,
                    DISPLAYORDER = 1,
                    COMPANYID = COMPANY_ID,
                    EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS = new List<EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING>()
                    {
                        new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                        {
                            EQUITYHOLDERATTRIBUTEID = PARTICIPANT_ATTRIBUTE_ID,
                            DISABLE = "N"

                        }
                    }
                });

            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.DeleteEquityHolderAttributeAsync(PARTICIPANT_ATTRIBUTE_ID, COMPANY_ID);

            //Assert
            result.Errors.Count().Should().Be(1);
            result.Errors[0]
                .Should()
                .Be(EquityHolderExistInMapping);
        }

        [Fact]
        public async Task UpdateEquityHolderAttributeAsync_Test()
        {
            //Arrange.
            var entityToUpdate = new EquityHolderAttributeToUpdate
            {
                Id = PARTICIPANT_ATTRIBUTE_ID,
                Name = "Participant Attribute",
                Description = "Participant Attribute Description",
                IsTracked = false,
                SecurityMatrixEnabled = false,
                Disable = false
            };

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_EQUITYHOLDER_ATTRIBUTE, new EMS_EQUITYHOLDER_ATTRIBUTE
                {
                    ID = PARTICIPANT_ATTRIBUTE_ID,
                    ATTRIBUTENAME = " Old Participant Attribute",
                    DESCRIPTION = "Old Participant Attribute Description",
                    ISTRACKED = "N",
                    SECURITYMATRIXENABLED = "N",
                    DISABLE = "N",
                    COMPANYID = COMPANY_ID
                });

            _dbContextMock.WithMockData(x =>
                x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING,
                        new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                        {
                            DISABLE = "N",
                            EQUITYHOLDERATTRIBUTEID = PARTICIPANT_ATTRIBUTE_ID,
                            COMPANYID = COMPANY_ID
                        });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.UpdateEquityHolderAttributeAsync(_userId, COMPANY_ID, entityToUpdate);

            //Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task GetParticipantAttributeNamesAsync_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE, new EMS_EQUITYHOLDER_ATTRIBUTE
            {
                ATTRIBUTENAME = "Test",
                ID = 1,
                COMPANYID = COMPANY_ID,
                DISABLE = "N"
            });
            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetParticipantAttributeNamesAsync(COMPANY_ID);

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCountGreaterThan(0);
            result.Should().Contain(x => x.Id == 1);
        }

        [Fact]
        public async Task UpdateEquityHolderAttributeDisplayOrderAsync_Test()
        {
            //Arrange.
            const int displayOrder = 1;
            var entityToUpdate = new List<EquityHolderAttributeDisplayOrderToUpdate>
            {
                new EquityHolderAttributeDisplayOrderToUpdate{
                Id = PARTICIPANT_ATTRIBUTE_ID,
                DisplayOrder = displayOrder
                },
                new EquityHolderAttributeDisplayOrderToUpdate{
                Id = PARTICIPANT_ATTRIBUTE_ID + 1,
                DisplayOrder = displayOrder +1
                }
            };

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_EQUITYHOLDER_ATTRIBUTE, new EMS_EQUITYHOLDER_ATTRIBUTE
                {
                    ID = PARTICIPANT_ATTRIBUTE_ID,
                    DISPLAYORDER = displayOrder
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.UpdateEquityHolderAttributeDisplayOrderAsync(entityToUpdate, COMPANY_ID, _userId);

            //Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        public static IEnumerable<object[]> GetCodeAndDisplayOrder()
        {
            return Data().Select(d => new object[] { d });
            IEnumerable<(string, int)> Data()
            {
                yield return (default, default);
                yield return ("PA_001", 1);
            }
        }

        private static EquityHolderAttributeRepository CreateSubjectUnderTest(IOracleContext oracleContext = null, ICompanyPlanRuleRepository companyPlanRuleRepository = null,
            IFieldLevelRestrictionMaskingRepository _fieldLevelRestrictionMaskingRepository = null,
            IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository = null)
        {
            return new EquityHolderAttributeRepository(oracleContext, companyPlanRuleRepository, _fieldLevelRestrictionMaskingRepository, _fieldLevelRestrictionFilterRepository);
        }
    }
}
