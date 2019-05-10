using EM.Entities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Diagnostics;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Utilities
{
    public class LookupTablesAltCompany : BaseDiabloTest
    {
        public LookupTablesAltCompany()
            : base(LoginRole.StockOptionAdmin, true,
                  EnvironmentManager.Instance.Company2,
                  EnvironmentManager.Instance.Company2Id)
        { }

        [SetUp]
        [TearDown]
        public void DeleteAllCountries()
        {
            var stateCategoryDomain = ApiClient.GetLookupCategory((int)LookupCategory.State);
            var countryCategoryDomain = ApiClient.GetLookupCategory((int)LookupCategory.Country);
            var countriesNumberBeforeDeletion = countryCategoryDomain.LookupValues.Count;
            log.Debug($"There are {countriesNumberBeforeDeletion} countries before deletion");

            var stopwatch = Stopwatch.StartNew();
            var options = new ParallelOptions() { MaxDegreeOfParallelism = 12 };
            Parallel.ForEach(stateCategoryDomain.LookupValues, options, x =>
            {
                try
                {
                    ApiClient.DeleteLookup(x.Id);
                }
                catch (System.Net.Http.HttpRequestException e)
                {
                    log.Error($"Error deleting state lookup id:{x.Id} {x.Value}", e);
                }
            });
            Parallel.ForEach(countryCategoryDomain.LookupValues, options, x =>
            {
                try
                {
                    ApiClient.DeleteLookup(x.Id);
                }
                catch (System.Net.Http.HttpRequestException e)
                {
                    log.Error($"Error deleting country lookup id:{x.Id} {x.Value}", e);
                }
            });

            var countriesNumberAfterDeletion = ApiClient.GetLookupCategory((int)LookupCategory.Country).LookupValues.Count;
            log.Debug($"There are {countriesNumberAfterDeletion} countries, deleted {countriesNumberBeforeDeletion - countriesNumberAfterDeletion} countries in {stopwatch.Elapsed}");
        }

        [Test]
        [Priority(2)]
        public void LookupTablesCountryListAddAll_TC18010()
        {
            LookupTables.Load();
            LookupTables.SelectCategory(LookupCategories.Countries);
            Assert.That(LookupTables.Grid, Has.Count.LessThan(10));

            NewLookup.Load();
            NewLookup.SelectLookupCategory(LookupCategories.Countries);
            NewLookup.AddAllCountriesAndConfirm();

            LookupTables.Load();
            LookupTables.SelectCategory(LookupCategories.Countries);
            Assert.That(LookupTables.Grid, Has.Count.GreaterThan(10));
        }
    }
}
