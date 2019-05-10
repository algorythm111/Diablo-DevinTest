using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    [Category(TestCategory.Bvt)]
    [Priority(2)]
    public class Modeling : BaseDiabloTest
    {
        public Modeling()
            : base(LoginRole.Modeling, true)
        {
        }

        [Test]
        public void RoleModelingDashboard()
        {
            DashboardPage.Load();
            Assert.False(DashboardPage.AnnouncementsWidgetDisplayed);
            Assert.False(DashboardPage.AlertsWidgetDisplayed);
            Assert.False(DashboardPage.NewsWidgetDisplayed);
            Assert.False(DashboardPage.ShareBalanceWidgetDisplayed);
        }

        [Test]
        public void RoleModelingNavigationBar_TC28146()
        {
            DashboardPage.Load();
            Assert.True(NavBar.DashboardDisplayed);
            Assert.False(NavBar.AdministrationDisplayed);
            Assert.False(NavBar.ReportsDisplayed);
            Assert.True(NavBar.SettingsDisplayed);
            Assert.True(NavBar.HelpMenuDisplayed);

            NavBar.ExpandSettings();
            Assert.False(NavBar.CompanyDisplayed);
            Assert.False(NavBar.SecuritiesDisplayed);
            Assert.False(NavBar.PlansDisplayed);
            Assert.True(NavBar.AccountingDisplayed);
            Assert.False(NavBar.UtilitiesDisplayed);

            NavBar.ExpandHelp();
            Assert.False(NavBar.HelpDisplayed);
            Assert.True(NavBar.SupportDisplayed);
        }

        // Bug 28909:UX - Clicking on Settings-Accounting from Nav Bar opens Unauthorized page for Modeling role
        [Test]
        public void RoleModelingAccountingTabs()
        {
            DashboardPage.Load();
            NavBar.ExpandSettings().OpenAccountingExpectingModeling();
            Assert.False(AccountingTabBar.AccountingSetupDisplayed);
            Assert.False(AccountingTabBar.FiscalPeriodSetupDisplayed);
            Assert.False(AccountingTabBar.CorporateTaxEntitiesDisplayed);
            Assert.False(AccountingTabBar.ExpectedForfeituresDisplayed);
            Assert.False(AccountingTabBar.ValuationAssumptionsDisplayed);
            Assert.False(AccountingTabBar.PerformanceSettingsDisplayed);
            Assert.True(AccountingTabBar.ModelingDisplayed);
        }

        //TODO url test
    }
}