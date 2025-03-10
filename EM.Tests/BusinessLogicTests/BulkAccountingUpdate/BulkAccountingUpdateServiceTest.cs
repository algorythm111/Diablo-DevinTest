using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ExpenseOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.CancellationExpenseTreatment;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Services;
using EM.Entities.Results;
using EM.Tests.Fixtures;
using FluentAssertions;
using NSubstitute;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;

namespace EM.Tests.BusinessLogicTests.BulkAccountingUpdate
{
    [Trait("TestCategory", "UnitTest")]
    public class BulkAccountingUpdateServiceTest : BaseTest
    {
        private const long AAA_DEMO_COMPANY_COMPANY_ID = 111751;
        private const int USER_ID = 1;
        private readonly IBulkAccountingUpdateRepository _bulkAccountingUpdateRepository;
        private readonly IExpenseOverrideRepository _expenseOverrideRepository;
        private readonly IServicePeriodOverrideRepository _servicePeriodOverrideRepository;
        private readonly IGrantCancellationRepository _grantCancellationRepository;
        private readonly IGrantRepository _grantRepository;
        private readonly IFairValueOverrideRepository _fairValueOverrideRepository;
        private IList<BulkExpenseOverride> _bulkExpenseOverrideToUpdate;
        private IList<BulkExpenseOverrideDelete> _bulkExpenseOverrideToDelete;
        private readonly IForfeitureRateOverrideRepository _grantForfeitureRateOverrideRepository;

        public BulkAccountingUpdateServiceTest()
        {
            AutomapperFixture.Initialize();
            _expenseOverrideRepository = Substitute.For<IExpenseOverrideRepository>();
            _bulkAccountingUpdateRepository = Substitute.For<IBulkAccountingUpdateRepository>();
            _grantCancellationRepository = Substitute.For<IGrantCancellationRepository>();
            _grantForfeitureRateOverrideRepository = Substitute.For<IForfeitureRateOverrideRepository>();
            _grantRepository = Substitute.For<IGrantRepository>();
            _servicePeriodOverrideRepository = Substitute.For<IServicePeriodOverrideRepository>();
            _fairValueOverrideRepository = Substitute.For<IFairValueOverrideRepository>();
        }
        [Fact]
        public async Task GetExpenseOverride_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_bulkAccountingUpdateRepository, _expenseOverrideRepository);

            //Mock
            _expenseOverrideRepository.GetExpenseOverrides(AAA_DEMO_COMPANY_COMPANY_ID, Arg.Any<List<long>>(), Arg.Any<List<long>>()).Returns(new List<BulkExpenseOverride>());

            //Act
            var getExpenseOverrideResult = await sut.GetExpenseOverrides(AAA_DEMO_COMPANY_COMPANY_ID, Arg.Any<List<long>>(), Arg.Any<List<long>>());

            //Assert
            getExpenseOverrideResult.Should().NotBeNull();
        }

        [Fact]
        public async Task GetGrantInfo_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_bulkAccountingUpdateRepository);

            //Act
            var result = await _grantRepository.GetGrantInfo(AAA_DEMO_COMPANY_COMPANY_ID, Arg.Any<List<long>>(), Arg.Any<List<long>>());

            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetServicePeriodOverridesAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_bulkAccountingUpdateRepository, _expenseOverrideRepository, _grantCancellationRepository, _grantForfeitureRateOverrideRepository, _servicePeriodOverrideRepository, _grantRepository);

            // Mock
            _servicePeriodOverrideRepository.GetServicePeriodOverridesAsync(Arg.Any<long>(), Arg.Any<long[]>(), Arg.Any<long[]>())
                                        .Returns(new List<ServicePeriod>());

            //Act
            var result = await sut.GetServicePeriodOverridesAsync(AAA_DEMO_COMPANY_COMPANY_ID, Arg.Any<long[]>(), Arg.Any<long[]>());

            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetCancellationExpenseTreatmentAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_bulkAccountingUpdateRepository, _expenseOverrideRepository, _grantCancellationRepository);

            // Mock
            _grantCancellationRepository.GetCancellationExpenseTreatmentAsync(Arg.Any<long>(), Arg.Any<long[]>(), Arg.Any<long[]>())
                                        .Returns(new List<CancellationExpenseTreatment>());

            //Act
            var result = await sut.GetCancellationExpenseTreatmentAsync(AAA_DEMO_COMPANY_COMPANY_ID, Arg.Any<long[]>(), Arg.Any<long[]>());

            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetForfeitureRateOverridetAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_bulkAccountingUpdateRepository, _expenseOverrideRepository, _grantCancellationRepository, _grantForfeitureRateOverrideRepository);

            // Mock
            _grantForfeitureRateOverrideRepository.GetForfeitureRateOverrideAsync(Arg.Any<long>(), Arg.Any<long[]>(), Arg.Any<long[]>())
                                        .Returns(new List<ForfeitureRateOverride>());

            //Act
            var result = await sut.GetForfeitureRateOverridesAsync(AAA_DEMO_COMPANY_COMPANY_ID, Arg.Any<long[]>(), Arg.Any<long[]>());

            //Assert
            result.Should().NotBeNull();
        }


        [Fact]
        public async Task DeleteServicePeriodOverridesAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_bulkAccountingUpdateRepository, _expenseOverrideRepository, _grantCancellationRepository, _grantForfeitureRateOverrideRepository, _servicePeriodOverrideRepository, _grantRepository);

            //Mock
            _servicePeriodOverrideRepository.DeleteServicePeriodOverridesAsync(Arg.Any<long[]>(), Arg.Any<long>()).Returns(new SaveResult());

            //Act
            var deleteServicePeriodOverrideResult = await sut.DeleteServicePeriodOverridesAsync(Arg.Any<long[]>(), AAA_DEMO_COMPANY_COMPANY_ID);

            //Assert
            deleteServicePeriodOverrideResult.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdateExpenseOverridesAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_bulkAccountingUpdateRepository, _expenseOverrideRepository);

            //Mock
            _bulkExpenseOverrideToUpdate = Substitute.For<IList<BulkExpenseOverride>>();
            _expenseOverrideRepository.AddExpenseOverridesAsync(_bulkExpenseOverrideToUpdate, AAA_DEMO_COMPANY_COMPANY_ID, USER_ID).Returns(new SaveResult());

            //Act
            var updateExpenseOverrideResult = await sut.UpdateExpenseOverridesAsync(_bulkExpenseOverrideToUpdate, AAA_DEMO_COMPANY_COMPANY_ID, USER_ID);

            //Assert
            updateExpenseOverrideResult.Successful.Should().BeTrue();
            updateExpenseOverrideResult.Errors.Count.Should().Be(0);
        }

        [Fact]
        public async Task DeleteExpenseOverridesAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_bulkAccountingUpdateRepository, _expenseOverrideRepository);

            //Mock
            _bulkExpenseOverrideToDelete = Substitute.For<IList<BulkExpenseOverrideDelete>>();
            _expenseOverrideRepository.DeleteExpenseOverridesAsync(_bulkExpenseOverrideToDelete, AAA_DEMO_COMPANY_COMPANY_ID).Returns(new SaveResult());

            //Act
            var deleteExpenseOverrideResult = await sut.DeleteExpenseOverridesAsync(_bulkExpenseOverrideToDelete, AAA_DEMO_COMPANY_COMPANY_ID);

            //Assert
            deleteExpenseOverrideResult.Successful.Should().BeTrue();
            deleteExpenseOverrideResult.Errors.Count.Should().Be(0);
        }

        private static BulkAccountingUpdateService CreateSubjectUnderTest(IBulkAccountingUpdateRepository bulkAccountingUpdateRepository = null, IExpenseOverrideRepository expenseOverrideRepository = null, IGrantCancellationRepository grantCancellationRepository = null, IForfeitureRateOverrideRepository grantForfeitureRateOverrideRepository = null, IServicePeriodOverrideRepository servicePeriodOverrideRepository = null, IGrantRepository grantRepository = null)
        [Fact]
        public async Task GetFairValueOverridesAsync_Test()
        {
            // Arrange
            var sut = CreateSubjectUnderTest(_bulkAccountingUpdateRepository, _expenseOverrideRepository, _grantCancellationRepository, _grantRepository, _servicePeriodOverrideRepository, _fairValueOverrideRepository);

            // Mock
            _fairValueOverrideRepository.GetFairValueOverridesAsync(Arg.Any<long>(), Arg.Any<long[]>(), Arg.Any<long[]>())
                                       .Returns(new List<FairValueOverride>());

            // Act
            var result = await sut.GetFairValueOverridesAsync(AAA_DEMO_COMPANY_COMPANY_ID, Arg.Any<long[]>(), Arg.Any<long[]>());

            // Assert
            result.Should().NotBeNull();
        }

        private static BulkAccountingUpdateService CreateSubjectUnderTest(IBulkAccountingUpdateRepository bulkAccountingUpdateRepository = null, IExpenseOverrideRepository expenseOverrideRepository = null, IGrantCancellationRepository grantCancellationRepository = null, IGrantRepository grantRepository = null, IServicePeriodOverrideRepository servicePeriodOverrideRepository = null, IFairValueOverrideRepository fairValueOverrideRepository = null)
        {
            return new BulkAccountingUpdateService(bulkAccountingUpdateRepository, expenseOverrideRepository, grantCancellationRepository, grantForfeitureRateOverrideRepository, servicePeriodOverrideRepository, grantRepository);
        }
    }
}
