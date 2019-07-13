using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System.Linq;

namespace EM.Tests.UI.Reports
{
    public class ReportsListFiter : BaseDiabloTest
    {
        [Priority(2)]
        [TestCase(18263, "FAVORITE", "No")]
        [TestCase(18263, "FAVORITE", "Yes")]
        [TestCase(18264, "FREQUENCY", null)]
        [TestCase(18265, "AUDIENCE", null)]
        public void ReportsListFilterTest(int TC, string column, string option)
        {
            var grid = ReportsList.Load().Grid;
            var optionValue = option ?? grid.GetFilter(column).Options.First();
            grid.FilterBy(column, new[] { optionValue }, true);
            Assert.That(grid.GetColumn(column), Is.All.EqualTo(optionValue));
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
    }
}
