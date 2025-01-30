using EM.BusinessLogic.FxRates;
using EM.DTO.Common;
using EM.Entities;
using EM.Entities.FxRates;
using EM.Entities.Repositories;
using EM.Entities.Views;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    // TODO: This is temporary removed from UnitTest because of the dependency on the database. Re-enable it once the database dependency is removed.
    //[Trait("TestCategory", "UnitTest")]
    public class FxRateRepositoryTests : BaseTest
    {
        private const string OverrideRateExists = "Override rate is already exists.";
        private const string OverrideRateNotFound = "Could not find the Fx override rate(s) to delete.";

        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA
        private const int PAGE_SIZE = 500;
        private const int PAGE_NO = 1;

        private readonly List<string> _currencies = new List<string> { "USD", "EUR" };
        private readonly Dictionary<string, List<string>> _filters = default;
        private readonly SortDTO _sort = default;
        private readonly int _userId;

        private readonly IOracleContext _dbContextMock;

        public FxRateRepositoryTests()
        {
            _userId = SessionScaffolder.GetUserId("ENGR");
            _dbContextMock = Substitute.For<IOracleContext>();
        }

        [Fact]
        public async Task GetExchangeRates_Empty_Test()
        {
            //Arrange.
            _dbContextMock.WithMockData(x =>
                x.VEmsFxRates, new List<V_EMS_FX_RATE>());

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var (rates, count) = await sut.GetExchangeRates(COMPANY_ID, _currencies, PAGE_SIZE, PAGE_NO, _filters, _sort);

            //Assert.
            rates.Should().BeNullOrEmpty();
            count.Should().Be(0);
        }

        [Fact]
        public async Task GetExchangeRates_Test()
        {
            //Arrange.
            _dbContextMock.WithMockData(x =>
                x.VEmsFxRates, new List<V_EMS_FX_RATE>()
            {
                new V_EMS_FX_RATE
                {
                    FXRATEID = 1,
                    COMPANYID = COMPANY_ID,
                    ASOFDATE = DateTime.Now,
                    CURRENCYCODE = _currencies.First(),
                    TARGETCURRENCYCODE = _currencies.Last(),
                    ISOVERRIDERATE = "Y"
                }
            });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var (rates, count) = await sut.GetExchangeRates(COMPANY_ID, _currencies, PAGE_SIZE, PAGE_NO, _filters, _sort);

            //Assert.
            rates.Should().NotBeNullOrEmpty();
            count.Should().Be(1);
        }

        [Fact]
        public async Task CreateOverrideRateAsync_AlreadyExists_Test()
        {
            //Arrange.
            var systemDate = DateTime.Now;
            var fxRateToCreate = new FxRateToCreate
            {
                AsOfDate = systemDate,
                FromCurrency = _currencies.First(),
                ToCurrency = _currencies.Last()
            };
            _dbContextMock.WithMockData(x =>
                x.EMS_FXRATE_OVERRIDES, new EMS_FXRATE_OVERRIDE
                {
                    COMPANYID = COMPANY_ID,
                    ASOFDATE = systemDate,
                    CURRENCYCODE = _currencies.First(),
                    TARGETCURRENCYCODE = _currencies.Last()
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.CreateOverrideRateAsync(_userId, ROLE_ID, COMPANY_ID, fxRateToCreate);

            //Assert.
            result.Successful.Should().BeFalse();
            result.Errors.Count.Should().BeGreaterThan(0);
            result.Errors.SelectMany(s => s).Should()
                .BeEquivalentTo((OverrideRateExists));
        }

        [Fact]
        public async Task CreateOverrideRateAsync_Test()
        {
            //Arrange.
            var fxRateToCreate = new FxRateToCreate
            {
                AsOfDate = DateTime.Now,
                FromCurrency = _currencies.First(),
                ToCurrency = _currencies.Last()
            };
            _dbContextMock.WithMockData(x =>
                x.EMS_FXRATE_OVERRIDES, new EMS_FXRATE_OVERRIDE());

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.CreateOverrideRateAsync(_userId, ROLE_ID, COMPANY_ID, fxRateToCreate);

            //Assert.
            result.Successful.Should().BeTrue();
        }

        [Fact]
        public async Task UpdateOverrideRateAsync_Test()
        {
            //Arrange.
            var systemDate = DateTime.Now;
            var ratesForOverride = new FxRateToUpdate
            {
                Id = 1,
                AsOfDate = systemDate,
                FromCurrency = _currencies.First(),
                ToCurrency = _currencies.Last(),
                HighRate = 1.23M
            };
            _dbContextMock.WithMockData(x =>
                x.EMS_FXRATE_OVERRIDES, new EMS_FXRATE_OVERRIDE
                {
                    FXRATEOVERRIDEID = 1,
                    COMPANYID = COMPANY_ID,
                    ASOFDATE = systemDate,
                    CURRENCYCODE = _currencies.First(),
                    TARGETCURRENCYCODE = _currencies.Last()
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.UpdateOverrideRateAsync(_userId, ROLE_ID, COMPANY_ID, ratesForOverride);

            //Assert.
            result.Successful.Should().BeTrue();
        }

        [Fact]
        public async Task UpdateOverrideRateAsync_OverrideFlow_Test()
        {
            //Arrange.
            var ratesForOverride = new FxRateToUpdate
            {
                Id = -999,
                AsOfDate = DateTime.Now,
                FromCurrency = _currencies.First(),
                ToCurrency = _currencies.Last(),
                HighRate = 1.23M
            };
            _dbContextMock.WithMockData(x =>
                x.EMS_FXRATE_OVERRIDES, new EMS_FXRATE_OVERRIDE());

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.UpdateOverrideRateAsync(_userId, ROLE_ID, COMPANY_ID, ratesForOverride);

            //Assert.
            result.Successful.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteOverrideRatesAsync_Invalid_Test()
        {
            //Arrange.
            var idToDelete = new decimal[] { -999 };
            _dbContextMock.WithMockData(x =>
                x.EMS_FXRATE_OVERRIDES, new EMS_FXRATE_OVERRIDE());

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.DeleteOverrideRatesAsync(COMPANY_ID, idToDelete);

            // Assert.
            result.Successful.Should().BeFalse();
            result.Errors.Count.Should().BeGreaterThan(0);
            result.Errors.SelectMany(s => s).Should()
                .BeEquivalentTo(OverrideRateNotFound);
        }

        [Fact]
        public async Task DeleteOverrideRatesAsync_Test()
        {
            //Arrange.
            var idToDelete = new decimal[] { 1 };
            _dbContextMock.WithMockData(x =>
                x.EMS_FXRATE_OVERRIDES, new EMS_FXRATE_OVERRIDE
                {
                    FXRATEOVERRIDEID = 1,
                    COMPANYID = COMPANY_ID,
                    ASOFDATE = DateTime.Now,
                    CURRENCYCODE = _currencies.First(),
                    TARGETCURRENCYCODE = _currencies.Last()
                });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.DeleteOverrideRatesAsync(COMPANY_ID, idToDelete);

            // Assert.
            result.Successful.Should().BeTrue();
        }

        #region Private Method

        private static FxRateRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new FxRateRepository(oracleContext);
        }

        #endregion
    }
}
