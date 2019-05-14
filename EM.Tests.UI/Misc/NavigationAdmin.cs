using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc
{
    [Priority(2)]
    [Category(TestCategory.Smoke)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class NavigationAdmin : BaseDiabloTest
    {
        [SetUp]
        public void OneTimeSetUp()
        {
            SecuredPage.Load();
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void NavBarDashboard()
        {
            DashboardPage.Load();
            Assert.That(DashboardPage.CompanyName, Does.Contain(CompanyName));

            Assert.True(NavBar.DashboardDisplayed);
            Assert.True(NavBar.AdministrationDisplayed);
            Assert.True(NavBar.ReportsDisplayed);
            Assert.True(NavBar.SettingsDisplayed);
            Assert.True(NavBar.HelpMenuDisplayed);

            NavBar.ExpandAdministration();
            Assert.True(NavBar.ParticipantsDisplayed);
            Assert.True(NavBar.GrantsDisplayed);
            Assert.True(NavBar.TransactionsDisplayed);
            Assert.True(NavBar.StatusDisplayed);
            Assert.True(NavBar.CommunicationsDisplayed);

            NavBar.ExpandReports();
            Assert.True(NavBar.RunReportsDisplayed);
            Assert.True(NavBar.BatchReportingDisplayed);

            NavBar.ExpandSettings();
            Assert.True(NavBar.CompanyDisplayed);
            Assert.True(NavBar.SecuritiesDisplayed);
            Assert.True(NavBar.PlansDisplayed);
            Assert.True(NavBar.AccountingDisplayed);
            Assert.True(NavBar.UtilitiesDisplayed);

            NavBar.ExpandHelp();
            Assert.True(NavBar.HelpDisplayed);
            if (EnvironmentManager.Instance.TestingEnvironment.TestingDataSource != "baml")
                Assert.True(NavBar.SupportDisplayed);
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void NavBarAdministrationParticipants_TC24531()
        {
            NavBar.Participants();
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void NavBarAdministrationGrants_TC24531()
        {
            NavBar.Grants();
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void NavBarAdministrationTransactions_TC24531()
        {
            NavBar.Transactions();
        }

        [Test]
        public void NavBarAdministrationEquityTransactions_TC24292()
        {
            NavBar.Transactions();
            TransactionsTabBar.OpenEquityTransactions();
        }

        [Test]
        public void NavBarAdministrationSecurityTransactions()
        {
            NavBar.Transactions();
            TransactionsTabBar.OpenSecurityTransactions();
        }

        [Test]
        public void NavBarAdministrationWarrants()
        {
            NavBar.Transactions();
            TransactionsTabBar.OpenWarrants();
        }

        [Test]
        public void NavBarAdministrationDividendsAndDEUs()
        {
            NavBar.Transactions();
            TransactionsTabBar.OpenDividendsAndDeus();
        }

        [Test]
        // Bug 28905:UX - Unauthorized error show up when opening Dividends and DEUs Detail page -- fixed
        public void NavBarAdministrationDividendsAndDEUsSummaryTab()
        {
            DashboardPage.Load();
            DividendsAndDeusDetail.Load();
            DividendsAndDeusTabBar.OpenDividendsSummary();
        }

        [Test]
        // Bug 28905:UX - Unauthorized error show up when opening Dividends and DEUs Detail page -- fixed
        public void NavBarAdministrationDividendsAndDEUsDetailTab()
        {
            DashboardPage.Load();
            DividendsAndDeusSummary.Load();
            DividendsAndDeusTabBar.OpenDividendsDetail();
        }

        [Test]
        public void NavBarAdministrationBankingCycleEvents()
        {
            NavBar.Transactions();
            TransactionsTabBar.OpenBankingCycleEvents();
        }

        [Test]
        public void NavBarAdministrationPnqVestingEvents()
        {
            NavBar.Transactions();
            TransactionsTabBar.OpenPnqVestingEvents();
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void NavBarAdministrationStatus_TC24531()
        {
            NavBar.Status();
        }

        [Test]
        public void NavBarAdministrationExerciseApprovals()
        {
            NavBar.Status();
            StatusTabBar.OpenExerciseApprovals();
        }

        [Test]
        [Priority(2)]
        public void NavBarAdministrationUploadStatus_TC16315()
        {
            NavBar.Status();
            StatusTabBar.OpenUploadStatus();
        }

        [Test]
        public void NavBarAdministrationSection16EventLog()
        {
            NavBar.Status();
            StatusTabBar.OpenSection16EventLog();
        }

        [Test]
        public void NavBarAdministrationOrders()
        {
            NavBar.Status();
            StatusTabBar.OpenOrders();
        }

        [Test]
        [Category(TestCategory.Bvt)]
        public void NavBarAdministrationCommunications_TC24531()
        {
            NavBar.Communications();
        }

        [Test]
        public void NavBarAdministrationDocumentLibrary()
        {
            NavBar.Communications();
            CommunicationsTabBar.OpenDocumentLibrary();
        }

        [Test]
        public void NavBarAdministrationNotificationCenter()
        {
            /*
            NavBar.Communications();
            Assume.That(CommunicationsTabBar.OpenNotificationCenter, Throws.Nothing,
                "Bug 32415:UX - Administration > Communication > Notification Center navigation not working propery");
            */
            DashboardPage.Load();
            NavBar.Communications();
            CommunicationsTabBar.OpenNotificationCenter();
        }

        [Test]
        public void NavBarAdministrationOnlineGrantCommunications_TC22950()
        {
            /*
            NavBar.Communications();
            Assume.That(CommunicationsTabBar.OpenOgc, Throws.Nothing,
                "Bug 32415:UX - Administration > Communication > Notification Center navigation not working propery");
            */
            DashboardPage.Load();
            NavBar.Communications();
            CommunicationsTabBar.OpenOgc();
        }

        [Test]
        [Priority(2)]
        public void NavBarAdministrationOpenGrantsThenParticipants_TC22527()
        {
            NavBar.Grants();
            NavBar.Participants();
        }
    }
}
