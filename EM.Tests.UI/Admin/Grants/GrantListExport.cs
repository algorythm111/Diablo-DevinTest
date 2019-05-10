using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using EM.Tests.Core;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    [ExcludeBrowser(Browser.Firefox)]
    public class GrantListExport : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void ExportGrants_TC18935()
        {
            GrantsList.Load();
            GrantsList.Grid.DeselectAll();
            int rowCount = Math.Min(10, GrantsList.Grid.Count);
            for (int rowIndex = 0; rowIndex < rowCount; ++rowIndex)
            {
                GrantsList.Grid.SelectRow(rowIndex);
            }
            var gridData = GrantsList.Grid.GetData();
            var exportedData = GrantsListActions.ExportSelected();
            Assert.That(exportedData.Rows.Count, Is.EqualTo(rowCount));
            for (int rowIndex = 0; rowIndex < rowCount; ++rowIndex)
            {
                var gridRow = gridData.Rows[rowIndex];
                var exportedRow = exportedData.Rows[rowIndex];
                Assert.That(exportedRow[GrantsList.Column.ParticipantId], Is.EqualTo(gridRow[GrantsList.Column.ParticipantId]));
                Assert.That(exportedRow[GrantsList.Column.GrantNumber], Is.EqualTo(gridRow[GrantsList.Column.GrantNumber]));
                Assert.That(exportedRow[GrantsList.Column.GrantType], Is.EqualTo(gridRow[GrantsList.Column.GrantType]));
                Assert.That(decimal.Parse((string)exportedRow[GrantsList.Column.SharesGranted]), Is.EqualTo(decimal.Parse((string)gridRow[GrantsList.Column.SharesGranted])).Within(.001m));
                Assert.That(exportedRow[GrantsList.Column.Plan], Is.EqualTo(gridRow[GrantsList.Column.Plan]));
            }
        }

        [Test]
        [Priority(2)]
        public void ExportAllGrants_TC24319()
        {
            GrantsList.Load();
            GrantsList.Grid.SelectAll();
            var gridData = GrantsList.Grid.GetData();
            var exportedData = GrantsListActions.ExportSelected();
            int rowCount = gridData.Rows.Count;
            Assert.True(exportedData.Rows.Count >= rowCount);
            for (int rowIndex = 0; rowIndex < rowCount; ++rowIndex)
            {
                var gridRow = gridData.Rows[rowIndex];
                var exportedRow = exportedData.Rows[rowIndex];
                Assert.That(exportedRow[GrantsList.Column.ParticipantId], Is.EqualTo(gridRow[GrantsList.Column.ParticipantId]));
                Assert.That(exportedRow[GrantsList.Column.GrantNumber], Is.EqualTo(gridRow[GrantsList.Column.GrantNumber]));
                Assert.That(exportedRow[GrantsList.Column.GrantType], Is.EqualTo(gridRow[GrantsList.Column.GrantType]));
                Assert.That(decimal.Parse((string)exportedRow[GrantsList.Column.SharesGranted]), Is.EqualTo(decimal.Parse((string)gridRow[GrantsList.Column.SharesGranted])).Within(0.001));
                Assert.That(exportedRow[GrantsList.Column.Plan], Is.EqualTo(gridRow[GrantsList.Column.Plan]));
            }
        }

        [Test]
        [Priority(2)]
        public void GrantListPageExportDoesNotContainDuplicates_TC31852()
        {
            GrantsList.Load().Grid.SelectAll();
            var table = GrantsListActions.ExportSelected();
            Assert.That(table.Rows, Is.Not.Empty);
            Assert.True(table.Rows.IsDistinct(), "table.Rows.IsDistinct()");
        }

        [Test]
        public void GrantListPageExportDoesNotContainDuplicateGrantNumbers()
        {
            GrantsList.Load().Grid.SelectAll();
            var table = GrantsListActions.ExportSelected();

            var grantNumbers = table.AsEnumerable().Select(r => new Tuple<string, string>((string)r["GRANT TYPE"], (string)r["GRANT NUMBER"]));
            var distinctGrantNumbers = new HashSet<Tuple<string, string>>();
            var duplicateGrantNumbers = new HashSet<Tuple<string, string>>();
            foreach (var grantNumber in grantNumbers)
            {
                if (distinctGrantNumbers.Contains(grantNumber))
                    duplicateGrantNumbers.Add(grantNumber);
                else
                    distinctGrantNumbers.Add(grantNumber);
            }

            Assume.That(duplicateGrantNumbers, Is.Empty, "Bug 31135: Creating two grants simultaneously leads to equal grant numbers");
        }
    }
}
