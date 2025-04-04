using EM.BusinessLogic.FieldLevelRestriction.Processors;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.DTO.BulkAccountingUpdate.Override;
using EM.DTO.BulkAccountingUpdate.Override.ExpenseOverride;
using EM.DTO.BulkAccountingUpdate.Override.FairValueOverride;
using EM.DTO.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.DTO.BulkAccountingUpdate.Override.GrantInfoOverride;
using EM.DTO.BulkAccountingUpdate.Override.ServicePeriodOverides;
using EM.Entities.Results;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using FluentAssertions;
using Newtonsoft.Json;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using ForfeitureRateOverrideDTO = EM.DTO.BulkAccountingUpdate.Override.ForfeitureRateOverride.ForfeitureRateOverrideDTO;

namespace EM.Tests.APIControllerTests
{
    public class BulkAccountingUpdateControllerTests : BaseTest
    {
        private const long COMPANY_ID = 111751; // AAA Demo Company
        private const int ROLE_ID = 22; // Stock Option Admin
        private const string InvalidUpdateParam = "Invalid request.";

        private readonly IBulkAccountingUpdateService _bulkAccountingUpdateService;
        public BulkAccountingUpdateControllerTests()
        {
            AutomapperFixture.Initialize();
            _bulkAccountingUpdateService = Substitute.For<IBulkAccountingUpdateService>();
        }


        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetExpenseOverrides_Test()
        {
            //Arrange.
            var sut = GenerateBulkAccountingUpdateController(_bulkAccountingUpdateService);
            var awardIds = new List<long>() { 1, 2 };
            var optionIds = new List<long>() { 1, 2 };
            var data = new OverrideRequest
            {
                AwardIds = awardIds,
                OptionIds = optionIds
            };
            //Act
            var response = await sut.GetExpenseOverrides(data);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedExpenses = JsonConvert.DeserializeObject<MetaData<List<BulkExpenseOverrideDTO>>>(await response.Content.ReadAsStringAsync());
            fetchedExpenses.Should().NotBeNull();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetGrantInfo_Test()
        {
            //Arrange.
            var sut = GenerateBulkAccountingUpdateController(_bulkAccountingUpdateService);
            var awardIds = new List<long>() { 1, 2 };
            var optionIds = new List<long>() { 1, 2 };
            var data = new OverrideRequest
            {
                AwardIds = awardIds,
                OptionIds = optionIds
            };

            //Act
            var response = await sut.GetGrantInfo(data);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedExpenses = JsonConvert.DeserializeObject<MetaData<List<BulkGrantInfoDTO>>>(await response.Content.ReadAsStringAsync());
            fetchedExpenses.Should().NotBeNull();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetServicePeriodOverridesAsync_Test()
        {
            //Arrange.
            var sut = GenerateBulkAccountingUpdateController();
            var inputData = new OverrideRequest
            {
                AwardIds = { 1, 2 },
                OptionIds = { 1, 2 }
            };

            //Act
            var response = await sut.GetServicePeriodOverridesAsync(inputData);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var servicePeriodOverride = JsonConvert.DeserializeObject<MetaData<List<ServicePeriodDTO>>>(await response.Content.ReadAsStringAsync());
            servicePeriodOverride.Should().NotBeNull();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetCancellationExpenseTreatmentAsync_Test()
        {
            //Arrange.
            var sut = GenerateBulkAccountingUpdateController();
            var inputData = new OverrideRequest
            {
                AwardIds = { 1, 2 },
                OptionIds = { 1, 2 }
            };

            //Act
            var response = await sut.GetCancellationExpenseTreatmentAsync(inputData);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var cancellationExpenseTreatment = JsonConvert.DeserializeObject<MetaData<List<CancellationExpenseTreatmentDTO>>>(await response.Content.ReadAsStringAsync());
            cancellationExpenseTreatment.Should().NotBeNull();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetForfeitureRateOverrideAsync_Test()
        {
            //Arrange.
            var sut = GenerateBulkAccountingUpdateController();
            var inputData = new OverrideRequest
            {
                AwardIds = { 1, 2 },
                OptionIds = { 1, 2 }
            };

            //Act
            var response = await sut.GetForfeitureRateOverridesAsync(inputData);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var forfeitureRateOverride = JsonConvert.DeserializeObject<MetaData<List<ForfeitureRateOverrideDTO>>>(await response.Content.ReadAsStringAsync());
            forfeitureRateOverride.Should().NotBeNull();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task UpdateforfeitureRateOverideAsync_Test()
        {
            //Arrange
            var sut = GenerateBulkAccountingUpdateController();
            var updateForfeitureRateOverrideDTO = new List<ForfeitureRateOverrideUpdateDTO>
            {
                new ForfeitureRateOverrideUpdateDTO
                {
                    AsOfDate = DateTime.Now,
                    ForfeiturePercentage =4,
                    VestingDate= DateTime.Now,
                    ForfeitureRateId=1,
                    AwardId=500
                }
            };
            //Act
            var response = await sut.UpdateForfeitureRateOverrideAsync(updateForfeitureRateOverrideDTO);

            //Assert
            var updatedForfeitureRateOverride = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            updatedForfeitureRateOverride.Should().NotBeNull();
            updatedForfeitureRateOverride.Successful.Should().BeTrue();
            updatedForfeitureRateOverride.Errors.Count.Should().Be(0);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task CreateforfeitureRateOverideAsync_Test()
        {
            //Arrange
            var sut = GenerateBulkAccountingUpdateController();
            var createForfeitureRateOverrideDTO = new List<ForfeitureRateOverideCreateDTO>
            {
                new ForfeitureRateOverideCreateDTO
                {
                    AsOfDate = DateTime.Now,
                    ForfeiturePercentage =4,
                    VestingDate= DateTime.Now,
                    AwardId=500
                }
            };
            //Act
            var response = await sut.AddNewForfeitureRate(createForfeitureRateOverrideDTO);

            //Assert
            var createForfeitureRateOverride = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            createForfeitureRateOverride.Should().NotBeNull();
            createForfeitureRateOverride.Successful.Should().BeTrue();
            createForfeitureRateOverride.Errors.Count.Should().Be(0);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task DeleteServicePeriodOverridesAsync_Test()
        {
            //Arrange
            var sut = GenerateBulkAccountingUpdateController();
            long[] overrideIds = new long[] { 1, 2 };

            //Act
            var deleteServicePeriodOverrideResponse = await sut.DeleteServicePeriodOverridesAsync(overrideIds);

            //Assert
            deleteServicePeriodOverrideResponse.Should().BeAssignableTo<HttpResponseMessage>();
            deleteServicePeriodOverrideResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var deleteServicePeriodOverrideResult = JsonConvert.DeserializeObject<SaveResult>(await deleteServicePeriodOverrideResponse.Content.ReadAsStringAsync());

            deleteServicePeriodOverrideResult.Should().NotBeNull();
            deleteServicePeriodOverrideResult.Successful.Should().BeTrue();
            deleteServicePeriodOverrideResult.Errors.Count.Should().Be(0);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task ShouldDeleteForfeitureRateOverrides()
        {
            //Arrange
            var sut = GenerateBulkAccountingUpdateController();
            long[] overrideIds = new long[] { 1, 2 };

            //Act
            var deleteForfeitureRateOverrideResponse = await sut.DeleteForfeitureRateOverridesAsync(overrideIds);

            //Assert
            deleteForfeitureRateOverrideResponse.Should().BeAssignableTo<HttpResponseMessage>();
            deleteForfeitureRateOverrideResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var deleteForfeitureRateOverrideResult = JsonConvert.DeserializeObject<SaveResult>(await deleteForfeitureRateOverrideResponse.Content.ReadAsStringAsync());

            deleteForfeitureRateOverrideResult.Should().NotBeNull();
            deleteForfeitureRateOverrideResult.Successful.Should().BeTrue();
            deleteForfeitureRateOverrideResult.Errors.Count.Should().Be(0);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task DeleteFairValueOverridesAsync_Test()
        {
            // Arrange.
            var sut = GenerateBulkAccountingUpdateController();
            var fairValueOverrideDeleteDTO = new List<FairValueOverrideDeleteDTO>()
            {
                new FairValueOverrideDeleteDTO {
                OverrideId= 1,
                GrantType= "O"
                }
            };

            //Act.
            var response = await sut.DeleteFairValueOverridesAsync(fairValueOverrideDeleteDTO);

            //Assert
            var deleteFairValueOverrideResult = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());
            deleteFairValueOverrideResult.Should().NotBeNull();
            deleteFairValueOverrideResult.Successful.Should().BeTrue();
            deleteFairValueOverrideResult.Errors.Count.Should().Be(0);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task AddFairValueOverrideAsync_Test()
        {
            //Arrange
            var sut = GenerateBulkAccountingUpdateController();
            var fairValueOverrideAddDTO = new List<FairValueOverrideAddDTO>
            {
                new FairValueOverrideAddDTO
                {
                    AsOfDate= DateTime.Now,
                    FairValue = 1,
                    VestDate = DateTime.Now,
                    MarketPrice = 1,
                    PurchasePrice = 1,
                    VolatilityRate = 1,
                    ExpectedTerm = 1,
                    RiskFreeInterestRate = 1,
                    DividendYield = 1,
                    AccountingStandard = "FAS"
                }
            };

            //Act
            var fairValueOverrideAddResponse = await sut.AddFairValueOverridesAsync(fairValueOverrideAddDTO);

            //Assert
            var fairValueOverrideResult = JsonConvert.DeserializeObject<SaveResult>(await fairValueOverrideAddResponse.Content.ReadAsStringAsync());

            fairValueOverrideResult.Should().NotBeNull();
            fairValueOverrideResult.Successful.Should().BeTrue();
            fairValueOverrideResult.Errors.Count.Should().Be(0);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task UpdateFairValueOverrideAsync_Test()
        {
            //Arrange
            var sut = GenerateBulkAccountingUpdateController();
            var fairValueOverrideUpdateDTO = new List<FairValueOverrideUpdateDTO>
            {
                new FairValueOverrideUpdateDTO
                {
                    OverrideId = 1,
                    AsOfDate= DateTime.Now,
                    FairValue = 1,
                    VestDate = DateTime.Now,
                    MarketPrice = 1,
                    PurchasePrice = 1,
                    VolatilityRate = 1,
                    ExpectedTerm = 1,
                    RiskFreeInterestRate = 1,
                    DividendYield = 1,
                    AccountingStandard = "FAS"
                }
            };

            //Act
            var fairValueOverrideUpdateResponse = await sut.UpdateFairValueOverridesAsync(fairValueOverrideUpdateDTO);

            //Assert
            var fairValueOverrideUpdateResult = JsonConvert.DeserializeObject<SaveResult>(await fairValueOverrideUpdateResponse.Content.ReadAsStringAsync());

            fairValueOverrideUpdateResult.Should().NotBeNull();
            fairValueOverrideUpdateResult.Successful.Should().BeTrue();
            fairValueOverrideUpdateResult.Errors.Count.Should().Be(0);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task AddFairValueOverrideAsync_InvalidTest()
        {
            //Arrange
            var sut = GenerateBulkAccountingUpdateController();

            //Act
            var fairValueOverrideInvalidResponse = await sut.AddFairValueOverridesAsync(default);

            //Assert
            var fairValueOverrideInvalidResult = JsonConvert.DeserializeObject<SaveResult>(await fairValueOverrideInvalidResponse.Content.ReadAsStringAsync());

            fairValueOverrideInvalidResult.Should().NotBeNull();
            fairValueOverrideInvalidResult.Successful.Should().BeFalse();
            fairValueOverrideInvalidResult.Errors.Count.Should().Be(1);
            fairValueOverrideInvalidResult.Errors[0].Should().Be(InvalidUpdateParam);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task UpdateExpenseOverridesAsync_Test()
        {
            //Arrange
            var sut = GenerateBulkAccountingUpdateController();
            var updateExpenseOverridesDTO = new List<BulkExpenseOverrideDTO>
            {
                new BulkExpenseOverrideDTO
                {
                    AsOfDate = DateTime.Now,
                    CommonEquivalentExpenseToDate = 1,
                    Currency = "USD",
                    DisplayName = "Name",
                    EquityHolderCode = "001",
                    ExpenseToDate = 1,
                    GrantId = 1,
                    GrantNumber = "1001",
                    GrantType = "RSU",
                    VestedExpense = 1
                }
            };
            //Act
            var response = await sut.UpdateExpenseOverridesAsync(updateExpenseOverridesDTO);

            //Assert
            var updatedExpenseOverride = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            updatedExpenseOverride.Should().NotBeNull();
            updatedExpenseOverride.Successful.Should().BeTrue();
            updatedExpenseOverride.Errors.Count.Should().Be(0);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task UpdateExpenseOverridesAsync_Invalid_Test()
        {
            //Arrange
            var sut = GenerateBulkAccountingUpdateController();

            //Act
            var response = await sut.UpdateExpenseOverridesAsync(default);

            //Assert
            var updatedExpenseOverride = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            updatedExpenseOverride.Should().NotBeNull();
            updatedExpenseOverride.Successful.Should().BeFalse();
            updatedExpenseOverride.Errors.Count.Should().Be(1);
            updatedExpenseOverride.Errors[0].Should().Be(InvalidUpdateParam);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task DeleteExpenseOverridesAsync_Test()
        {
            // Arrange.
            var sut = GenerateBulkAccountingUpdateController();
            var bulkExpenseOverrideDeleteDTO = new List<BulkExpenseOverrideDeleteDTO>()
            {
                new BulkExpenseOverrideDeleteDTO {
                AsOfDate = DateTime.UtcNow,
                GrantId = 1,
                GrantType = "O"
                }
            };

            //Act.
            var response = await sut.DeleteExpenseOverridesAsync(bulkExpenseOverrideDeleteDTO);

            //Assert
            var deleteExpenseOverrideResult = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());
            deleteExpenseOverrideResult.Should().NotBeNull();
            deleteExpenseOverrideResult.Successful.Should().BeTrue();
            deleteExpenseOverrideResult.Errors.Count.Should().Be(0);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetFairValueOverridesAsync_Test()
        {
            //Arrange.
            var sut = GenerateBulkAccountingUpdateController();
            var inputData = new OverrideRequest
            {
                AwardIds = { 7848172 },
                OptionIds = { 9174188 }
            };

            //Act
            var response = await sut.GetFairValueOverridesAsync(inputData);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fairValueOverride = JsonConvert.DeserializeObject<MetaData<List<FairValueOverrideDTO>>>(await response.Content.ReadAsStringAsync());
            fairValueOverride.Should().NotBeNull();
        }

        private BulkAccountingUpdateController GenerateBulkAccountingUpdateController(IBulkAccountingUpdateService bulkAccountingUpdateService = null, MaskingHelper maskingHelper = null, IFeatureRepository featureRepository = null)
        {
            string sUId = string.Empty;
            if (bulkAccountingUpdateService == null)
            {
                sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
                SessionScaffolder.Setup(sUId, ROLE_ID, (int)COMPANY_ID);
            }

            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId)
                ? controllerContextGenerator.GenerateEmptyControllerContext()
                : controllerContextGenerator.GenerateControllerContext(sUId);

            var controller = new BulkAccountingUpdateController(bulkAccountingUpdateService ?? BulkAccountingUpdateService, maskingHelper ?? MaskingHelper, featureRepository ?? FeatureRepository)
            {
                ControllerContext = context
            };

            return controller;
        }
    }
}
