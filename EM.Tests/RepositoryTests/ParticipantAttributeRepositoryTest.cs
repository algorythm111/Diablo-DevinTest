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

        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IOracleContext _dbContextMock;
        private readonly int _userId;

        public ParticipantAttributeRepositoryTest()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Theory]
        [MemberData(nameof(GetCodeAndDisplayOrder))]
        public async Task GetAllCodeAndDisplayOrderAsync_Test((string code, int displayOrder) data)
        {
            //Arrange.

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_PARTICIPANT_ATTRIBUTE, new EmsParticipantAttribute
                {
                    CompanyId = COMPANY_ID,
                    Code = data.code,
                    DisplayOrder = data.displayOrder
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetAllCodeAndDisplayOrderAsync(COMPANY_ID);

            //Assert.
            result
                .Should()
                .HaveCount(1);

            result[0].Code
                .Should()
                .Be(data.code);

            result[0].DisplayOrder
                .Should()
                .Be(data.displayOrder);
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
                Code = "PA_001",
                Name = "Participant Attribute",
                Description = "Participant Attribute Description",
                DisplayOrder = 1,
                IsTracked = "N",
                SecurityMatrixEnabled = "N"
            };

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_PARTICIPANT_ATTRIBUTE, new EmsParticipantAttribute());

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
        public async Task GetParticipantAttributeCountAsync_Test()
        {
            //Arrange.

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_PARTICIPANT_ATTRIBUTE, new EmsParticipantAttribute
                {
                    CompanyId = COMPANY_ID
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetParticipantAttributeCountAsync(COMPANY_ID);

            //Assert.
            result
                .Should()
                .Be(1);
        }

        [Fact]
        public async Task GetParticipantAttributeByCodeAsync_Test()
        {
            //Arrange.
            const string code = "PA_001";

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_PARTICIPANT_ATTRIBUTE, new EmsParticipantAttribute
                {
                    Code = code,
                    CompanyId = COMPANY_ID
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetParticipantAttributeByCodeAsync(COMPANY_ID, code);

            //Assert.
            result
                .Should()
                .NotBeNull();

            result.CompanyId
                .Should()
                .Be(COMPANY_ID);

            result.Code
                .Should()
                .Be(code);
        }
        [Fact]
        public async Task GetAllParticipantAttributesAsync_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_PARTICIPANT_ATTRIBUTE, new EmsParticipantAttribute
            {
                CompanyId = COMPANY_ID
            });
            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetAllParticipantAttributesAsync(COMPANY_ID);

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCountGreaterThan(0);
            result.Should().ContainSingle(x => x.CompanyId == COMPANY_ID);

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
