using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium;
using static EM.Tests.UI.Model.Diablo.Reports.ReportLaunch.ReportsList;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    [Category(TestCategory.Bvt)]
    public class AccountingSetupRO : BaseDiabloTest
    {
        public AccountingSetupRO()
            : base(LoginRole.AccountingSetup, false)
        {
        }

        [Test]
        [Priority(1)]
        public void RoleAccountingSetupReadOnlyDashboard_TC28744()
        {
            DashboardPage.Load();
            Assert.False(DashboardPage.AlertsWidgetDisplayed);
            Assert.False(DashboardPage.AnnouncementsWidgetDisplayed);
            Assert.False(DashboardPage.NewsWidgetDisplayed);
            Assert.False(DashboardPage.ShareBalanceWidgetDisplayed);
        }

        [Test]
        [Priority(1)]
        public void RoleAccountingSetupReadOnlyLoginAsUserWithAccountingSetupRole_TC28744()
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
        [Priority(1)]
        public void RoleAccountingSetupReadOnlyReportCategories_TC28744()
        {
            var options = ReportsList.Load().Grid.GetFilter(Column.Category).Options;
            Assert.That(options.Count, Is.EqualTo(2));
            Assert.That(options, Does.Contain("Accounting"));
            Assert.That(options, Does.Contain("Activity"));
        }

        [Test]
        [Priority(1)]
        public void RoleAccountingSetupReadOnlyAccountingTabs_TC28744()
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

        [Test]
        [Priority(1)]
        public void RoleAccountingSetupReadOnlyAccountingSetupPageHasNoSaveOrDeleteAction_TC28744()
        {
            var page = AccountingSetup.Load();
            Assert.Throws<NoSuchElementException>(() => page.SaveChanges());
        }

        [Test]
        [Priority(1)]
        public void RoleAccountingSetupReadOnlyFiscalPeriodSetupHasNoAddOrDeleteButtons_TC28744()
        {
            var page = FiscalPeriodSetup.Load();
            Assert.Throws<NoSuchElementException>(() => page.ClickAddNew());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelected());
        }

        [Test]
        [Priority(1)]
        public void RoleAccountingSetupReadOnlyCorporateTaxEntitiesHasNoAddOrDeleteButtons_TC28744()
        {
            var page = CorporateTaxEntities.Load();
            Assert.Throws<NoSuchElementException>(() => page.AddNew());
            Assert.Throws<NoSuchElementException>(() => page.DeleteSelected());

            var modal = page.OpenTaxRatesForRow(0);
            Assert.Throws<NoSuchElementException>(() => modal.AddNewClick());
            Assert.Throws<NoSuchElementException>(() => modal.DeleteSelectedClick());
        }

        [Test]
        [Priority(1)]
        public void RoleAccountingSetupReadOnlyEstimatedForfeituresHasNoAddOrDeleteButtons_TC28744()
        {
            var page = EstimatedForfeitures.Load();
            Assert.Throws<NoSuchElementException>(() => page.ClickAddNew());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelected());
        }

        [Test]
        [Priority(1)]
        public void RoleAccountingSetupReadOnlyValuationAssumptionsHasNoAddOrDeleteButtons_TC28744()
        {
            var page = ValuationAssumptions.Load().ToggleAll();

            Assert.False(page.AddNewExpectedTermDisplayed, "AddNewExpectedTermDisplayed");
            Assert.False(page.DeleteSelectedExpectedTermDisplayed, "DeleteSelectedExpectedTermDisplayed");
            Assert.False(page.AddNewDividendYieldDisplayed, "AddNewDividendYieldDisplayed");
            Assert.False(page.DeleteSelectedDividendYieldDisplayed, "DeleteSelectedDividendYieldDisplayed");
            Assert.False(page.CalculateAddPeerGroupVolatilityDisplayed, "CalculateAddPeerGroupVolatilityDisplayed");
            Assert.False(page.DeleteSelectedVolatilityRateDisplayed, "DeleteSelectedVolatilityRateDisplayed");
            Assert.False(page.CalculateAddPeerGroupVolatilityDisplayed, "CalculateAddPeerGroupVolatilityDisplayed");
            Assert.False(page.DeleteSelectedPeerGroupVolatilityDisplayed, "DeleteSelectedPeerGroupVolatilityDisplayed");

            Assert.Throws<NoSuchElementException>(() => page.ClickAddNewExpectedTerm());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelectedExpectedTerm());

            Assert.Throws<NoSuchElementException>(() => page.AddNewDividendYield());
            Assert.Throws<NoSuchElementException>(() => page.DeleteSelectedDividendYield());

            Assert.Throws<NoSuchElementException>(() => page.ClickCalculateAddPeerGroupVolatility());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelectedVolatilityRate());

            Assert.Throws<NoSuchElementException>(() => page.ClickAddPeerGroupProfileTicker());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelectedTickers());

            Assert.Throws<NoSuchElementException>(() => page.ClickCalculateAddPeerGroupVolatility());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelectedPeerGroupVolatility());
        }

        [Test]
        [Priority(1)]
        public void RoleAccountingSetupReadOnlyPerformanceSettingsHasNoAddOrDeleteButtons_TC28744()
        {
            var page = PerformanceSettings.Load().ExpandAll();

            Assert.False(page.AddNewExpectedVestFactorDisplayed, "AddNewExpectedVestFactorDisplayed");
            Assert.False(page.DeleteSelectedExpectedVestFactorDisplayed, "DeleteSelectedExpectedVestFactorDisplayed");
            Assert.False(page.AddNewEpsPerformaceFactorDisplayed, "AddNewEpsPerformaceFactorDisplayed");
            Assert.False(page.DeleteSelectedPerformaceFactorDisplayed, "DeleteSelectedPerformaceFactorDisplayed");
            Assert.False(page.AddNewPerformanceFlagDisplayed, "AddNewPerformanceFlagDisplayed");
            Assert.False(page.DeleteSelectedPerformanceFlagDisplayed, "DeleteSelectedPerformanceFlagDisplayed");

            Assert.Throws<NoSuchElementException>(() => page.ClickAddNewExpectedVestFactor());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelectedExpectedVestFactor());

            Assert.Throws<NoSuchElementException>(() => page.ClickAddNewEpsPerformanceFactor());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelectedPerformanceFactor());

            Assert.Throws<NoSuchElementException>(() => page.ClickAddNewPerformanceFlag());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelectedPerformanceFlag());
        }
    }
}