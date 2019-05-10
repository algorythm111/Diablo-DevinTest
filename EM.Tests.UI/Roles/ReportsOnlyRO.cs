using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    public class ReportsOnlyRO : BaseDiabloTest
    {
        public ReportsOnlyRO()
            : base(LoginRole.ReportsOnly, false) { }

        [Test]
        [Priority(1)]
        public void RoleReportsOnlyReadOnlyDashboard_TC28745()
        {
            DashboardPage.Load();
            /*
            Assert.False(DashboardPage.AlertsWidgetDisplayed);
            Assert.False(DashboardPage.AnnouncementsWidgetDisplayed);
            Assert.False(DashboardPage.NewsWidgetDisplayed);
            Assert.False(DashboardPage.ShareBalanceWidgetDisplayed);
            */
        }

        [Test]
        [Priority(1)]
        public void RoleReportsOnlyReadOnlyNavigationBar_TC28745()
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
        [Priority(1)]
        // Bug 28788: UX - The Unexpected error occurs when opening Batch Reports page for user with Read Only permission -- fixed
        public void RoleReportsOnlyReadOnlyBatchReportsTabs()
        {
            DashboardPage.Load();
            NavBar.BatchReporting();
            Assert.True(BatchReportsTabBar.BatchAdministrationDisplayed, "BatchAdministrationDisplayed"); // Bug 28524: Brad 11/30/17:  it is ok that Reports Only user sees both tabs.
            Assert.True(BatchReportsTabBar.BatchQueueDisplayed, "BatchQueueDisplayed");
        }
    }
}
