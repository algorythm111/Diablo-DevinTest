using EM.BusinessLogic.ReportRestriction;
using EM.Entities;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class ReportRestrictionRepositoryTests : BaseTest
    {
        private const string InvalidReportRestriction = "Invalid report restriction.";

        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IOracleContext _dbContextMock;
        private readonly int _userId;

        public ReportRestrictionRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Fact]
        public async Task CreateReportRestrictionAsync_Fail_Test()
        {
            //Arrange.

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.CreateReportRestrictionAsync(default, _userId, COMPANY_ID);

            //Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(InvalidReportRestriction);
        }

        [Fact]
        public async Task CreateReportRestrictionAsync_Test()
        {
            //Arrange.
            var entityToCreate = new ReportRestrictionToCreate
            {
                RestrictionId = 1,
                RestrictionName = "Mock_Restriction",
                IsDeleted = "N"
            };

            //Mock.
            _dbContextMock.WithMockData(x =>
                x.EMS_REPORT_RESTRICTION_ENTITY, new EMS_REPORT_RESTRICTION_ENTITY());

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.CreateReportRestrictionAsync(entityToCreate, _userId, COMPANY_ID);

            //Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task GetAllReportRestrictionAsync_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_REPORT_RESTRICTION_ENTITY, new EMS_REPORT_RESTRICTION_ENTITY
            {
                COMPANYID = COMPANY_ID
            });
            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetAllReportRestrictionsAsync(COMPANY_ID);

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCountGreaterThan(0);
            result.Should().ContainSingle(x => x.CompanyId == COMPANY_ID);

        }

        private static ReportRestrictionRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new ReportRestrictionRepository(oracleContext);
        }

    }
}
