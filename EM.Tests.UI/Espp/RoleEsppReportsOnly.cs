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
            Assert.True(NavBar.DashboardDisplayed);
            Assert.False(NavBar.AdministrationDisplayed);
            Assert.True(NavBar.ReportsDisplayed);
            Assert.False(NavBar.SettingsDisplayed);
            Assert.True(NavBar.HelpMenuDisplayed);

            NavBar.ExpandReports();
            Assert.True(NavBar.RunReportsDisplayed);
            Assert.True(NavBar.BatchReportingDisplayed);
            Assert.False(NavBar.ReportsBuilderDisplayed);
        }
    }
}
