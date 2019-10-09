using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class RoleEsppAccountingAnonymous : BaseDiabloTempCompanyTest
    {
        public RoleEsppAccountingAnonymous() :
            base(LoginRole.ESPPAccountingAnonymous, true)
        { }

        [Test]
        public void RoleEsppAccountingAnonymousDashboard_TC36878()
        {
            DashboardPage.Load();
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void RoleEsppAccountingAnonymousNavigationBar_TC28147()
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
            Assert.True(NavBar.CompanyDisplayed, "CompanyDisplayed"); // Accessible to this role since 19.3 (WI 44941)
            Assert.False(NavBar.SecuritiesDisplayed, "SecuritiesDisplayed");
            Assert.False(NavBar.PlansDisplayed, "PlansDisplayed");
            Assert.True(NavBar.AccountingDisplayed, "AccountingDisplayed");
            Assert.False(NavBar.UtilitiesDisplayed, "UtilitiesDisplayed");
            Assert.True(NavBar.EsppPlansDisplayed, "EsppPlansDisplayed");
            //Assert.True(NavBar.EsppForfeiturePercentageDisplayed, "EsppForfeiturePercentageDisplayed");
            //Assert.True(NavBar.EsppVolatilityRateDisplayed, "EsppVolatilityRateDisplayed");

            NavBar.ExpandHelp();
            Assert.True(NavBar.HelpDisplayed, "HelpDisplayed");
            if (!EnvironmentManager.Instance.IsBaml)
                Assert.True(NavBar.SupportDisplayed, "SupportDisplayed");
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void RoleEsppAccountingAnonymousBatchReportsTabs()
        {
            DashboardPage.Load();
            NavBar.BatchReporting();
            Assert.True(BatchReportsTabBar.BatchAdministrationDisplayed, "BatchAdministrationDisplayed");
            Assert.True(BatchReportsTabBar.BatchQueueDisplayed, "BatchQueueDisplayed");
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void RoleEsppAccountingAnonymousAccountingTabs()
        {
            DashboardPage.Load();
            NavBar.Accounting();
            Assert.True(AccountingTabBar.AccountingSetupDisplayed, "AccountingSetupDisplayed");
            //Assert.True(AccountingTabBar.FiscalPeriodSetupDisplayed, "FiscalPeriodSetupDisplayed");
            Assert.True(AccountingTabBar.CorporateTaxEntitiesDisplayed, "CorporateTaxEntitiesDisplayed");
            //Assert.True(AccountingTabBar.ExpectedForfeituresDisplayed, "ExpectedForfeituresDisplayed");
            Assert.True(AccountingTabBar.ValuationAssumptionsDisplayed, "ValuationAssumptionsDisplayed");
            //Assert.True(AccountingTabBar.PerformanceSettingsDisplayed, "PerformanceSettingsDisplayed");
            //Assert.True(AccountingTabBar.ModelingDisplayed, "ModelingDisplayed");
            Assert.True(AccountingTabBar.EsppForfeiturePercentageDisplayed, "EsppForfeiturePercentageDisplayed");
        }

        [TestCase("/em/Administration/Status/Index")]
        [TestCase("/em/Administration/Communication/Index")]
        [TestCase("/em/Administration/Participants/Index")]
        [TestCase("/em/Administration/Participants/Detail")] // new participant
        [TestCase("/em/Administration/Participants/Detail/3737035")] //Calresien
        [TestCase("/em/Administration/Grants/Index")]
        [TestCase("/em/Administration/Grants/Detail#/Grantees")] // new grant
        [TestCase("/em/Administration/Transactions/Index")]
        [TestCase("/em/Administration/Communication/Index#/DocumentLibrary/Details/0")] // New Document
        [TestCase("/em/Administration/Communication/Index#/NotificationCenter/CustomNotifications")]
        [TestCase("/em/Settings/Utilities/Index")]
        [TestCase("/em/Settings/Securities/Index")]
        [TestCase("/em/Settings/Securities/Detail/67503")] // Option Shares
        //[TestCase("/em/Settings/Company/Index")] // Since 19.3, ESPP Accounting Anonymous does have access to the company settings. See WI 44941.
        [TestCase("/em/Settings/Plan/Index")]
        [TestCase("/em/Settings/Plan/Detail/74993#/Profile")] // Option Plan
        public void RoleEsppAccountingAnonymousShouldShowUnauthorized(string p)
        {
            DashboardPage.Load();

            var page = new ErrorPage(Driver, p);

            Assume.That(page.Load, Throws.Nothing,
                "Bug 29046:UX - some pages are accessible by typing its URL Reports Only Read Write");

            Assume.That(page.Header, Is.EqualTo("Unauthorized"),
                "Bug 29046:UX - some pages are accessible by typing its URL Reports Only Read Write");

            Assume.That(page.Message, Does.Contain("Your current credentials do not have access to this page"),
                "Bug 29046:UX - some pages are accessible by typing its URL Reports Only Read Write");
        }
    }
}
