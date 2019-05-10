using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.ImporterTemplates;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.IO;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppImporterTemplates : BaseDiabloTest
    {
        public EsppImporterTemplates()
            : base(LoginRole.ESPPPlanAdmin, true)
        {
        }

        [Test]
        [Priority(2)]
        public void EsppImporterTemplatesType_TC34054()
        {
            ImporterTemplatesPage.Load();
            var column = ImporterTemplatesPage.Grid.GetColumn(ImporterTemplatesPage.Column.TemplateType);
            Assert.That(column.Distinct(), Is.SubsetOf(new[] { "Participant", "ESPP" }));
        }

        [Priority(2)]
        [TestCase(ImporterTemplatesPage.Column.TemplateType)]
        [TestCase(ImporterTemplatesPage.Column.TemplateName)]
        [TestCase(ImporterTemplatesPage.Column.FileName)]
        [TestCase(ImporterTemplatesPage.Column.Abstract)]
        public void EsppImporterTemplatesFilter_TC34760(string columnName)
        {
            ImporterTemplatesPage.Load();
            var row = ImporterTemplatesPage.Grid.GetRow(0);
            var value = row[columnName];
            ImporterTemplatesPage.Grid.FilterReset(columnName, value);
            Assert.That(ImporterTemplatesPage.Grid.GetColumn(columnName), Is.All.StartsWith(value));
        }

        [Priority(2)]
        [TestCase(ImporterTemplatesPage.Column.TemplateType)]
        [TestCase(ImporterTemplatesPage.Column.TemplateName)]
        [TestCase(ImporterTemplatesPage.Column.FileName)]
        [TestCase(ImporterTemplatesPage.Column.Abstract)]
        public void EsppImporterTemplatesSort_TC34760(string columnName)
        {
            ImporterTemplatesPage.Load();
            ImporterTemplatesPage.Grid.FilterReset();
            ImporterTemplatesPage.Grid.SortBy(columnName, UiGrid.SortMode.Ascending);
            var ascendingColumn = ImporterTemplatesPage.Grid.GetColumn(columnName);
            Assert.That(ascendingColumn, Is.Ordered.Ascending);

            ImporterTemplatesPage.Grid.SortBy(columnName, UiGrid.SortMode.Descending);
            var descendingColumn = ImporterTemplatesPage.Grid.GetColumn(columnName);
            Assert.That(descendingColumn, Is.Ordered.Descending);
        }

        [Priority(2)]
        [ExcludeBrowser(Browser.Firefox)]
        [Test]
        public void EsppImporterTemplatesDownload_TC34760()
        {
            ImporterTemplatesPage.Load();
            ImporterTemplatesPage.Grid.FilterReset();
            var expectedFileName = ImporterTemplatesPage.Grid.GetRow(0)[ImporterTemplatesPage.Column.FileName];
            var actualFileName = ImporterTemplatesPage.Download(0);
            Assert.That(Path.GetFileNameWithoutExtension(actualFileName), Is.EqualTo(Path.GetFileNameWithoutExtension(expectedFileName)));
            Assert.That(new FileInfo(actualFileName).Length, Is.GreaterThan(0));
        }
    }
}
