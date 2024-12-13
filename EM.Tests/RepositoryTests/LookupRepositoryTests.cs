using System;
using System.Linq;
using System.Threading.Tasks;
using EM.BusinessLogic.Lookup;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class LookupRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppLookups()
        {
            var lookups = LookupRepository.GetEsppLookups(106371, 0);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppLookupCategoriesByLookupIdTest()
        {
            var lookupCategoryId = 29;
            var companyId = 106371;
            var category = LookupRepository.GetEsppLookupCategoriesByLookupId(lookupCategoryId, companyId);
            Assert.NotNull(category);
            Assert.True(category.LookupValues.Any());
            Assert.True(category.IsValues);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetLookupCategoriesByLookupIdTest()
        {
            var lookupCategoryId = 6;
            var companyId = 153774;
            var category = LookupRepository.GetLookupCategoriesByLookupId(lookupCategoryId, companyId);
            Assert.NotNull(category);
            Assert.True(category.LookupValues.Any());
            Assert.True(category.IsValues);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetLookupCategoryValueDomainByLookupValueIdTest()
        {
            var lookupValueId = 910725;
            var companyId = 153774;
            var value = LookupRepository.GetLookupCategoryValueDomainByLookupValueId(lookupValueId, companyId);
            Assert.NotNull(value);
            Assert.Equal("AA", value.Value);
            Assert.Equal("Armed Forces Americas", value.Description);
            Assert.Equal("States / Provinces", value.Category);
            Assert.Equal(1, value.Id);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetLookupOptionsTest()
        {
            var companyId = 153774;
            var userid = 4740843;
            var roleid = 22;
            var options = LookupRepository.GetLookupOptions(companyId, userid, roleid);
            Assert.NotNull(options);
            Assert.NotNull(options.Categories);
            Assert.True(options.Categories.Any());
            Assert.NotNull(options.Countries);
            Assert.True(options.Countries.Any());
            Assert.NotNull(options.CountryCurrenyCountries);
            Assert.True(options.CountryCurrenyCountries.Any());
            Assert.NotNull(options.LookupState);
            Assert.NotNull(options.DistrictStateCountries);
            Assert.True(options.DistrictStateCountries.Any());
            Assert.NotNull(options.StockExchanges);
            Assert.True(options.StockExchanges.Any());
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task SaveLookupNewLookupAndDeleteTest()
        {
            var lookupValue = new LookupCategoryValueDomain
            {
                Id = 4,
                LookupValueId = null,
                Value = "TestLookValue",
                Description = "TestLookValueDescription"
            };

            var compnayId = 153774;
            var userId = 3598903;
            var roleId = 22; //SOA

            lookupValue.Save(LookupRepository, LookupValidationRepository, compnayId, userId, roleId);

            var entity =
                Database.BS__LOOKUP_VALUES.FirstOrDefault(
                    a =>
                        a.VALUE == "TestLookValue" && a.LOOKUPCATEGORYID == 4 && a.COMPANYID == compnayId &&
                        a.LASTMODUSERID == userId);

            Assert.NotNull(entity);
            Assert.Equal("TestLookValue", entity.VALUE);
            Assert.Equal("TestLookValueDescription", entity.DESCRIPTION);

            await LookupRepository.DeleteLookups(compnayId, 4, new[] { (int)entity.LOOKUPID });

            entity =
                Database.BS__LOOKUP_VALUES.FirstOrDefault(
                    a =>
                        a.VALUE == "TestLookValue" && a.LOOKUPCATEGORYID == 4 && a.COMPANYID == compnayId &&
                        a.LASTMODUSERID == userId);

            Assert.Null(entity);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task SaveLookupNewDuplicateLookupAndDeleteTest()
        {
            var lookupValue = new LookupCategoryValueDomain
            {
                Id = 4,
                LookupValueId = null,
                Value = "TestLookValue",
                Description = "TestLookValueDescription"
            };

            var compnayId = 153774;
            var userId = 3598903;
            var roleId = 22; //SOA

            var result = lookupValue.Save(LookupRepository, LookupValidationRepository, compnayId, userId, roleId);
            Assert.True(result.Successful);
            var entity =
                Database.BS__LOOKUP_VALUES.FirstOrDefault(
                    a =>
                        a.VALUE == "TestLookValue" && a.LOOKUPCATEGORYID == 4 && a.COMPANYID == compnayId &&
                        a.LASTMODUSERID == userId);

            Assert.NotNull(entity);
            Assert.Equal("TestLookValue", entity.VALUE);
            Assert.Equal("TestLookValueDescription", entity.DESCRIPTION);

            result = lookupValue.Save(LookupRepository, LookupValidationRepository, compnayId, userId, roleId);
            Assert.True(!result.Successful);



            await LookupRepository.DeleteLookups(compnayId, 4, new[] { (int)entity.LOOKUPID });

            entity =
                Database.BS__LOOKUP_VALUES.FirstOrDefault(
                    a =>
                        a.VALUE == "TestLookValue" && a.LOOKUPCATEGORYID == 4 && a.COMPANYID == compnayId &&
                        a.LASTMODUSERID == userId);

            Assert.Null(entity);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task SaveLookupUpdateExistingAndDeleteTest()
        {
            var lookupValue = new LookupCategoryValueDomain
            {
                Id = 4,
                LookupValueId = null,
                Value = "TestLookValue",
                Description = "TestLookValueDescription"
            };

            var compnayId = 153774;
            var userId = 3598903;
            var roleId = 22; //SOA

            var result = lookupValue.Save(LookupRepository, LookupValidationRepository, compnayId, userId, roleId);
            Assert.True(result.Successful);
            var entity =
                Database.BS__LOOKUP_VALUES.FirstOrDefault(
                    a =>
                        a.VALUE == lookupValue.Value && a.LOOKUPCATEGORYID == lookupValue.Id && a.COMPANYID == compnayId &&
                        a.LASTMODUSERID == userId);

            Assert.NotNull(entity);
            Assert.Equal("TestLookValue", entity.VALUE);
            Assert.Equal("TestLookValueDescription", entity.DESCRIPTION);

            lookupValue.Value = "TestLookValueUpdate";
            lookupValue.Description = "TestLookValueDescriptionUpdated";
            lookupValue.LookupValueId = (int)entity.LOOKUPID;

            result = lookupValue.Save(LookupRepository, LookupValidationRepository, compnayId, userId, roleId);
            Assert.True(result.Successful);
            entity =
                Database.BS__LOOKUP_VALUES.FirstOrDefault(
                    a =>
                        a.VALUE == lookupValue.Value && a.LOOKUPCATEGORYID == lookupValue.Id && a.COMPANYID == compnayId &&
                        a.LASTMODUSERID == userId);

            Assert.NotNull(entity);
            Assert.Equal("TestLookValueUpdate", entity.VALUE);
            Assert.Equal("TestLookValueDescriptionUpdated", entity.DESCRIPTION);
            Assert.Equal(lookupValue.LookupValueId, (int)entity.LOOKUPID);

            await LookupRepository.DeleteLookups(compnayId, 4, new[] { (int)entity.LOOKUPID });

            entity =
                Database.BS__LOOKUP_VALUES.FirstOrDefault(
                    a =>
                        a.VALUE == "TestLookValueUpdate" && a.LOOKUPCATEGORYID == 4 && a.COMPANYID == compnayId &&
                        a.LASTMODUSERID == userId);

            Assert.Null(entity);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetExchangeRatesTest()
        {
            var compnayId = 153535;
            var data = LookupRepository.GetExchangeRates(compnayId);
            Assert.NotNull(data);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetExchangeRateDetailsTest()
        {
            var compnayId = 153535;
            var date = new DateTime(2016, 10, 24);
            var data = LookupRepository.GetExchangeRateDetails(date, compnayId);
            Assert.NotNull(data);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetExchangeRateOptionsTest()
        {
            var compnayId = 153535;
            var options = LookupRepository.GetExhcangeRateOptions(compnayId);
            Assert.NotNull(options);
            Assert.NotNull(options.CountryCurrencies);
            Assert.True(options.CountryCurrencies.Any());
        }
    }
}