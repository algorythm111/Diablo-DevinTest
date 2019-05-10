using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    [Category(TestCategory.Bvt)]
    public class ImplementationAdmin : BaseDiabloTest
    {
        public ImplementationAdmin()
            : base(LoginRole.ImplementationAdmin, true)
        {
        }

        [Test]
        [Priority(2)]
        public void RoleImplementationAdminDashboard()
        {
            DashboardPage.Load();
            Assert.False(DashboardPage.AlertsWidgetDisplayed);
            Assert.False(DashboardPage.AnnouncementsWidgetDisplayed);
            Assert.False(DashboardPage.NewsWidgetDisplayed);
            Assert.False(DashboardPage.ShareBalanceWidgetDisplayed);
        }

        [Test]
        [Priority(2)]
        public void RoleImplementationAdminLoginAsUserWithImplementationAdminRole_TC28148()
        {
            DashboardPage.Load();
            Assert.True(NavBar.DashboardDisplayed);
            Assert.True(NavBar.AdministrationDisplayed);
            Assert.True(NavBar.ReportsDisplayed);
            Assert.False(NavBar.SettingsDisplayed);
            Assert.True(NavBar.HelpMenuDisplayed);

            NavBar.ExpandAdministration();
            Assert.False(NavBar.ParticipantsDisplayed);
            Assert.False(NavBar.GrantsDisplayed);
            Assert.False(NavBar.TransactionsDisplayed);
            Assert.False(NavBar.StatusDisplayed);
            Assert.False(NavBar.CommunicationsDisplayed);

            NavBar.ExpandReports();
            Assert.True(NavBar.RunReportsDisplayed);
            Assert.False(NavBar.BatchReportingDisplayed);

            NavBar.ExpandHelp();
            Assert.True(NavBar.HelpDisplayed);
            Assert.True(NavBar.SupportDisplayed);
        }
    }
}