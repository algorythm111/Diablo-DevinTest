using EM.BusinessLogic.ParticipantAttribute;
using EM.Entities;
using EM.Entities.ParticipantAttribute;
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
    public class ParticipantAttributeRepositoryTest : BaseTest
    {
        private const string InvalidParticipantAttributeDefinition = "Invalid participant attribute definition.";
        private const string ParticipantExistInMapping = "The Participant Attribute cannot be deleted as it contains participant data.";

        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int PARTICIPANT_ATTRIBUTE_ID = 1;

        private readonly IOracleContext _dbContextMock;
        private readonly int _userId;

        public ParticipantAttributeRepositoryTest()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Fact]
        public async Task CreateParticipantAttributeAsync_Fail_Test()
        {
            //Arrange.

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.CreateParticipantAttributeAsync(_userId, COMPANY_ID, default);

            //Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(InvalidParticipantAttributeDefinition);
        }

        [Fact]
        public async Task CreateParticipantAttributeAsync_Test()
        {
            //Arrange.
            var entityToCreate = new ParticipantAttributeToCreate
            {
                Name = "Participant Attribute",
                Description = "Participant Attribute Description",
                DisplayOrder = 1,
                IsTracked = false,
                SecurityMatrixEnabled = false
            };

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_PARTICIPANT_ATTRIBUTE, new EMS_PARTICIPANT_ATTRIBUTE());

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.CreateParticipantAttributeAsync(_userId, COMPANY_ID, entityToCreate);

            //Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task GetAllParticipantAttributesAsync_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE, new EMS_PARTICIPANT_ATTRIBUTE
            {
                COMPANYID = COMPANY_ID,
                ISTRACKED = "Y",
                SECURITYMATRIXENABLED = "N",
                DISABLE = "N"
            });
            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetAllParticipantAttributesAsync(COMPANY_ID);

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCountGreaterThan(0);
            result.Should().ContainSingle(x => x.CompanyId == COMPANY_ID);

        }

        [Fact]
        public async Task GetParticipantAttributesByIdAsync_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE, new EMS_PARTICIPANT_ATTRIBUTE
            {
                ID = 1,
                ISTRACKED = "Y",
                SECURITYMATRIXENABLED = "N",
                DISABLE = "N"
            });
            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetParticipantAttributeByIdAsync(1, COMPANY_ID);

            //Assert.
            result.Should().NotBeNull();

        }

        [Fact]
        public async Task DeleteParticipantAttributeAsync_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE,
                new EMS_PARTICIPANT_ATTRIBUTE { ID = PARTICIPANT_ATTRIBUTE_ID, DISPLAYORDER = 1, COMPANYID = COMPANY_ID });

            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING,
                new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
                {
                    PARTICIPANTATTRIBUTEID = PARTICIPANT_ATTRIBUTE_ID + 1,
                    DISABLE = "N",
                    COMPANYID = COMPANY_ID
                });

            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.DeleteParticipantAttributeAsync(PARTICIPANT_ATTRIBUTE_ID, COMPANY_ID);

            //Assert
            result.Errors.Count().Should().Be(0);
        }

        [Fact]
        public async Task DeleteParticipantAttributeAsync_WithMapping_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE,
                new EMS_PARTICIPANT_ATTRIBUTE { ID = PARTICIPANT_ATTRIBUTE_ID, DISPLAYORDER = 1, COMPANYID = COMPANY_ID });

            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING,
                new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
                {
                    PARTICIPANTATTRIBUTEID = PARTICIPANT_ATTRIBUTE_ID,
                    DISABLE = "N",
                    COMPANYID = COMPANY_ID
                });

            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.DeleteParticipantAttributeAsync(PARTICIPANT_ATTRIBUTE_ID, COMPANY_ID);

            //Assert
            result.Errors.Count().Should().Be(1);
            result.Errors[0]
                .Should()
                .Be(ParticipantExistInMapping);
        }

        [Fact]
        public async Task UpdateParticipantAttributeAsync_Test()
        {
            //Arrange.
            var entityToUpdate = new ParticipantAttributeToUpdate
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
                x.EMS_PARTICIPANT_ATTRIBUTE, new EMS_PARTICIPANT_ATTRIBUTE
                {
                    ID = PARTICIPANT_ATTRIBUTE_ID,
                    ATTRIBUTENAME = " Old Participant Attribute",
                    DESCRIPTION = "Old Participant Attribute Description",
                    ISTRACKED = "N",
                    SECURITYMATRIXENABLED = "N",
                    DISABLE = "N",
                    COMPANYID = COMPANY_ID,
                    //EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS = new List<EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING>
                    //{
                    //    new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
                    //    {
                    //        DISABLE = "N",
                    //        PARTICIPANTATTRIBUTEID = PARTICIPANT_ATTRIBUTE_ID,
                    //        COMPANYID = COMPANY_ID
                    //    }
                    //}
                });

            _dbContextMock.WithMockData(x =>
                x.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING,
                        new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
                        {
                            DISABLE = "N",
                            PARTICIPANTATTRIBUTEID = PARTICIPANT_ATTRIBUTE_ID,
                            COMPANYID = COMPANY_ID
                        });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.UpdateParticipantAttributeAsync(_userId, COMPANY_ID, entityToUpdate);

            //Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task UpdatePADisplayOrderAsync_Test()
        {
            //Arrange.
            const decimal displayOrder = 1;
            var entityToUpdate = new List<ParticipantAttributeDisplayOrderToUpdate>
            {
                new ParticipantAttributeDisplayOrderToUpdate{
                Id = PARTICIPANT_ATTRIBUTE_ID,
                DisplayOrder = displayOrder
                },
                new ParticipantAttributeDisplayOrderToUpdate{
                Id = PARTICIPANT_ATTRIBUTE_ID + 1,
                DisplayOrder = displayOrder +1
                }
            };

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_PARTICIPANT_ATTRIBUTE, new EMS_PARTICIPANT_ATTRIBUTE
                {
                    ID = PARTICIPANT_ATTRIBUTE_ID,
                    DISPLAYORDER = displayOrder
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.UpdatePADisplayOrderAsync(entityToUpdate, COMPANY_ID, _userId);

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

        private static ParticipantAttributeRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new ParticipantAttributeRepository(oracleContext);
        }
    }
}
