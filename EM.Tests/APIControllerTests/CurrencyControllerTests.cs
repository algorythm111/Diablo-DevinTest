using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO;
using EM.DTO.FxRates;
using EM.Entities.Results;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using FluentAssertions;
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
    [Trait("TestCategory", "IntegrationTest")]
    public class CurrencyControllerTests : BaseTest
    {
        #region Const Variables

        private const string InvalidCompany = "Invalid company.";
        private const string InvalidCurrencySettings = "Currency setting is not configured for this company.";
        private const string MultiCurrencyNotAllowed = "Multi currency is not allowed for this company.";

        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA
        private const int PAGE_SIZE = 500;
        private const int PAGE_NO = 1;

        #endregion

        private string _filters = string.Empty;
        private string _sort = string.Empty;

        private readonly ICompanyRepository _companyRepo;
        private readonly CurrencyController _sut;

        public CurrencyControllerTests()
        {
            AutomapperFixture.Initialize();
            _companyRepo = Substitute.For<ICompanyRepository>();
            _sut = GenerateCurrencyController(_companyRepo);
        }

        [Fact]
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
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var rateCreated = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());
            rateCreated.Should().NotBeNull();
            rateCreated.Successful.Should().BeTrue();
            rateCreated.RecordsChanged.Should().Be(1);
        }

        [Fact]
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
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var errorMessage = JsonConvert.DeserializeObject<string>(await response.Content.ReadAsStringAsync());
            errorMessage.Should().Be(InvalidCompany);
        }

        [Fact]
        public async Task GetExchangeRateAsync_ReturnBadRequest_InvalidCurrencySettings_Test()
        {
            //Arrange.
            var company = new Company();

            // Mock
            _companyRepo.GetBasicCompanyById(Arg.Any<int>()).Returns(company);

            //Act.
            var response = await _sut.GetExchangeRateAsync(PAGE_SIZE, PAGE_NO, _filters, _sort);

            // Assert.
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var errorMessage = JsonConvert.DeserializeObject<string>(await response.Content.ReadAsStringAsync());
            errorMessage.Should().Be(InvalidCurrencySettings);
        }

        [Fact]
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
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var errorMessage = JsonConvert.DeserializeObject<string>(await response.Content.ReadAsStringAsync());
            errorMessage.Should().Be(MultiCurrencyNotAllowed);
        }

        [Fact]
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
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var fxRates = JsonConvert.DeserializeObject<MetaData<IList<FxRateViewResultDTO>>>(await response.Content.ReadAsStringAsync());
            fxRates.Should().NotBeNull();
            fxRates.Data.Count.Should().Be(PAGE_SIZE);
        }

        [Fact]
        public async Task DeleteExchangeRateAsyncTest()
        {
            //Arrange.
            var rateToUpdate = await GetLastFxRateOverride();
            decimal[] rateIds = { rateToUpdate.Id };

            //Act.
            var response = await _sut.DeleteExchangeRateAsync(rateIds);

            // Assert.
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var rateDeleted = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());
            rateDeleted.Should().NotBeNull();
            rateDeleted.Successful.Should().BeTrue();
        }

        [Fact]
        public async Task UpdateExchangeRateAsyncTest()
        {
            //Arrange.
            var rateToUpdate = await GetLastFxRateOverride();

            //Act.
            var response = await _sut.UpdateExchangeRateAsync(rateToUpdate);

            // Assert.
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var rateUpdated = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());
            rateUpdated.Should().NotBeNull();
            rateUpdated.Successful.Should().BeTrue();
            rateUpdated.RecordsChanged.Should().Be(1);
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
