using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    public class ReportsOnly : BaseDiabloTest
    {
        public ReportsOnly()
            : base(LoginRole.ReportsOnly, true) { }

        [Test]
        [Priority(2)]
        public void RoleReportsOnlyDashboard()
        {
            DashboardPage.Load();
            /*
            Assert.False(DashboardPage.AlertsWidgetDisplayed, "AlertsWidgetDisplayed");
            Assert.False(DashboardPage.AnnouncementsWidgetDisplayed, "AnnouncementsWidgetDisplayed");
            Assert.False(DashboardPage.NewsWidgetDisplayed, "NewsWidgetDisplayed");
            Assert.False(DashboardPage.ShareBalanceWidgetDisplayed, "ShareBalanceWidgetDisplayed");
            */
        }

        [Test]
        [Priority(2)]
        public void RoleReportsOnlyLoginAsUserWithReportsOnly_TC28150()
        {
            DashboardPage.Load();
            Assert.True(NavBar.DashboardDisplayed);
            Assert.False(NavBar.AdministrationDisplayed);
            Assert.True(NavBar.ReportsDisplayed);
            Assert.False(NavBar.SettingsDisplayed);
            Assert.True(NavBar.HelpMenuDisplayed);

            NavBar.ExpandReports();
            Assert.True(NavBar.RunReportsDisplayed);
            Assert.True(NavBar.BatchReportingDisplayed);

            NavBar.ExpandHelp();
            Assert.True(NavBar.HelpDisplayed);
            Assert.True(NavBar.SupportDisplayed);
        }

        [Test]
        [Priority(2)]
        public void RoleReportsOnlyBatchReportsTabs()
        {
            DashboardPage.Load();
            NavBar.BatchReporting();
            Assert.True(BatchReportsTabBar.BatchAdministrationDisplayed, "BatchAdministrationDisplayed"); // Bug 28524: Brad 11/30/17:  it is ok that Reports Only user sees both tabs.
            Assert.True(BatchReportsTabBar.BatchQueueDisplayed, "BatchQueueDisplayed");
        }

        [Test]
        [Priority(2)]
        public void RoleReportsOnlyBatchReportingDestinationFolder_TC16970()
        {
            var batchName = GetNextName();
            const string reportName = "User Login, Role and Access Summary";

            try
            {
                var details = NewBatchReport.Load().EnterBatchName(batchName);
                details.AppendJobInName.Select();
                details.PrefixClientCoIdInName.Select();
                details.IncludeFiscalPeriodInName.Select();
                details.IncludePlanFasParameterInReport.Select();
                details.IncludeDateInName.Select();
                details.FtpTheReports.Deselect();
                details.Save();

                Assert.That(details.AppendJobInName.Selected);
                Assert.That(details.PrefixClientCoIdInName.Selected);
                Assert.That(details.IncludeFiscalPeriodInName.Selected);

                Assume.That(details.IncludePlanFasParameterInReport.Selected,
                    "Bug 30707:UX - Batch Reporting INCLUDE PLAN FAS PARAMETER IN REPORT checkbox does not persist");

                Assert.That(details.IncludeDateInName.Selected);
                Assert.That(details.FtpTheReports.Selected, Is.False);

                details.Grid.FilterBy(BatchDetails.Column.ReportName, reportName);
                details.Grid.SelectWhere(reportName, BatchDetails.Column.ReportName);
                BatchDetailsActions.AddSelected();
                BatchList.Load().FilterByBatchName(batchName);
                Assert.That(BatchList.Grid.GetRow(0)["DESTINATION FOLDER"], Does.Not.Contain("undefined"));
            }
            finally
            {
                var batchReports = ApiClient.GetBatchReports().Where(x => x.BatchName == batchName);
                if (batchReports.Any())
                {
                    var batchReport = batchReports.Single();
                    ApiClient.DeleteBatchReport(batchReport.Id).CheckSuccess();
                }
            }
        }
    }
}
