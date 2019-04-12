using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.ImporterTemplates;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EM.Tests.UI.Model.Diablo.Settings.Utilities.ImporterTemplates.ImporterTemplatesPage;

namespace EM.Tests.UI.Settings.Utilities
{
    public class ImporterTemplates : BaseDiabloTest
    {
        [Test]
        public void FilterImporterTemplatesByAbstract_TC31108()
        {
            const string ytdTotalComp = "YTD Total Comp";
            const string awardOverrides = "Award Overrides";
            const string ytdTotalCompExpectedAbstract = "Used to load the year-to-date total compensation for one or more participants";
            const string awardOverridesExpectedAbstract = "Used to modify many provisions of option-based awards, such as the number of days to exercise once the participant has terminated, expiration date, and whether early exercise is allowed";

            ImporterTemplatesPage.Reload();

            ImporterTemplatesPage.Grid.FilterBy(Column.Abstract, "year");
            Assert.That(ImporterTemplatesPage.Grid.GetColumn(Column.Abstract), Has.All.Matches<string>(s => s.Contains("year")));
            var ytdTotalCompRow = ImporterTemplatesPage.Grid.GetData().AsEnumerable().Single(r => r.StringField(Column.TemplateName) == ytdTotalComp);
            var ytdTotalCompAbstract = ytdTotalCompRow.StringField(Column.Abstract);
            Assert.That(ytdTotalCompAbstract, Does.StartWith(ytdTotalCompExpectedAbstract));

            ImporterTemplatesPage.Grid.FilterBy(Column.Abstract, "option");
            Assert.That(ImporterTemplatesPage.Grid.GetColumn(Column.Abstract), Has.All.Matches<string>(s => s.Contains("option")));
            var awardOverridesRow = ImporterTemplatesPage.Grid.GetData().AsEnumerable().Single(r => r.StringField(Column.TemplateName) == awardOverrides);
            var awardOverridesAbstract = awardOverridesRow.StringField(Column.Abstract);
            Assert.That(awardOverridesAbstract, Does.StartWith(awardOverridesExpectedAbstract));
        }
    }
}
