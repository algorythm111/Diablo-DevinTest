using EM.BusinessLogic.FxRates;
using EM.DTO.Common;
using EM.Tests.EntityTests.Repositories;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class FxRateRepositoryTests : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA
        private const int PAGE_SIZE = 500;
        private const int PAGE_NO = 1;
        private readonly Dictionary<string, List<string>> _filters = default;
        private readonly SortDTO _sort = default;
        private readonly int _userId;

        public FxRateRepositoryTests()
        {
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Fact]
        public async Task GetExchangeRates_Empty_Test()
        {
            //Arrange.
            IEnumerable<string> currencies = default;

            //Act.
            var (items, count) = await FxRateRepository.GetExchangeRates(COMPANY_ID, currencies, PAGE_SIZE, PAGE_NO, _filters, _sort);

            //Assert.
            items.Should().BeNullOrEmpty();
            count.Should().Be(0);
        }

        [Theory]
        [MemberData(nameof(DocumentManagementRepositoryTestData.GetEnvelopeDocumentLibraryList.Should_SelectEnvelopeData), MemberType = typeof(DocumentManagementRepositoryTestData.GetEnvelopeDocumentLibraryList))]
        public async Task GetExchangeRates_Test()
        {
            //Arrange.
            var currencies = new List<string> { "USD" };

            //Act.
            var (items, count) = await FxRateRepository.GetExchangeRates(COMPANY_ID, currencies, PAGE_SIZE, PAGE_NO, _filters, _sort);

            //Assert.
            items.Should().NotBeNullOrEmpty();
            count.Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task CreateOverrideRateAsync_AlreadyExists_Test()
        {
            //Arrange.
            var lastOverrideRate = await GetLastFxRateOverride();
            var fxRateToCreate = new FxRateToCreate
            {
                AsOfDate = lastOverrideRate.AsOfDate,
                FromCurrency = lastOverrideRate.FromCurrency,
                ToCurrency = lastOverrideRate.ToCurrency,
            };

            //Act.
            var result = await FxRateRepository.CreateOverrideRateAsync(_userId, ROLE_ID, COMPANY_ID, fxRateToCreate);

            //Assert.
            result.Successful.Should().BeFalse();
            result.Errors.Count.Should().BeGreaterThan(0);
            result.Errors.SelectMany(s => s).Should()
                .BeEquivalentTo((EM.Entities.Repositories.FxRateRepository.OverrideRateExists));
        }

        [Fact]
        public async Task CreateOverrideRateAsync_Test()
        {
            //Arrange.
            var fxRateToCreate = new FxRateToCreate
            {
                AsOfDate = DateTime.Now,
                FromCurrency = "USD",
                ToCurrency = "INR",
                HighRate = 1.23M,
                SpecialRate = 0
            };

            //Act.
            var result = await FxRateRepository.CreateOverrideRateAsync(_userId, ROLE_ID, COMPANY_ID, fxRateToCreate);

            //Assert.
            result.Successful.Should().BeTrue();
            result.RecordsChanged.Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task UpdateOverrideRateAsync_Test()
        {
            //Arrange.
            var lastOverrideRate = await GetLastFxRateOverride();
            lastOverrideRate.HighRate += 1;

            //Act.
            var result = await FxRateRepository.UpdateOverrideRateAsync(_userId, ROLE_ID, COMPANY_ID, lastOverrideRate);

            //Assert.
            result.Successful.Should().BeTrue();
            result.RecordsChanged.Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task UpdateOverrideRateAsync_OverrideFlow_Test()
        {
            //Arrange.
            var ratesForOverride = new FxRateToUpdate
            {
                Id = -999,
                AsOfDate = DateTime.Now,
                FromCurrency = "USD",
                ToCurrency = "INR",
                HighRate = 1.23M
            };

            //Act.
            var result = await FxRateRepository.UpdateOverrideRateAsync(_userId, ROLE_ID, COMPANY_ID, ratesForOverride);

            //Assert.
            result.Successful.Should().BeTrue();
            result.RecordsChanged.Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task DeleteOverrideRatesAsync_Invalid_Test()
        {
            //Arrange.
            var idToDelete = new decimal[] { -999 };

            //Act.
            var result = await FxRateRepository.DeleteOverrideRatesAsync(COMPANY_ID, idToDelete);

            // Assert.
            result.Successful.Should().BeFalse();
            result.Errors.Count.Should().BeGreaterThan(0);
            result.Errors.SelectMany(s => s).Should()
                .BeEquivalentTo((EM.Entities.Repositories.FxRateRepository.OverrideRateNotFound));
        }

        [Fact]
        public async Task DeleteOverrideRatesAsync_Test()
        {
            //Arrange.
            var lastOverrideRate = await GetLastFxRateOverride();
            var idToDelete = new decimal[] { lastOverrideRate.Id };

            //Act.
            var result = await FxRateRepository.DeleteOverrideRatesAsync(COMPANY_ID, idToDelete);

            // Assert.
            result.Successful.Should().BeTrue();
        }

        #region Private Method

        private async Task<FxRateToUpdate> GetLastFxRateOverride()
        {
            var fxRateData = await Database.EMS_FXRATE_OVERRIDES
                .OrderByDescending(o => o.FXRATEOVERRIDEID)
                .Take(1)
                .Select(s => new FxRateToUpdate
                {
                    Id = s.FXRATEOVERRIDEID,
                    AsOfDate = s.ASOFDATE,
                    FromCurrency = s.CURRENCYCODE,
                    ToCurrency = s.TARGETCURRENCYCODE
                })
                .FirstOrDefaultAsync();

            return fxRateData;
        }

        #endregion

        #region Test Data

        static class GetEnvelopeDocumentLibraryList
        {
        }

        #endregion

    }
}
