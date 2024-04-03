using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ParticipantAttribute;
using EM.Entities;
using EM.Entities.ParticipantAttribute;
using EM.Entities.Repositories;
using EM.Tests.Helpers;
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
    public class ParticipantAttributeRepositoryTest : BaseTest
    {
        private const string InvalidParticipantAttributeDefinition = "Invalid participant attribute definition.";
        private const string ParticipantTracktoUntrack = "Can not untrack participant.";

        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int PARTICIPANTATTRIBUTEID = 1;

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
                IsTracked = "N",
                SecurityMatrixEnabled = "N"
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
                COMPANYID = COMPANY_ID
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
                ID = 1
            });
            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetParticipantAttributeByIdAsync(1);

            //Assert.
            result.Should().NotBeNull();

        }

        [Fact]
        public async Task DeleteParticipantAttributeAsync_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE, new EMS_PARTICIPANT_ATTRIBUTE { ID = PARTICIPANTATTRIBUTEID });
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING { ID = PARTICIPANTATTRIBUTEID, PARTICIPANTATTRIBUTEID = 2 });
            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.DeleteParticipantAttribute(PARTICIPANTATTRIBUTEID);

            //Assert
            result.Errors.Count().Should().Be(0);
        }

        [Fact]
        public async Task DeleteParticipantAttributeWithMappingAsync_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE, new EMS_PARTICIPANT_ATTRIBUTE { ID = PARTICIPANTATTRIBUTEID });
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING { ID = PARTICIPANTATTRIBUTEID, PARTICIPANTATTRIBUTEID = PARTICIPANTATTRIBUTEID, DISABLE = "N" });
            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.DeleteParticipantAttribute(PARTICIPANTATTRIBUTEID);

            //Assert
            result.Errors.Count().Should().Be(1);
        }

        [Fact]
        public async Task UpdateParticipantAttributeAsync_Fail_Test()
        {
            //Arrange.

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.UpdateParticipantAttributeAsync(_userId, COMPANY_ID, default);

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
        public async Task UpdateParticipantAttributeAsync_Test()
        {
            //Arrange.
            var entityToUpdate = new ParticipantAttributeToUpdate
            {
                Id = PARTICIPANTATTRIBUTEID,
                Name = "Participant Attribute",
                Description = "Participant Attribute Description",
                IsTracked = "N",
                SecurityMatrixEnabled = "N",
                Disable = "N"
            };

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_PARTICIPANT_ATTRIBUTE, new EMS_PARTICIPANT_ATTRIBUTE {
                    ID = PARTICIPANTATTRIBUTEID,
                    ATTRIBUTENAME = " Old Participant Attribute",
                    DESCRIPTION = "Old Participant Attribute Description",
                    ISTRACKED = "N",
                    SECURITYMATRIXENABLED = "N",
                    DISABLE = "N"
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
        public async Task UpdateParticipantAttributeIsTranckFalseAsync_Test()
        {
            //Arrange.
            var entityToUpdate = new ParticipantAttributeToUpdate
            {
                Id = PARTICIPANTATTRIBUTEID,
                Name = "Participant Attribute",
                Description = "Participant Attribute Description",
                IsTracked = "N",
                SecurityMatrixEnabled = "N",
                Disable = "N"
            };

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_PARTICIPANT_ATTRIBUTE, new EMS_PARTICIPANT_ATTRIBUTE
                {
                    ID = PARTICIPANTATTRIBUTEID,
                    ATTRIBUTENAME = " Old Participant Attribute",
                    DESCRIPTION = "Old Participant Attribute Description",
                    ISTRACKED = "Y",
                    SECURITYMATRIXENABLED = "N",
                    DISABLE = "N"
                });

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_PARTICIPANT_ATTRIBUTE_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
                {
                    ID = 11,
                    COMPANYID = COMPANY_ID,
                    EQUITYHOLDERID = 555,
                    PARTICIPANTATTRIBUTEID = PARTICIPANTATTRIBUTEID,
                    PARTICIPANTATTRIBUTEVALUE = "Old Participant Value",
                    DISABLE = "N",
                    SOURCE = "USER",
                    ASOFDATE = DateTime.Now
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.UpdateParticipantAttributeAsync(_userId, COMPANY_ID, entityToUpdate);

            //Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(ParticipantTracktoUntrack);
        }

        [Fact]
        public async Task UpdateParticipantAttributeIsTranckTrueAsync_Test()
        {
            //Arrange.
            var entityToUpdate = new ParticipantAttributeToUpdate
            {
                Id = PARTICIPANTATTRIBUTEID,
                Name = "Participant Attribute",
                Description = "Participant Attribute Description",
                IsTracked = "Y",
                SecurityMatrixEnabled = "N",
                Disable = "N"
            };

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_PARTICIPANT_ATTRIBUTE, new EMS_PARTICIPANT_ATTRIBUTE
                {
                    ID = PARTICIPANTATTRIBUTEID,
                    ATTRIBUTENAME = " Old Participant Attribute",
                    DESCRIPTION = "Old Participant Attribute Description",
                    ISTRACKED = "N",
                    SECURITYMATRIXENABLED = "N",
                    DISABLE = "N"
                });

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_PARTICIPANT_ATTRIBUTE_MAPPING, new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
                {
                    ID = 11,
                    COMPANYID = COMPANY_ID,
                    EQUITYHOLDERID = 555,
                    PARTICIPANTATTRIBUTEID = PARTICIPANTATTRIBUTEID,
                    PARTICIPANTATTRIBUTEVALUE = "Old Participant Value",
                    DISABLE = "N",
                    SOURCE = "USER"
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.UpdateParticipantAttributeAsync(_userId, COMPANY_ID, entityToUpdate);

            //Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(ParticipantTracktoUntrack);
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
