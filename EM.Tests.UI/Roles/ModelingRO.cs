using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    [Category(TestCategory.Bvt)]
    public class ModelingRO : BaseDiabloTest
    {
        // Bug 28521:UX - Unexpected error when logging in as Read Only user with roles: HR Admin, HR with Exercises, Modeling -- fixed
        public ModelingRO()
            : base(LoginRole.Modeling, false)
        {
        }

        [Test]
        [Priority(1)]
        public void RoleModelingReadOnlyDashboard()
        {
            DashboardPage.Load();
            Assert.False(DashboardPage.AnnouncementsWidgetDisplayed);
            Assert.False(DashboardPage.AlertsWidgetDisplayed);
            Assert.False(DashboardPage.NewsWidgetDisplayed);
            Assert.False(DashboardPage.ShareBalanceWidgetDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleModelingReadOnlyNavigationBar_TC28751()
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

        [Test]
        [Priority(1)]
        public void RoleModelingReadOnlyAccountingTabs_TC28751()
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
    }
}