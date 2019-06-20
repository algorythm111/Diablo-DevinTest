using EM.Tests.UI.Model.Diablo.Administration.Participants.NewParticipant;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Settings.Utilities.LookupTables.LookupTablesList;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Utilities
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class LookupTablesTests : BaseDiabloTest
    {
        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(2)]
        public void LookupTablesAddGrantPackageCode_TC16195()
        {
            var value = GetNextName();
            var description = GetNextName();
            var category = LookupCategories.GrantPackageCode;

            var page = LookupTables.Load();
            var newLookup = LookupTablesActions.NewLookup();
            newLookup.SelectLookupCategory(category);
            newLookup.EnterLookupValue(value);
            newLookup.EnterLookupDescription(description);
            LookupDetailsActions.SaveAndExit();

            TestTemporaryEntities.QueueDisposal(c => c.DeleteLookup((int)category, value, description));

            page.SelectCategory(category);
            page.FilterGrid(GridColumns.LookupValue, value);
            Assert.That(page.Grid.Count, Is.EqualTo(1));

            var list = NewGrantParticipant.Load();
            list.SelectEmployee();
            var details = list.Next();
            details.SelectNqsoGrantType();
            Assert.That(details.GrantPackageCodes, Does.Contain(value));

            var ogc = OnlineGrantCommunications.Load();
            Assert.That(ogc.GrantPackageCodes, Does.Contain(value));
        }

        [Test]
        [Priority(1)]
        public void DocumentLibraryNewDocumentShowsGrantPackageCode_TC28359()
        {
            var value = GetNextName();
            var description = GetNextName();
            var category = LookupCategories.GrantPackageCode;

            NewLookup.Reload();
            NewLookup.Save(category, value, description);

            TestTemporaryEntities.QueueDisposal(c => c.DeleteLookup((int)category, value, description));

            NewDocument.Reload();
            Assert.That(NewDocument.GrantPackageCodeLinkedOptions, Does.Contain(value));
        }

        [Priority(2)]
        [TestCase(18007, LookupCategories.AwardLabels)]
        [TestCase(18012, LookupCategories.Branches)]
        [TestCase(18014, LookupCategories.Departments, Category = TestCategory.Bvt)]
        [TestCase(18018, LookupCategories.ExercisePackageCode)]
        [TestCase(18020, LookupCategories.ExperienceGroups)]
        [TestCase(18022, LookupCategories.GrantPackageCode)]
        [TestCase(18024, LookupCategories.JobTitles)]
        [TestCase(18026, LookupCategories.ReportAudiences)]
        [TestCase(18028, LookupCategories.Sections)]
        [TestCase(18030, LookupCategories.SecurityHolderCategories)]
        [TestCase(18032, LookupCategories.SubsidiaryCode)]
        public void LookupTablesAddValue(int TC, LookupCategories category)
        {
            var value = GetNextName();
            var description = GetNextName();

            NewLookup.Reload();
            NewLookup.SelectLookupCategory(category);
            NewLookup.EnterLookupValue(value);
            NewLookup.EnterLookupDescription(description);
            var list = LookupDetailsActions.SaveAndExit();
            TestTemporaryEntities.QueueDisposal(c => c.DeleteLookup((int)category, value, description));
            list.SelectCategory(category);
            list.FilterGrid(GridColumns.LookupValue, value);
            Assert.That(list.Grid.Count, Is.EqualTo(1));
        }

        [Priority(2)]
        [TestCase(18008, LookupCategories.AwardLabels)]
        [TestCase(18013, LookupCategories.Branches)]
        [TestCase(18015, LookupCategories.Departments)]
        [TestCase(18019, LookupCategories.ExercisePackageCode)]
        [TestCase(18021, LookupCategories.ExperienceGroups)]
        [TestCase(18023, LookupCategories.GrantPackageCode)]
        [TestCase(18025, LookupCategories.JobTitles)]
        [TestCase(18027, LookupCategories.ReportAudiences)]
        [TestCase(18029, LookupCategories.Sections)]
        [TestCase(18031, LookupCategories.SecurityHolderCategories)]
        [TestCase(18033, LookupCategories.SubsidiaryCode)]
        public void LookupTablesRemoveValue(int TC, LookupCategories category)
        {
            var value = GetNextName();
            var description = GetNextName();

            var lookup = LookupFactory.CreateLookup(category, value, description);
            ApiClient.SaveLookup(lookup).CheckSuccess();

            LookupTables.Reload();
            LookupTables.SelectCategory(category);

            var filter = new Dictionary<string, string[]>()
            {
                {GridColumns.LookupValue.GetDescription(), new [] { value } },
                {GridColumns.LookupDescription.GetDescription(), new [] { description } },
            };

            LookupTables.Grid.FilterReset(filter);
            Assert.That(LookupTables.Grid, Has.Count.EqualTo(1));
            LookupTables.Grid.SelectAll();
            LookupTablesActions.DeleteAndConfirm();

            var lookupValues = ApiClient.GetLookupCategory((int)category).LookupValues;
            Assert.That(lookupValues.Where(x => x.Value == value && x.Description == description), Is.Empty);
        }

        [Test]
        [Priority(2)]
        public void LookupTablesAddCountry_TC18009()
        {
            var category = LookupCategories.Countries;
            var options = ApiClient.GetLookupOptions();
            var country = options.Countries.First();
            var value = country.Key.ToUpper();
            var description = country.Value;

            NewLookup.Reload().SelectLookupCategory(category);
            NewLookup.SelectCountry(description);
            var list = LookupDetailsActions.SaveAndExit();

            TestTemporaryEntities.QueueDisposal(c => c.DeleteLookup((int)category, value, description));

            list.SelectCategory(LookupCategories.Countries);
            list.FilterGrid(GridColumns.LookupDescription, description);
            Assert.That(list.Grid.Count, Is.EqualTo(1));
        }

        [Test]
        [Priority(2)]
        public void LookupTablesAddCurrency_TC18011()
        {
            var category = LookupCategories.Countries;
            var options = ApiClient.GetLookupOptions();
            var country = options.Countries.First();
            var value = country.Key.ToUpper();
            var description = country.Value;

            var symbol = "A";
            var abbr = "AAA";
            var name = "AAAAAA";
            var desc = $"{symbol}|{abbr}|{name}";

            NewLookup.Reload().SelectLookupCategory(category);
            NewLookup.SelectCountry(description);
            var list = LookupDetailsActions.SaveAndExit();

            TestTemporaryEntities.QueueDisposal(c => c.DeleteLookup((int)category, value, description));

            list.SelectCategory(LookupCategories.CountryCurrency);
            list.FilterGrid(GridColumns.LookupValue, value);

            var lookupDetails = list.OpenFirst();
            lookupDetails.EnterCurrencySymbol(symbol);
            lookupDetails.EnterCurrencyAbbreviation(abbr);
            lookupDetails.EnterCurrencyName(name);
            list = LookupDetailsActions.SaveAndExit();
            list.SelectCategory(LookupCategories.CountryCurrency);
            list.FilterGrid(GridColumns.LookupDescription, desc);
            Assert.That(list.Grid.Count, Is.EqualTo(1));
        }

        [Test]
        [Priority(2)]
        public void LookupTablesCurrencyListMatchesCountryList_TC18011()
        {
            LookupTables.Reload();
            LookupTables.SelectCategory(LookupCategories.Countries);
            var countries = LookupTables.Grid.GetColumn(GridColumns.LookupValue.GetDescription());

            LookupTables.Load();
            LookupTables.SelectCategory(LookupCategories.CountryCurrency);
            var countryCurrencies = LookupTables.Grid.GetColumn(GridColumns.LookupValue.GetDescription());

            Assert.That(countryCurrencies, Is.EquivalentTo(countries));
        }

        [Test]
        [Priority(2)]
        public void LookupTablesAddDepartmentCheckParticipantDetails_TC19634()
        {
            var category = LookupCategories.Departments;
            var value = GetNextName();
            var description = GetNextName();

            var page = NewParticipantEmployment.Load();
            Assert.That(page.Departments, Does.Not.Contain(value));
            NewLookup.Load().Save(category, value, description);

            TestTemporaryEntities.QueueDisposal(c => c.DeleteLookup((int)category, value, description));

            page = NewParticipantEmployment.Load();
            Assert.That(page.Departments, Does.Contain(value));
        }

        [Test]
        [Priority(2)]
        public void StateLookupShouldRequireDescription_TC42788()
        {
            var category = LookupCategories.States;
            var value = GetNextName();
            var description = GetNextName();

            NewLookup.Load();
            NewLookup.SelectLookupCategory(category);
            NewLookup.SelectLookupstateCountries(TestData.Country.Germany);
            NewLookup.EnterLookupValue(value);
            var alert = NewLookup.Actions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("There are a missing fields or fields that should be entered in a correct format before saving."));

            NewLookup.EnterLookupDescription(description);
            NewLookup.Actions.SaveAndExit();

            TestTemporaryEntities.QueueDisposal(c => c.DeleteLookup((int)category, value, description));
        }
    }
}
