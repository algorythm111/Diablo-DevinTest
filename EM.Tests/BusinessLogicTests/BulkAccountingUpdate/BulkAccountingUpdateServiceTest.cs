using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.BusinessLogic.BulkAccountingUpdate.Override.CancellationExpenseTreatment;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ExpenseOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Services;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Tests.Fixtures;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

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
        private IList<FairValueOverrideDelete> _fairValueOverrideToDelete;
        private IList<FairValueOverrideAdd> _fairValueOverrideToAdd;
        private IList<FairValueOverrideUpdate> _fairValueOverrideToUpdate;
        private readonly IForfeitureRateOverrideRepository _grantForfeitureRateOverrideRepository;
        private IList<ForfeitureRateOverrideUpdate> _forfeitureRateOverrideUpdate;
        private IList<ForfeitureRateOverrideCreate> _forfeitureRateOverrideCreate;
        private readonly IFeatureRepository _featureRepository;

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
            _featureRepository = Substitute.For<IFeatureRepository>();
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
                                        .Returns(new List<ServicePeriodGet>());

            //Act
            var result = await sut.GetServicePeriodOverridesAsync(AAA_DEMO_COMPANY_COMPANY_ID, Arg.Any<long[]>(), Arg.Any<long[]>());

            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task DeleteFairValueOverridesAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_bulkAccountingUpdateRepository, _expenseOverrideRepository, _grantCancellationRepository, _grantForfeitureRateOverrideRepository, _servicePeriodOverrideRepository, _grantRepository, _fairValueOverrideRepository);

            //Mock
            _fairValueOverrideToDelete = Substitute.For<IList<FairValueOverrideDelete>>();
            _fairValueOverrideRepository.DeleteFairValueOverridesAsync(_fairValueOverrideToDelete, AAA_DEMO_COMPANY_COMPANY_ID).Returns(new SaveResult());

            //Act
            var deleteFairValueOverrideResult = await sut.DeleteFairValueOverridesAsync(_fairValueOverrideToDelete, AAA_DEMO_COMPANY_COMPANY_ID);

            //Assert
            deleteFairValueOverrideResult.Successful.Should().BeTrue();
            deleteFairValueOverrideResult.Errors.Count.Should().Be(0);
        }

        [Fact]
        public async Task ShouldDeleteForfeitureRateOverrides()
        {
            //Arrange
            var overrideIds = new long[] { 1, 2, 3 };
            var sut = CreateSubjectUnderTest(_bulkAccountingUpdateRepository, _expenseOverrideRepository, _grantCancellationRepository, _grantForfeitureRateOverrideRepository, _servicePeriodOverrideRepository, _grantRepository, _fairValueOverrideRepository);

            //Mock
            _grantForfeitureRateOverrideRepository.DeleteForfeitureRateOverridesAsync(overrideIds, AAA_DEMO_COMPANY_COMPANY_ID).Returns(new SaveResult());

            //Act
            var deleteForfeitureRateOverrideResult = await sut.DeleteForfeitureRateOverridesAsync(overrideIds, AAA_DEMO_COMPANY_COMPANY_ID);

            //Assert
            deleteForfeitureRateOverrideResult.Successful.Should().BeTrue();
            deleteForfeitureRateOverrideResult.Errors.Count.Should().Be(0);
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
        public async Task UpdateForfeitureRateOverrideAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_bulkAccountingUpdateRepository, null, null, _grantForfeitureRateOverrideRepository, null, null, null, null, null);

            //Mock
            _forfeitureRateOverrideUpdate = Substitute.For<IList<ForfeitureRateOverrideUpdate>>();
            _grantForfeitureRateOverrideRepository.UpdateForfeitureRateOverridesAsync(_forfeitureRateOverrideUpdate, USER_ID, AAA_DEMO_COMPANY_COMPANY_ID).Returns(new SaveResult());

            //Act
            var updateForfeitureRateOverrideResult = await sut.UpdateForfeitureRateOverrideAsync(_forfeitureRateOverrideUpdate, USER_ID, AAA_DEMO_COMPANY_COMPANY_ID);

            //Assert
            updateForfeitureRateOverrideResult.Successful.Should().BeTrue();
            updateForfeitureRateOverrideResult.Errors.Count.Should().Be(0);
        }

        [Fact]
        public async Task CreateForfeitureRateOverrideAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_bulkAccountingUpdateRepository, null, null, _grantForfeitureRateOverrideRepository, null, null, null, null, null);

            //Mock
            _forfeitureRateOverrideCreate = Substitute.For<IList<ForfeitureRateOverrideCreate>>();
            _grantForfeitureRateOverrideRepository.CreateForfeitureRateOverridesAsync(_forfeitureRateOverrideCreate, USER_ID, AAA_DEMO_COMPANY_COMPANY_ID).Returns(new SaveResult());

            //Act
            var createForfeitureRateOverrideResult = await sut.CreateForfeitureRateOverrideAsync(_forfeitureRateOverrideCreate, USER_ID, AAA_DEMO_COMPANY_COMPANY_ID);

            //Assert
            createForfeitureRateOverrideResult.Successful.Should().BeTrue();
            createForfeitureRateOverrideResult.Errors.Count.Should().Be(0);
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
        public async Task AddFairValueOverrideAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(fairValueOverrideRepository: _fairValueOverrideRepository);

            //Mock
            _fairValueOverrideToAdd = Substitute.For<IList<FairValueOverrideAdd>>();
            _fairValueOverrideRepository.AddFairValueOverridesAsync(_fairValueOverrideToAdd, AAA_DEMO_COMPANY_COMPANY_ID, USER_ID).Returns(new SaveResult());

            //Act
            var fairValueOverrideAddResult = await sut.AddFairValueOverridesAsync(_fairValueOverrideToAdd, AAA_DEMO_COMPANY_COMPANY_ID, USER_ID);

            //Assert
            fairValueOverrideAddResult.Successful.Should().BeTrue();
            fairValueOverrideAddResult.Errors.Count.Should().Be(0);
        }
        
        [Fact]
        public async Task UpdateFairValueOverrideAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(fairValueOverrideRepository: _fairValueOverrideRepository);

            //Mock
            _fairValueOverrideToUpdate = Substitute.For<IList<FairValueOverrideUpdate>>();
            _fairValueOverrideRepository.UpdateFairValueOverridesAsync(_fairValueOverrideToUpdate, AAA_DEMO_COMPANY_COMPANY_ID, USER_ID).Returns(new SaveResult());

            //Act
            var fairValueOverrideUpdateResult = await sut.UpdateFairValueOverridesAsync(_fairValueOverrideToUpdate, AAA_DEMO_COMPANY_COMPANY_ID, USER_ID);

            //Assert
            fairValueOverrideUpdateResult.Successful.Should().BeTrue();
            fairValueOverrideUpdateResult.Errors.Count.Should().Be(0);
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

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task GetFairValueOverridesAsync_ForPerformanceHybridModelFeature(bool enabled)
        {
            // Arrange: 

            var mockFairValueOverrides = new List<FairValueOverride>()
            {
                new FairValueOverride
                {
                    PerformanceAwardTypeId = 1,
                    AwardType = "PSU",
                    IsAutogenerated = false,
                    VestDate = DateTime.Now.AddMonths(6),
                    MetricNumber = 100,
                    IsHybridModel = true
                }
            };
            long[] awardIds = { 1, 2, 3 };
            var featureEnabledResult = new IsFeatureEnabledResult(
                new Feature { }, enabled, true, new List<int>() { 1, 2, 3 });
            IAwardEnumTranslator _awardEnumTranslator = new AwardEnumTranslator();
            _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, AAA_DEMO_COMPANY_COMPANY_ID)
                                      .Returns(featureEnabledResult);

            var sut = CreateSubjectUnderTest(fairValueOverrideRepository: _fairValueOverrideRepository, featureRepository: _featureRepository, awardEnumTranslator: _awardEnumTranslator);


            _fairValueOverrideRepository.GetFairValueOverridesForAwardsAsync(Arg.Any<long>(), Arg.Any<long[]>())
                                        .Returns(mockFairValueOverrides);

            _fairValueOverrideRepository.GetFairValueOverridesForOptionsAsync(Arg.Any<long>(), Arg.Any<long[]>())
                                        .Returns(mockFairValueOverrides);


            // Act: Call the method under test
            var result = await sut.GetFairValueOverridesAsync(AAA_DEMO_COMPANY_COMPANY_ID, awardIds, awardIds);

            // Assert: Verify the results
            var fairValueOverride = result.First();
            Assert.NotNull(fairValueOverride);
            Assert.Contains(result, r => r.VestDate == null == !enabled);
            Assert.Contains(result, r => r.MetricNumber == null == !enabled);
        }

        [Theory]
        [InlineData("PNQ")]
        [InlineData("PSU")]
        public async Task GetFairValueOverridesAsync_ForPerformanceHybridGrants(string grantType)
        {
            // Arrange: 

            var mockFairValueOverrides = new List<FairValueOverride>()
            {
                new FairValueOverride
                {
                    PerformanceAwardTypeId = 1,
                    AwardType = grantType,
                    IsAutogenerated = false,
                    VestDate = DateTime.Now.AddMonths(6),
                    MetricNumber = 100,
                    IsHybridModel = true
                }
            };
            long[] awardIds = { 1, 2, 3 };
            var featureEnabledResult = new IsFeatureEnabledResult(
                new Feature { }, true, true, new List<int>() { 1, 2, 3 });

            _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, AAA_DEMO_COMPANY_COMPANY_ID)
                                      .Returns(featureEnabledResult);

            IAwardEnumTranslator _awardEnumTranslator = new AwardEnumTranslator();

            var sut = CreateSubjectUnderTest(fairValueOverrideRepository: _fairValueOverrideRepository, featureRepository: _featureRepository, awardEnumTranslator: _awardEnumTranslator);


            _fairValueOverrideRepository.GetFairValueOverridesForAwardsAsync(Arg.Any<long>(), Arg.Any<long[]>())
                                        .Returns(mockFairValueOverrides);

            _fairValueOverrideRepository.GetFairValueOverridesForOptionsAsync(Arg.Any<long>(), Arg.Any<long[]>())
                                        .Returns(mockFairValueOverrides);


            // Act: Call the method under test
            var result = await sut.GetFairValueOverridesAsync(AAA_DEMO_COMPANY_COMPANY_ID, awardIds, awardIds);

            // Assert: Verify the results
            var fairValueOverride = result.First();
            Assert.NotNull(fairValueOverride);
            Assert.Contains(result, r => (r.MetricNumber == null) == (grantType == "PNQ"));
            Assert.Contains(result, r => (r.MetricNumber != null) == (grantType == "PSU"));
        }

        private static BulkAccountingUpdateService CreateSubjectUnderTest(IBulkAccountingUpdateRepository bulkAccountingUpdateRepository = null, IExpenseOverrideRepository expenseOverrideRepository = null, IGrantCancellationRepository grantCancellationRepository = null, IForfeitureRateOverrideRepository grantForfeitureRateOverrideRepository = null, IServicePeriodOverrideRepository servicePeriodOverrideRepository = null, IGrantRepository grantRepository = null, IFairValueOverrideRepository fairValueOverrideRepository = null, IAwardEnumTranslator awardEnumTranslator = null, IFeatureRepository featureRepository = null)
        {
            return new BulkAccountingUpdateService(bulkAccountingUpdateRepository, expenseOverrideRepository, grantCancellationRepository, grantForfeitureRateOverrideRepository, servicePeriodOverrideRepository, grantRepository, fairValueOverrideRepository, awardEnumTranslator, featureRepository);
        }
    }
}
