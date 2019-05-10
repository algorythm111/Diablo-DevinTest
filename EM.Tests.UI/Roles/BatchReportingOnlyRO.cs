using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    public class BatchReportingOnlyRO : BaseDiabloTest
    {
        public BatchReportingOnlyRO()
            : base(LoginRole.BatchReportingOnly, false)
        {
        }

        [Test]
        [Priority(1)]
        public void RoleBatchReportingOnlyReadOnlyDashboardAndNavigationBar_TC28746()
        {
            DashboardPage.Load();
            Assert.False(DashboardPage.AlertsWidgetDisplayed);
            Assert.False(DashboardPage.AnnouncementsWidgetDisplayed);
            Assert.False(DashboardPage.NewsWidgetDisplayed);
            Assert.False(DashboardPage.ShareBalanceWidgetDisplayed);

            Assert.True(NavBar.DashboardDisplayed);
            Assert.False(NavBar.AdministrationDisplayed);
            Assert.True(NavBar.ReportsDisplayed);
            Assert.False(NavBar.SettingsDisplayed);
            Assert.True(NavBar.HelpMenuDisplayed);

            NavBar.ExpandReports();
            Assert.False(NavBar.RunReportsDisplayed);
            Assert.True(NavBar.BatchReportingDisplayed);

            NavBar.ExpandHelp();
            Assert.True(NavBar.HelpDisplayed);
            Assert.True(NavBar.SupportDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleBatchReportingOnlyReadOnlyBatchAdministrationHasNoWriteActions_TC28746()
        {
            DashboardPage.Load();
            NavBar.BatchReporting();
            Assert.True(BatchReportsTabBar.BatchAdministrationDisplayed, "BatchAdministrationDisplayed");
            Assert.True(BatchReportsTabBar.BatchQueueDisplayed, "BatchQueueDisplayed");

            BatchListActions.Load();
            Assert.True(BatchListActions.ScheduleBatchDisplayed, "ScheduleBatchDisplayed");
            Assert.True(BatchListActions.SubmitBatchDisplayed, "SubmitBatchDisplayed");
            Assert.True(BatchListActions.ExportSelectedDisplayed, "ExportSelectedDisplayed");

            Assume.That(BatchListActions.NewBatchReportDisplayed, Is.False, "Bug 32343:UX - Read Only roles have write access on Batch Reporting");
            Assume.That(BatchListActions.CopyBatchIntoNewDisplayed, Is.False, "Bug 32343:UX - Read Only roles have write access on Batch Reporting");
            Assume.That(BatchListActions.DeleteSelectedDisplayed, Is.False, "Bug 32343:UX - Read Only roles have write access on Batch Reporting");
        }

        [Test]
        [Priority(1)]
        public void RoleBatchReportingOnlyReadOnlyOpenBatchQueuePage_TC28746()
        {
            Assume.That(BatchQueue.Load, Throws.Nothing,
                "Bug 34188:UX - Batch Queue page not opening for Batch Reporting role");
        }
    }
}
