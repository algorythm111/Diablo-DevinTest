using EM.BusinessLogic.ParticipantAttribute;
using EM.Entities;
using EM.Entities.ParticipantAttribute;
using EM.Entities.Repositories;
using EM.Tests.Helpers;
using FluentAssertions;
using FluentAssertions.Equivalency;
using NSubstitute;
using System.Threading.Tasks;
using System.Web.Http.Results;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class ParticipantAttributeRepositoryTest : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IOracleContext _dbContextMock;
        private readonly int _userId;

        public ParticipantAttributeRepositoryTest()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _userId = SessionScaffolder.GetUserId("ENGR");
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

        private static ParticipantAttributeRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new ParticipantAttributeRepository(oracleContext);
        }
    }
}
