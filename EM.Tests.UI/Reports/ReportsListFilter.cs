using EM.BusinessLogic.Reports;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Reports
{
    public class ReportsListFilter : BaseDiabloTest
    {
        [Priority(2)]
        [TestCase(16966, ReportsList.Column.Category, "Accounting")]
        [TestCase(16967, ReportsList.Column.Category, "Activity")]
        [TestCase(16968, ReportsList.Column.Category, "Financial")]
        [TestCase(16969, ReportsList.Column.Category, "Legal")]
        [TestCase(18268, ReportsList.Column.Favorite, "Yes")]
        public void ReportsListFilterByColumnThenRunWebReport(int TC, ReportsList.Column column, string value)
        {
            var reportsList = ReportsList.Load();
            reportsList.Grid.FilterReset(column.GetDescription(), value);
            var reportLaunchPage = reportsList.OpenFirst();
            var reportCode = reportLaunchPage.ReportCode;
            var launcher = reportLaunchPage.Actions.RunStandard();
            Assert.That(launcher.ReportCode, Is.EqualTo(reportCode));
        }

        [Priority(2)]
        [TestCase(18185, "Activity", "Option")]
        [TestCase(24287, "Accounting", "Accounting Entries - RS")]
        public void ReportsListFilterByCategoryAndSubcategory_TC18185(int TC, string category, string subcategory)
        {
            ReportsList.Load();
            ReportsList.Grid.FilterReset(ReportsList.Column.Category.GetDescription(), category);
            Assert.That(ReportsList.Grid.GetColumn(ReportsList.Column.Category.GetDescription()), Is.All.EqualTo(category));

            ReportsList.Grid.FilterBy(ReportsList.Column.Subcategory.GetDescription(), subcategory);
            Assert.That(ReportsList.Grid.GetColumn(ReportsList.Column.Category.GetDescription()), Is.All.EqualTo(category));
            Assert.That(ReportsList.Grid.GetColumn(ReportsList.Column.Subcategory.GetDescription()), Is.All.EqualTo(subcategory));
        }

        [Priority(2)]
        [TestCase(18263, "FAVORITE", "No")]
        [TestCase(18263, "FAVORITE", "Yes")]
        [TestCase(18264, "FREQUENCY", null)]
        [TestCase(18265, "AUDIENCE", null)]
        public void ReportsListFilterTest(int TC, string column, string option)
        {
            var reportsEnum = ReportsEnum.AccountingEntriesLiabbyAwardType;
            string reportCode = reportsEnum.Code();

            var categorizationOptions = ApiClient.GetCategorizationOptions();
            var reportOptions = new ReportOptions();
            reportOptions.Audiences.Add(categorizationOptions.Audiences.First());
            reportOptions.Frequencies.Add(categorizationOptions.Frequencies.First());
            TestTemporaryEntities.UpdateCategorizationOptions(reportCode, reportOptions, new ReportOptions());

            var report = ApiClient.GetReport(reportCode);
            report.IsFavorite = true;
            ApiClient.UpdateFavoriteReport(report);

            ReportsList.Reload();
            var optionValue = option ?? ReportsList.Grid.GetFilter(column).Options.First();
            ReportsList.Grid.FilterReset(column, optionValue);
            Assert.That(ReportsList.Grid.GetColumn(column), Is.All.EqualTo(optionValue));
        }

        [Test]
        [Priority(2)]
        public void SelectingCategoryEliminatesSubcategories_TC23715()
        {
            var grid = ReportsList.Load().Grid;
            grid.FilterReset();
            var subcategories = grid.GetFilter(ReportsList.Column.Subcategory).Options;
            Assert.That(subcategories, Does.Contain("Option"));
            Assert.That(subcategories, Does.Contain("Tax Reporting"));
            Assert.That(subcategories, Does.Contain("Assignments"));
            Assert.That(subcategories, Does.Contain("Reconciliation"));

            grid.FilterBy(ReportsList.Column.Category.GetDescription(), "Accounting");
            subcategories = grid.GetFilter(ReportsList.Column.Subcategory).Options;
            Assert.That(subcategories, Does.Not.Contain("Option"));
            Assert.That(subcategories, Does.Not.Contain("Tax Reporting"));
            Assert.That(subcategories, Does.Not.Contain("Assignments"));
            Assert.That(subcategories, Does.Not.Contain("Reconciliation"));
        }

        [TestCase(25352, ReportsEnum.ParticipantHoldingsAll)]
        [TestCase(25352, ReportsEnum.APICFAS12Pool)]
        public void ReportListFilterByName(int TC, ReportsEnum reportsEnum)
        {
            var titleColumn = ReportsList.Column.ReportTitle.GetDescription();
            var reportName = reportsEnum.Name();

            ReportsList.Load();
            ReportsList.Grid.FilterReset(titleColumn, reportName);

            Assert.That(ReportsList.Grid.GetColumn(titleColumn), Is.All.Contain(reportName));
        }
    }
}
