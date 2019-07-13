using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using static EM.Tests.UI.Model.Diablo.Settings.Utilities.LookupTables.LookupTablesList;

namespace EM.Tests.UI.Settings.Utilities
{
    public class GrantPackageCode : BaseDiabloTest
    {
        string value;
        string desc;

        [SetUp]
        public void SetUp()
        {
            value = StaticRandom.GetString();
            desc = StaticRandom.GetString();
        }

        [TearDown]
        /// <summary>
        /// Delete lookup created in test
        /// </summary>
        public void TearDown()
        {
            LookupTables.Load().SelectCategory(LookupCategories.GrantPackageCode);
            LookupTables.FilterGrid(GridColumns.LookupValue, value);
            LookupTables.Grid.SelectAll();
            LookupTablesActions.DeleteAndConfirm();
        }

        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(2)]
        public void AddGrantPackageCode_TC16195()
        {
            var page = LookupTables.Load();
            var newLookup = LookupTablesActions.NewLookup();
            newLookup.SelectLookupCategory(LookupCategories.GrantPackageCode);
            newLookup.EnterLookupValue(value);
            newLookup.EnterLookupDescription(desc);
            LookupDetailsActions.SaveAndExit();
            page.SelectCategory(LookupCategories.GrantPackageCode);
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
        //Bug 25372: UX - IS3732 Document Library Not Showing Linkage Info (critical)
        [Priority(1)]
        public void DocumentLibraryNotShowingLinkageInfo_TC28359()
        {
            NewLookup.Load().Save(LookupCategories.GrantPackageCode, value, desc);
            var codes = NewDocument.Load().GrantPackageCodeLinkedOptions;
            Assert.That(codes, Does.Contain(value));
        }
    }
}
