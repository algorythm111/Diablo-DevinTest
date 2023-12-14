using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.DTO.FxRates;
using EM.Entities.Results;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using Newtonsoft.Json;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class CurrencyControllerTests : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA
        private const int PAGE_SIZE = 500;
        private const int PAGE_NO = 1;

        private string _filters = string.Empty;
        private string _sort = string.Empty;

        private readonly ICompanyRepository _companyRepo;
        private readonly IFxRateRepository _fxRateRepo;
        private readonly CurrencyController _sut;

        public CurrencyControllerTests()
        {
            AutomapperFixture.Initialize();
            _companyRepo = Substitute.For<ICompanyRepository>();
            _fxRateRepo = Substitute.For<IFxRateRepository>();
            _sut = GenerateCurrencyController(_companyRepo);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task CreateExchangeRateAsyncTest()
        {
            //Arrange.
            var rate = new FxRateToCreateDTO
            {
                AsOfDate = DateTime.Now,
                FromCurrency = "INR",
                ToCurrency = "GBP"
            };

            //Act.
            var response = await _sut.CreateExchangeRateAsync(rate);

            // Assert.
            var successResult = Assert.IsType<HttpResponseMessage>(response);
            Assert.Equal(HttpStatusCode.OK, successResult.StatusCode);
            var rateCreated = Assert.IsType<SaveResult>(
                JsonConvert.DeserializeObject<SaveResult>(
                    await successResult.Content.ReadAsStringAsync()));
            Assert.NotNull(rateCreated);
            Assert.True(rateCreated.Successful);
            Assert.Equal(1, rateCreated.RecordsChanged);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task GetExchangeRateAsync_ReturnBadRequest_InvalidCompany_Test()
        {
            //Arrange.
            _sort = "{\"sortColumn\":\"highRate\",\"sortDescending\":true}";
            _filters = "{\"targetCurrencyCode\":[\"cny\"]}";

            // Mock
            _companyRepo.GetBasicCompanyById(Arg.Any<int>()).Returns(default(Company));

            //Act.
            var response = await _sut.GetExchangeRateAsync(PAGE_SIZE, PAGE_NO, _filters, _sort);

            // Assert.
            var badRequestResult = Assert.IsType<HttpResponseMessage>(response);
            Assert.Equal(HttpStatusCode.BadRequest, badRequestResult.StatusCode);
            var errorMessage = JsonConvert.DeserializeObject<string>(await response.Content.ReadAsStringAsync());
            Assert.Equal(CurrencyController.InvalidCompany, errorMessage);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task GetExchangeRateAsync_ReturnBadRequest_InvalidCurrencySettings_Test()
        {
            //Arrange.
            var company = new Company();

            // Mock
            _companyRepo.GetBasicCompanyById(Arg.Any<int>()).Returns(company);

            //Act.
            var response = await _sut.GetExchangeRateAsync(PAGE_SIZE, PAGE_NO, _filters, _sort);

            // Assert.
            var badRequestResult = Assert.IsType<HttpResponseMessage>(response);
            Assert.Equal(HttpStatusCode.BadRequest, badRequestResult.StatusCode);
            var errorMessage =
                Assert.IsType<string>(
                    JsonConvert.DeserializeObject<string>(await badRequestResult.Content.ReadAsStringAsync()));
            Assert.Equal(CurrencyController.InvalidCurrencySettings, errorMessage);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task GetExchangeRateAsync_ReturnBadRequest_MultiCurrencyNotAllowed_Test()
        {
            //Arrange.
            var company = new Company
            {
                CurrencySettings = new CurrencySettings()
            };

            // Mock
            _companyRepo.GetBasicCompanyById(Arg.Any<int>()).Returns(company);

            //Act.
            var response = await _sut.GetExchangeRateAsync(PAGE_SIZE, PAGE_NO, _filters, _sort);

            // Assert.
            var badRequestResult = Assert.IsType<HttpResponseMessage>(response);
            Assert.Equal(HttpStatusCode.BadRequest, badRequestResult.StatusCode);
            var errorMessage =
                Assert.IsType<string>(
                    JsonConvert.DeserializeObject<string>(await badRequestResult.Content.ReadAsStringAsync()));
            Assert.Equal(CurrencyController.MultiCurrencyNotAllowed, errorMessage);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task GetExchangeRateAsync_Test()
        {
            //Arrange.
            var company = new Company
            {
                CurrencySettings = new CurrencySettings
                {
                    AllowMultiCurrency = true,
                    Currencies = new List<CurrencyInfo>
                    {
                        new CurrencyInfo("USD"),
                        new CurrencyInfo("EUR")
                    }
                }
            };

            // Mock
            _companyRepo.GetBasicCompanyById(Arg.Any<int>()).Returns(company);

            //Act.
            var response = await _sut.GetExchangeRateAsync(PAGE_SIZE, PAGE_NO, _filters, _sort);

            // Assert.
            var successResult = Assert.IsType<HttpResponseMessage>(response);
            Assert.Equal(HttpStatusCode.OK, successResult.StatusCode);
            var fxRates = Assert.IsType<MetaData<IList<FxRateViewResultDTO>>>(
                JsonConvert.DeserializeObject<MetaData<IList<FxRateViewResultDTO>>>(
                    await successResult.Content.ReadAsStringAsync()));
            Assert.NotNull(fxRates);
            Assert.Equal(PAGE_SIZE, fxRates.Data.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task DeleteExchangeRateAsyncTest()
        {
            //Arrange.
            var rateToUpdate = await GetLastFxRateOverride();
            decimal[] rateIds = { rateToUpdate.Id };

            //Act.
            var response = await _sut.DeleteExchangeRateAsync(rateIds);

            // Assert.
            var successResult = Assert.IsType<HttpResponseMessage>(response);
            Assert.Equal(HttpStatusCode.OK, successResult.StatusCode);
            var rateDeleted = Assert.IsType<SaveResult>(
                JsonConvert.DeserializeObject<SaveResult>(
                    await successResult.Content.ReadAsStringAsync()));
            Assert.NotNull(rateDeleted);
            Assert.True(rateDeleted.Successful);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task UpdateExchangeRateAsyncTest()
        {
            //Arrange.
            var rateToUpdate = await GetLastFxRateOverride();

            //Act.
            var response = await _sut.UpdateExchangeRateAsync(rateToUpdate);

            // Assert.
            var successResult = Assert.IsType<HttpResponseMessage>(response);
            Assert.Equal(HttpStatusCode.OK, successResult.StatusCode);
            var rateUpdated = Assert.IsType<SaveResult>(
                JsonConvert.DeserializeObject<SaveResult>(
                    await successResult.Content.ReadAsStringAsync()));
            Assert.NotNull(rateUpdated);
            Assert.True(rateUpdated.Successful);
            Assert.Equal(1, rateUpdated.RecordsChanged);
        }

        private async Task<FxRateToUpdateDTO> GetLastFxRateOverride()
        {
            var fxRateData = await Database.EMS_FXRATE_OVERRIDES
                .OrderByDescending(o => o.FXRATEOVERRIDEID)
                .Take(1)
                .Select(s => new FxRateToUpdateDTO
                {
                    Id = s.FXRATEOVERRIDEID,
                    AsOfDate = s.ASOFDATE,
                    FromCurrency = s.CURRENCYCODE,
                    ToCurrency = s.TARGETCURRENCYCODE
                })
                .FirstOrDefaultAsync();

            return fxRateData;
        }

        private CurrencyController GenerateCurrencyController(ICompanyRepository companyRepo = null)
        {
            var sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
            SessionScaffolder.Setup(sUId, ROLE_ID, COMPANY_ID);
            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId) ?
                controllerContextGenerator.GenerateEmptyControllerContext() :
                controllerContextGenerator.GenerateControllerContext(sUId);

            var controller = new CurrencyController(companyRepo ?? CompanyRepository, CurrencyRatesProvider, FxRateRepository)
            {
                ControllerContext = context
            };

            return controller;
        }

    }
}
