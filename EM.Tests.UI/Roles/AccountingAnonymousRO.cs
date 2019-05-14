using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using OpenQA.Selenium;
using static EM.Tests.UI.Model.Diablo.Reports.ReportLaunch.ReportsList;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Roles
{
    public class AccountingAnonymousRO : BaseDiabloTest
    {
        public AccountingAnonymousRO()
            : base(LoginRole.AccountingAnonymous, false)
        {
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleAccountingAnonymousReadOnlyDashboard_TC28742()
        {
            DashboardPage.Load();
            // Assert.False(DashboardPage.AlertsWidgetDisplayed, "AlertsWidgetDisplayed");
            // Assert.False(DashboardPage.AnnouncementsWidgetDisplayed, "AnnouncementsDisplayed");
            // Assert.False(DashboardPage.NewsWidgetDisplayed, "NewsDisplayed");
            // Assert.False(DashboardPage.ShareBalanceWidgetDisplayed, "ShareBalanceDisplayed");
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleAccountingAnonymousReadOnlyNavigationBar_TC28742()
        {
            DashboardPage.Load();
            Assert.True(NavBar.DashboardDisplayed, "DashboardDisplayed");
            Assert.False(NavBar.AdministrationDisplayed, "AdministrationDisplayed");
            Assert.True(NavBar.ReportsDisplayed, "ReportsDisplayed");
            Assert.True(NavBar.SettingsDisplayed, "SettingsDisplayed");
            Assert.True(NavBar.HelpMenuDisplayed, "HelpMenuDisplayed");

            NavBar.ExpandReports();
            Assert.True(NavBar.RunReportsDisplayed, "RunReportsDisplayed");
            Assert.True(NavBar.BatchReportingDisplayed, "BatchReportingDisplayed");

            NavBar.ExpandSettings();
            Assert.False(NavBar.CompanyDisplayed, "CompanyDisplayed");
            Assert.False(NavBar.SecuritiesDisplayed, "SecuritiesDisplayed");
            Assert.False(NavBar.PlansDisplayed, "PlansDisplayed");
            Assert.True(NavBar.AccountingDisplayed, "AccountingDisplayed");
            Assert.False(NavBar.UtilitiesDisplayed, "UtilitiesDisplayed");

            NavBar.ExpandHelp();
            Assert.True(NavBar.HelpDisplayed, "HelpDisplayed");
            Assert.True(NavBar.SupportDisplayed, "SupportDisplayed");
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleAccountingAnonymousReadOnlyBatchReportsTabs_TC28742()
        {
            DashboardPage.Load();
            NavBar.BatchReporting();
            Assert.True(BatchReportsTabBar.BatchAdministrationDisplayed, "BatchAdministrationDisplayed");
            Assert.True(BatchReportsTabBar.BatchQueueDisplayed, "BatchQueueDisplayed");
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleAccountingAnonymousReadOnlyReportCategories_TC28742()
        {
            ReportsList.Load();
            ReportsList.Grid.FilterReset();
            var options = ReportsList.Grid.GetFilter(Column.Category).Options;
            Assert.That(options.Count, Is.EqualTo(4));
            Assert.That(options, Does.Contain("Accounting"));
            Assert.That(options, Does.Contain("Activity"));
            Assert.That(options, Does.Contain("Admin"));
            Assert.That(options, Does.Contain("User Defined"));
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleAccountingAnonymousReadOnlyAccountingTabs_TC28742()
        {
            DashboardPage.Load();
            NavBar.Accounting();
            Assert.True(AccountingTabBar.AccountingSetupDisplayed, "AccountingSetupDisplayed");
            Assert.True(AccountingTabBar.FiscalPeriodSetupDisplayed, "FiscalPeriodSetupDisplayed");
            Assert.True(AccountingTabBar.CorporateTaxEntitiesDisplayed, "CorporateTaxEntitiesDisplayed");
            Assert.True(AccountingTabBar.ExpectedForfeituresDisplayed, "ExpectedForfeituresDisplayed");
            Assert.True(AccountingTabBar.ValuationAssumptionsDisplayed, "ValuationAssumptionsDisplayed");
            Assert.True(AccountingTabBar.PerformanceSettingsDisplayed, "PerformanceSettingsDisplayed");
            Assert.True(AccountingTabBar.ModelingDisplayed, "ModelingDisplayed");
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleAccountingAnonymousReadOnlyOpenAccountingPerformanceSettingsTab_TC27281()
        {
            DashboardPage.Load();
            NavBar.Accounting();
            AccountingTabBar.OpenPerformanceSettingsTab();
        }

        //[Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleAccountingAnonymousReadOnlyBatchAdministrationPageHasNoSaveOrDeleteAction_TC28742()
        {
            BatchList.Load();
            BatchListActions.Load();
            Assume.That(BatchListActions.NewBatchReportDisplayed, Is.False, "Bug 32343:UX - Read Only roles have write access on Batch Reporting");
            Assume.That(BatchListActions.DeleteSelectedDisplayed, Is.False, "Bug 32343:UX - Read Only roles have write access on Batch Reporting");
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        // Bug 28693:UX - Batch Queue page is not loading
        public void RoleAccountingAnonymousReadOnlyBatchQueuePageHasNoSaveOrDeleteAction_TC28742()
        {
            BatchQueue.Load();
            Assert.False(BatchQueueActions.Load().DeleteSelectedDisplayed, "DeleteSelectedDisplayed");
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleAccountingAnonymousReadOnlyAccountingSetupPageHasNoSaveChangesButton_TC28742()
        {
            var page = AccountingSetup.Load();
            Assert.True(AccountingTabBar.AccountingSetupDisplayed, "AccountingSetupDisplayed");
            Assert.True(AccountingTabBar.FiscalPeriodSetupDisplayed, "FiscalPeriodSetupDisplayed");
            Assert.True(AccountingTabBar.CorporateTaxEntitiesDisplayed, "CorporateTaxEntitiesDisplayed");
            Assert.True(AccountingTabBar.ExpectedForfeituresDisplayed, "ExpectedForfeituresDisplayed");
            Assert.True(AccountingTabBar.ValuationAssumptionsDisplayed, "ValuationAssumptionsDisplayed");
            Assert.True(AccountingTabBar.PerformanceSettingsDisplayed, "PerformanceSettingsDisplayed");
            Assert.True(AccountingTabBar.ModelingDisplayed, "ModelingDisplayed");

            Assert.Throws<NoSuchElementException>(() => page.SaveChanges());
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleAccountingAnonymousReadOnlyFiscalPeriodSetupHasNoAddOrDeleteButtons_TC28742()
        {
            var page = FiscalPeriodSetup.Load();
            Assert.Throws<NoSuchElementException>(() => page.ClickAddNew());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelected());
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleAccountingAnonymousReadOnlyCorporateTaxEntitiesHasNoAddOrDeleteButtons_TC28742()
        {
            var page = CorporateTaxEntities.Load();
            Assert.Throws<NoSuchElementException>(() => page.AddNew());
            Assert.Throws<NoSuchElementException>(() => page.DeleteSelected());

            var modal = page.OpenTaxRatesForRow(0);
            Assert.Throws<NoSuchElementException>(() => modal.AddNewClick());
            Assert.Throws<NoSuchElementException>(() => modal.DeleteSelectedClick());
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleAccountingAnonymousReadOnlyEstimatedForfeituresHasNoAddOrDeleteButtons_TC28742()
        {
            var page = EstimatedForfeitures.Load();
            Assert.Throws<NoSuchElementException>(() => page.ClickAddNew());
            Assert.Throws<NoSuchElementException>(() => page.ClickDeleteSelected());

            //TODO check grid not editable
        }

        [Priority(1)]
        [Category(TestCategory.Bvt)]
        [Test]
        public void RoleAccountingAnonymousReadOnlyValuationAssumptionsHasNoAddOrDeleteButtons_TC28742()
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

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleAccountingAnonymousReadOnlyPerformanceSettingsHasNoAddOrDeleteButtons_TC28742()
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

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleAccountingAnonymousReadOnlyOpenModelingTab_TC28742()
        {
            DashboardPage.Load();
            NavBar.Accounting();
            AccountingTabBar.OpenModeling();
        }

        [Category(TestCategory.Bvt)]
        [Test]
        [Priority(1)]
        public void RoleAccountingAnonymousReadOnlyNameAndAddressReportNotVisibleInReportsList_TC32379()
        {
            var reportName = ReportsEnum.NameAndAddress.Title();

            ReportsList.Load();
            ReportsList.Grid.FilterReset(Column.ReportTitle.GetDescription(), reportName);
            Assert.That(ReportsList.Grid.Count, Is.EqualTo(0));
        }

        [TestCase(ReportsEnum.NameAndAddress)]
        [Priority(1)]
        public void RoleAccountingAnonymousReadOnlyReportNotVisibleInSearch_TC32379(ReportsEnum reportsEnum)
        {
            var searchTest1 = reportsEnum.Title();
            var searchTest2 = reportsEnum.Name();

            DashboardPage.Load();
            var matches1 = SearchBar.Search(searchTest1);
            Assert.That(matches1, Does.Not.Contain(searchTest1).IgnoreCase);

            var matches2 = SearchBar.Search(searchTest2);
            Assert.That(matches2, Does.Not.Contain(searchTest2).IgnoreCase);
        }
    }
}