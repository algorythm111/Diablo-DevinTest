using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class RoleEsppReportsOnly : BaseDiabloTempCompanyTest
    {
        public RoleEsppReportsOnly() :
            base(LoginRole.ESPPReportsOnly, true)
        { }

        [Test]
        public void RoleESPPReportsOnlyDashboard_TC36878()
        {
            DashboardPage.Load();
        }

        [Test]
        [Priority(2)]
        public void RoleEsppReportsOnlyVisibleNavBarItems_TC41758()
        {
            DashboardPage.Load();
            Assert.True(NavBar.DashboardDisplayed, "DashboardDisplayed");
            Assert.False(NavBar.AdministrationDisplayed, "AdministrationDisplayed");
            Assert.True(NavBar.ReportsDisplayed, "ReportsDisplayed");
            Assert.True(NavBar.SettingsDisplayed, "SettingsDisplayed"); // Accessible to this role since 19.3 (WI 44941)
            Assert.True(NavBar.HelpMenuDisplayed, "HelpMenuDisplayed");

            NavBar.ExpandReports();
            Assert.True(NavBar.RunReportsDisplayed, "RunReportsDisplayed");
            Assert.True(NavBar.BatchReportingDisplayed, "BatchReportingDisplayed");
            Assert.False(NavBar.ReportsBuilderDisplayed, "ReportsBuilderDisplayed");
        }
    }
}
