using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Services;
using EM.Tests.Fixtures;
using FluentAssertions;
using NSubstitute;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessLogicTests.BulkAccountingUpdate
{
    [Trait("TestCategory", "UnitTest")]
    public class BulkAccountingUpdateServiceTest: BaseTest
    {
        private const long COMPANY_ID = 111751; // AAA Demo Company
        private readonly IBulkAccountingUpdateRepository _bulkAccountingUpdateRepository;

        public BulkAccountingUpdateServiceTest()
        {
            AutomapperFixture.Initialize();
            _bulkAccountingUpdateRepository = Substitute.For<IBulkAccountingUpdateRepository>();
        }
        [Fact]
        public async Task GetExpenseOverride_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_bulkAccountingUpdateRepository);

            //Act
            var result = await _bulkAccountingUpdateRepository.GetExpenseOverrides(COMPANY_ID, Arg.Any<List<long>>(), Arg.Any<List<long>>());

            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetGrantInfo_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_bulkAccountingUpdateRepository);

            //Act
            var result = await _bulkAccountingUpdateRepository.GetGrantInfo(COMPANY_ID, Arg.Any<List<long>>(), Arg.Any<List<long>>());

            //Assert
            result.Should().NotBeNull();
        }
        private static BulkAccountingUpdateService CreateSubjectUnderTest(IBulkAccountingUpdateRepository bulkAccountingUpdateRepository = null)
        {
            return new BulkAccountingUpdateService(bulkAccountingUpdateRepository);
        }
    }
}
