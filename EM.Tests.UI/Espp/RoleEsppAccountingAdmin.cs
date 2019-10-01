using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class RoleEsppAccountingAdmin : BaseDiabloTempCompanyTest
    {
        public RoleEsppAccountingAdmin() :
            base(LoginRole.ESPPAccountingAdmin, true)
        { }

        [Test]
        public void RoleEsppAccountingAdminDashboard()
        {
            DashboardPage.Load();
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void RoleEsppAccountingAdminNavigationBar_TC46539()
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
            Assert.True(NavBar.CompanyDisplayed, "CompanyDisplayed");
            Assert.False(NavBar.SecuritiesDisplayed, "SecuritiesDisplayed");
            Assert.False(NavBar.PlansDisplayed, "PlansDisplayed");
            Assert.True(NavBar.AccountingDisplayed, "AccountingDisplayed");
            Assert.False(NavBar.UtilitiesDisplayed, "UtilitiesDisplayed");
            Assert.True(NavBar.EsppPlansDisplayed, "EsppPlansDisplayed");

            NavBar.ExpandHelp();
            Assert.True(NavBar.HelpDisplayed, "HelpDisplayed");
            if (!EnvironmentManager.Instance.IsBaml)
                Assert.True(NavBar.SupportDisplayed, "SupportDisplayed");
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void RoleEsppAccountingAdminBatchReportsTabs()
        {
            DashboardPage.Load();
            NavBar.BatchReporting();
            Assert.True(BatchReportsTabBar.BatchAdministrationDisplayed, "BatchAdministrationDisplayed");
            Assert.True(BatchReportsTabBar.BatchQueueDisplayed, "BatchQueueDisplayed");
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void RoleEsppAccountingAdminAccountingTabs()
        {
            DashboardPage.Load();
            NavBar.Accounting();
            Assert.True(AccountingTabBar.AccountingSetupDisplayed, "AccountingSetupDisplayed");
            Assert.True(AccountingTabBar.CorporateTaxEntitiesDisplayed, "CorporateTaxEntitiesDisplayed");
            Assert.True(AccountingTabBar.ValuationAssumptionsDisplayed, "ValuationAssumptionsDisplayed");
            Assert.True(AccountingTabBar.EsppForfeiturePercentageDisplayed, "EsppForfeiturePercentageDisplayed");
        }

        [Test]
        public void RoleEsppAccountingAdminPages_TC46539()
        {
            DashboardPage.Load();
            NavBar.RunReports();
            NavBar.BatchReporting();
            NavBar.CompanyEspp();
            NavBar.EsppPlans();
            NavBar.Accounting();
            AccountingTabBar.OpenAccountingSetup();
            AccountingTabBar.OpenCorporateTaxEntitiesTab();
            AccountingTabBar.OpenEsppValuationAssumptions();
            AccountingTabBar.OpenEsppForfeiturePercentage();
        }
    }
}
