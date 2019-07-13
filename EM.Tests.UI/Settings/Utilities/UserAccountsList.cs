using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.UserAccounts;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.IO;

namespace EM.Tests.UI.Settings
{
    /// <summary>
    /// Settings > Utilities > User Accounts
    /// </summary>
    public class UserAccountsListN : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void UserAccountsExportCsv_TC18100_TC22234()
        {
            UserAccountsList.Load().Grid.SelectAll();
            var file = UserAccountsListActions.ExportSelected();
            Assert.That(Path.GetFileName(file), Is.EqualTo("download.csv"));

            var csv = DiabloHelper.CsvToDataTable(file);
            Assert.That(csv.Rows, Is.Not.Empty);
            Assert.That(csv.Columns.Count, Is.EqualTo(11));
        }
    }
}
