using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.LookupTables;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using static EM.Tests.UI.Model.Diablo.Settings.Utilities.LookupTables.LookupTablesList;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Utilities
{
    [Priority(2)]
    public class LookUpTablesValues : BaseDiabloTest
    {
        private bool globalCleanup;
        private string testValue;
        private LookupCategories testCategory;
        private bool valueForFilter;

        [SetUp]
        public void SetUp()
        {
            globalCleanup = false;
            valueForFilter = true;
            testValue = "";

            DashboardPage.Load();
        }

        [TearDown]
        public void TearDown()
        {
            if (globalCleanup)
            {
                DashboardPage.Load();
                LookupTables.Load();
                LookupTables.SelectCategory(testCategory);
                if (valueForFilter)
                    LookupTables.FilterGrid(GridColumns.LookupValue, testValue);
                else
                    LookupTables.FilterGrid(GridColumns.LookupDescription, testValue);
                if (LookupTables.Grid.Count > 0)
                {
                    LookupTables.Grid.SelectAll();
                    LookupTablesActions.DeleteAndConfirm();
                }
            }
            Driver.Navigate().Refresh();
        }

        [Test]
        public void DistrictAddRemove_TC18016_TC18017()
        {
            globalCleanup = true;
            testCategory = LookupCategories.Districts;
            testValue = GetNextName();

            NewLookup.Load().SelectLookupCategory(LookupCategories.Districts);
            var districts = NewLookup.LookupDistricts;
            var district = districts.Skip(2).First();
            NewLookup.SelectLookupDistricts(district);
            NewLookup.EnterLookupValue(testValue);
            NewLookup.EnterLookupDescription(testValue);
            var list = LookupDetailsActions.SaveAndExit();
            list.SelectCategory(LookupCategories.Districts);
            list.Grid.FilterReset("LOOKUP VALUE", testValue);
            Assert.That(list.Grid.Count, Is.EqualTo(1));
        }

        [Test]
        public void ProvinceAddRemove_TC18034_TC18035()
        {
            var country = TestData.Country.Germany;
            var desc = "landlocked federal state";

            testValue = GetNextName();
            globalCleanup = true;
            testCategory = LookupCategories.States;

            NewLookup.Load().SelectLookupCategory(LookupCategories.States);
            NewLookup.SelectLookupstateCountries(country);
            NewLookup.EnterLookupValue(testValue);
            NewLookup.EnterLookupDescription(desc);
            var list = LookupDetailsActions.SaveAndExit();
            list.SelectCategory(LookupCategories.States);
            list.FilterGrid(GridColumns.LookupValue, testValue);
            list.FilterGrid(GridColumns.ParentLookupDescription, country);
            Assert.That(list.Grid.Count, Is.EqualTo(1));
        }

        [Test]
        public void StateAddRemove_TC18036_TC18037()
        {
            var value = TestData.StateCode.Wyoming;
            var description = TestData.State.Wyoming;
            var country = TestData.Country.UnitedStates;
            var countryCode = TestData.CountryCode.UnitedStates;

            try
            {
                LookupTables.Load();
                LookupTables.SelectCategory(LookupCategories.States);
                LookupTables.FilterGrid(GridColumns.LookupValue, value);
                if (LookupTables.Grid.Count > 0)
                {
                    LookupTables.Grid.SelectAll();
                    LookupTablesActions.DeleteAndConfirm();
                }
                Driver.Navigate().Refresh();
                LookupTables.Load().SelectCategory(LookupCategories.States);
                LookupTables.FilterGrid(GridColumns.LookupValue, value);
                Assert.That(LookupTables.Grid.Count, Is.Zero);
            }
            finally
            {
                DashboardPage.Load();
                NewLookup.Load();
                Driver.WaitForDiabloSpinner();
                NewLookup.SelectLookupCategory(LookupCategories.States);
                Driver.WaitForDiabloSpinner();
                NewLookup.SelectLookupstateCountries(country);
                Driver.WaitForDiabloSpinner();
                NewLookup.SelectLookupState(description);
                var list = LookupDetailsActions.SaveAndExit();
                list.SelectCategory(LookupCategories.States);
                list.FilterGrid(GridColumns.LookupValue, value);
                list.FilterGrid(GridColumns.ParentLookupValue, countryCode);
                Assert.That(list.Grid.Count, Is.EqualTo(1));
            }
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void StockExchangeAddRemove_TC18038_TC18039()
        {
            try
            {
                LookupTables.Load();
                LookupTables.SelectCategory(LookupCategories.StockExchanges);
                LookupTables.FilterGrid(GridColumns.LookupValue, "OMGA");
                LookupTables.Grid.SelectAll();
                LookupTablesActions.DeleteAndConfirm();

                LookupTables.Reload();
                LookupTables.SelectCategory(LookupCategories.StockExchanges);
                LookupTables.FilterGrid(GridColumns.LookupValue, "OMGA");
                Assert.That(LookupTables.Grid.Count, Is.Zero);
            }
            finally
            {
                NewLookup.Reload();
                NewLookup.SelectLookupCategory(LookupCategories.StockExchanges);
                NewLookup.SelectLookupStockExchanges("OMEGA ATS");
                var list = LookupDetailsActions.SaveAndExit();
                list.SelectCategory(LookupCategories.StockExchanges);
                list.FilterGrid(GridColumns.LookupValue, "OMGA");
                Assert.That(list.Grid.Count, Is.EqualTo(1));
            }
        }
    }
}
