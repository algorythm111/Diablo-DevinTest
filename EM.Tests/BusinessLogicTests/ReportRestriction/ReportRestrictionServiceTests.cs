using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.ReportRestriction;
using EM.BusinessLogic.Services;
using EM.Entities.Results;
using EM.Tests.Fixtures;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace EM.Tests.BusinessLogicTests.ReportRestriction
{
    // TODO: This is temporary removed from UnitTest because of the dependency on the database. Re-enable it once the database dependency is removed.
    //[Trait("TestCategory", "UnitTest")]
    public class ReportRestrictionServiceTests : BaseTest
    {
        private const string NameAlreadyExists = "Report Restriction Name already exists.";
        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IReportRestrictionRepository _reportRestrictionRepository;
        private readonly ReportRestrictionToCreate _reportRestrictionToCreate;
        private readonly int _userId;

        public ReportRestrictionServiceTests()
        {
            AutomapperFixture.Initialize();
            _reportRestrictionRepository = Substitute.For<IReportRestrictionRepository>();
            _reportRestrictionToCreate = Substitute.For<ReportRestrictionToCreate>();
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Theory]
        [InlineData("AlreadyExists")]
        [InlineData("ALREADYEXISTS")]
        [InlineData("alreadyexists")]
        public async Task CreateReportRestrictionAsync_NameExists_Test(string restrictionName)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_reportRestrictionRepository);
            _reportRestrictionToCreate.RestrictionName = restrictionName;

            // Mock
            _reportRestrictionRepository.GetAllReportRestrictionsAsync(Arg.Any<int>())
                .Returns(new List<ReportRestrictionResult>
                {
                    new ReportRestrictionResult
                    {
                        RestrictionName =  "AlreadyExists",
                        IsDeleted = "N"
                    }
                });

            // Act
            var result = await sut.CreateReportRestrictionAsync(_reportRestrictionToCreate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeFalse();

            result.Errors.Count
                .Should()
                .Be(1);

            result.Errors[0]
                .Should()
                .Be(NameAlreadyExists);
        }

        [Theory]
        [MemberData(nameof(RestrictionData))]
        public async Task CreateReportRestrictionAsync_Test((decimal restrictionId, string restrictionName, string isDeleted) restrictionData)
        {
            //Arrange.
            var sut = CreateSubjectUnderTest(_reportRestrictionRepository);

            // Mock
            _reportRestrictionRepository.GetAllReportRestrictionsAsync(Arg.Any<int>())
                .Returns(new List<ReportRestrictionResult>
                    {
                        new ReportRestrictionResult
                        {
                            RestrictionName = restrictionData.restrictionName,
                            RestrictionId = restrictionData.restrictionId,
                            IsDeleted = restrictionData.isDeleted
                        }
                    });

            _reportRestrictionRepository.CreateReportRestrictionAsync(_reportRestrictionToCreate, Arg.Any<int>(), Arg.Any<int>())
                 .Returns(new SaveResult());
            _reportRestrictionToCreate.RestrictionName = "Mock_Restriction";

            // Act
            var result = await sut.CreateReportRestrictionAsync(_reportRestrictionToCreate, COMPANY_ID, _userId);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        [Fact]
        public async Task GetReportRestrictionsAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_reportRestrictionRepository);
            //Act
            var result = await sut.GetReportRestrictionsAsync(COMPANY_ID);
            //Assert
            result.Should().NotBeNull();
        }
        
        [Fact]
        public async Task GetReportRestrictionCategoriesAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_reportRestrictionRepository);
            //Mock
            _reportRestrictionRepository.GetAllReportRestrictionsAsync(Arg.Any<int>())
                .Returns(new List<ReportRestrictionResult>
        {
                        new ReportRestrictionResult
                        {
                            RestrictionName = "Test",
                            RestrictionId = 1,
                            IsDeleted = "N"
                        }
        });
            //Act
            var result = await sut.GetReportRestrictionCategoriesAsync(1,1);
            //Assert
            result.Should().NotBeNull();
        }

        public static IEnumerable<object[]> RestrictionData()
        {
            return Data().Select(d => new object[] { d });
            IEnumerable<(decimal, string, string)> Data()
            {
                yield return (1, "Mock_Restriction1", "N");
                yield return (2, "Mock_Restriction2", "N");
                yield return (3, "Mock_Restriction3", "N");
            }
        }

        private static ReportRestrictionService CreateSubjectUnderTest(IReportRestrictionRepository reportRestrictionRepository = null)
        {
            return new ReportRestrictionService(reportRestrictionRepository);
        }

    }
}
