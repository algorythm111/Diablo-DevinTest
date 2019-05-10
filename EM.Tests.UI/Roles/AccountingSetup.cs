using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using static EM.Tests.UI.Model.Diablo.Reports.ReportLaunch.ReportsList;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    [Category(TestCategory.Bvt)]
    public class AccountingSetup : BaseDiabloTest
    {
        public AccountingSetup()
            : base(LoginRole.AccountingSetup, true)
        {
        }

        [Test]
        [Priority(2)]
        public void RoleAccountingSetupDashboard_TC28149()
        {
            DashboardPage.Load();
            Assert.False(DashboardPage.AlertsWidgetDisplayed);
            Assert.False(DashboardPage.AnnouncementsWidgetDisplayed);
            Assert.False(DashboardPage.NewsWidgetDisplayed);
            Assert.False(DashboardPage.ShareBalanceWidgetDisplayed);
        }

        [Test]
        [Priority(2)]
        public void RoleAccountingSetupLoginAsUserWithAccountingSetupRole_TC28149()
        {
            DashboardPage.Load();
            Assert.True(NavBar.DashboardDisplayed);
            Assert.False(NavBar.AdministrationDisplayed);
            Assert.True(NavBar.ReportsDisplayed);
            Assert.True(NavBar.SettingsDisplayed);
            Assert.True(NavBar.HelpMenuDisplayed);

            NavBar.ExpandReports();
            Assert.True(NavBar.RunReportsDisplayed);
            Assert.False(NavBar.BatchReportingDisplayed);

            NavBar.ExpandSettings();
            Assert.False(NavBar.CompanyDisplayed);
            Assert.False(NavBar.SecuritiesDisplayed);
            Assert.False(NavBar.PlansDisplayed);
            Assert.True(NavBar.AccountingDisplayed);
            Assert.False(NavBar.UtilitiesDisplayed);

            NavBar.ExpandHelp();
            Assert.True(NavBar.HelpDisplayed);
            Assert.True(NavBar.SupportDisplayed);
        }

        [Test] 
        // Bug 28529: Admin category is not listed (1 test)
        public void RoleAccountingSetupReportCategories()
        {
            var options = ReportsList.Load().Grid.GetFilter(Column.Category).Options;
            Assert.That(options.Count, Is.EqualTo(2));
            Assert.That(options, Does.Contain("Accounting"));
            Assert.That(options, Does.Contain("Activity"));
        }

        [Test]
        [Priority(2)]
        public void RoleAccountingSetupAccountingTabs_TC28149()
        {
            DashboardPage.Load();
            NavBar.Accounting();
            Assert.True(AccountingTabBar.AccountingSetupDisplayed);
            Assert.True(AccountingTabBar.FiscalPeriodSetupDisplayed);
            Assert.True(AccountingTabBar.CorporateTaxEntitiesDisplayed);
            Assert.True(AccountingTabBar.ExpectedForfeituresDisplayed);
            Assert.True(AccountingTabBar.ValuationAssumptionsDisplayed);
            Assert.True(AccountingTabBar.PerformanceSettingsDisplayed);
            Assert.True(AccountingTabBar.ModelingDisplayed);
        }
    }
}