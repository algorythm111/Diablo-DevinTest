using EM.Tests.Core;
using EM.Tests.Core.Db;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Reports
{
    // Bug 30866:UX - Interactive report not loading on QAWEBMAN and QAINTMAN
    [Category(TestCategory.NonTda)]
    [BrowserMode(Browser.Chrome, BrowserMode.Gui)]
    [ExcludeBrowser(Browser.Firefox)]
    public class RunInteractiveReport : BaseDiabloTest
    {
        [Priority(2)]
        [TestCase(28871, ReportsEnum.RestrictedStockExpenseAccrualbyAwardType)]
        public void ReportRunUserDefined(int TC, ReportsEnum reportsEnum)
        {
            string reportTitle = GetNextName();

            // Create user defined report
            var loader = ReportsManager.RunInteractive(reportsEnum);
            var reportCode = loader.ReportCode;
            var reportSubcategory = loader.ReportSubcategory;
            loader.EnterReportTitle(reportTitle);
            loader.Menu().EnableInteractivity();
            loader.SaveAsNew();
            loader.Dispose();

            // Delete created user defined report
            TestTemporaryEntities.QueueDisposal(() => Db.DeleteCustomInteractiveReport(reportCode));

            ReportsManager.Load(reportCode);
            var userDefinedReport = ReportLaunchActions.RunInteractive();
            Assert.Multiple(() =>
            {
                Assert.That(userDefinedReport.ReportTitle, Is.EqualTo(reportTitle));
                Assert.That(userDefinedReport.Category, Is.EqualTo("USER DEFINED"));
                Assert.That(userDefinedReport.ReportSubcategory, Is.EqualTo(reportSubcategory));
                Assert.That(userDefinedReport.SaveDisplayed);
                Assert.That(userDefinedReport.SaveAsNewDisplayed);
            });
        }

        [Priority(1)]
        [Category(TestCategory.Bvt)]
        [TestCase(25352, ReportsEnum.APICFAS12Pool)]
        [TestCase(0, ReportsEnum.ParticipantHoldingsAll)] // http://wiki.easiadmin.local/display/EL/Post-Release+Validation+of+Interactive+Reporting
        public void ReportRunInteractive(int TC, ReportsEnum report)
        {
            string title = "a" + GetNextName();

            var loader = ReportsManager.RunInteractive(report);
            loader.Menu().EnableInteractivity();
            loader.AddColumn(0, title, "Advanced...", "[AWARDTYPE]");
            loader.DeleteColumn(title);
            loader.Dispose();
        }


        [Test]
        [Priority(1)]
        public void ReportRunInteractiveFilterBoxVisibility_TC30851()
        {
            var report = ReportsEnum.OptionGrantsFairValuebyAwardType;

            var loader = ReportsManager.RunInteractive(report);
            loader.Menu().EnableInteractivity();
            for (int i = 0; i < loader.Headers.Count; i++)
            {
                var contextMenu = loader.OpenColumnContextMenu(i);
                if (contextMenu.FilterDisplayed)
                {
                    var modal = contextMenu.FilterFilter();
                    Assert.Multiple(() =>
                    {
                        Assert.That(modal.FilterByVisible);
                        Assert.That(modal.ConditionVisible);
                        Assert.That(modal.ValueVisible);
                        Assert.That(modal.SelectValuesVisible);
                        Assert.That(modal.RecalculateTotalsVisible);
                        Assert.That(modal.AdvancedFilterVisible);
                        Assert.That(modal.ClearFilterVisible);
                        Assert.That(modal.OkVisible);
                        Assert.That(modal.HeaderVisible);
                        Assert.That(modal.XVisible);
                    });
                    modal.X();
                }
            }
        }
    }
}
