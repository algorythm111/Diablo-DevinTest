using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppNavigation : BaseDiabloTest
    {
        public EsppNavigation() :
            base(LoginRole.ESPPPlanAdmin, true)
        { }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            SecuredPage.Load();
        }

        // Administration

        [Test]
        public void EsppNavBarDashboard()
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
            Assert.True(NavBar.OfferingPeriodsDisplayed);
            Assert.True(NavBar.StatusDisplayed);
            Assert.True(NavBar.DispositionsDisplayed);
            Assert.True(NavBar.ParticipantTransactionsDisplayed);
            Assert.True(NavBar.EnrolmentListDisplayed);
            Assert.True(NavBar.NotificationsDisplayed);

            NavBar.ExpandReports();
            Assert.True(NavBar.RunReportsDisplayed);
            Assert.True(NavBar.BatchReportingDisplayed);

            NavBar.ExpandSettings();
            Assert.True(NavBar.EsppPlansDisplayed);
            Assert.True(NavBar.EsppParticipantPortalDisplayed);
            Assert.True(NavBar.EsppSalariesDisplayed);
            Assert.True(NavBar.EsppForfeiturePercentageDisplayed);
            Assert.True(NavBar.EsppVolatilityRateDisplayed);
            //Assert.True(NavBar.EsppLookupsDisplayed);
            Assert.True(NavBar.SecuritiesDisplayed);
            Assert.True(NavBar.UtilitiesDisplayed);

            NavBar.ExpandHelp();
            Assert.True(NavBar.HelpDisplayed);
            if (!EnvironmentManager.Instance.IsBaml)
                Assert.True(NavBar.SupportDisplayed);
        }

        [Test]
        [Priority(1)]
        public void EsppDashboardWidgets_TC28778()
        {
            DashboardPage.Load();
            Assert.True(DashboardPage.AlertsWidgetDisplayed);
            Assert.True(DashboardPage.AnnouncementsWidgetDisplayed);
            if (!EnvironmentManager.Instance.IsBaml)
                Assert.True(DashboardPage.NewsWidgetDisplayed);
            Assert.False(DashboardPage.ShareBalanceWidgetDisplayed);
        }

        [Test]
        [Priority(1)]
        public void EsppNavBarAdministrationParticipants_TC28771_TC29076()
        {
            NavBar.Participants();
        }

        [Test]
        [Priority(1)]
        public void EsppNavBarAdministrationOfferingPeriods_TC28773_TC29078()
        {
            NavBar.OfferingPeriods();
        }

        [Test]
        public void EsppNavBarAdministrationStatus()
        {
            NavBar.UploadStatus();
        }

        [Test]
        public void EsppNavBarAdministrationDispositions()
        {
            NavBar.Dispositions();
        }

        [Test]
        [Priority(2)]
        public void EsppNavBarAdministrationParticipantTransactions_TC34762()
        {
            NavBar.ParticipantTransactions();
        }

        [Test]
        public void EsppNavBarAdministrationEnrolmentList()
        {
            NavBar.EnrollmentList();
        }

        [Test]
        [Priority(2)]
        public void EsppNavBarAdministrationNotifications_TC32098()
        {
            NavBar.EsppNotifications();
        }

        [Test]
        [Priority(2)]
        public void EsppNavBarAdministrationNotificationCenterProfile_TC32098()
        {
            EsppNotificationCernterAdministration.Load();
            EsppNotificationCenterTabBar.OpenProfile();
        }

        [Test]
        [Priority(2)]
        public void EsppNavBarAdministrationNotificationCenterAdministration_TC32098()
        {
            NavBar.EsppNotifications();
            EsppNotificationCenterTabBar.OpenAdministration();
        }

        [Test]
        [Priority(2)]
        public void EsppNavBarAdministrationNotificationCenterHistory_TC32098()
        {
            EsppNotificationCernterAdministration.Load();
            EsppNotificationCenterTabBar.OpenHistory();
        }

        // Reports

        [Test]
        public void EsppNavBarReportsRunReports()
        {
            NavBar.RunReports();
        }

        [Test]
        public void EsppNavBarReportsBatchReporting()
        {
            NavBar.BatchReporting();
        }

        [Test]
        [Priority(1)]
        public void EsppBatchQueue_TC29081()
        {
            BatchList.Load();
            BatchReportsTabBar.BatchQueue();
        }

        [Test]
        public void EsppNavBarReportsBatchAdministration()
        {
            BatchQueue.Load();
            BatchReportsTabBar.BatchAdministration();
        }

        [Test]
        public void EsppNavBarReportsBatchQueue()
        {
            NavBar.BatchReporting();
            BatchReportsTabBar.BatchQueue();
        }

        // Settings

        [Test]
        [Priority(1)]
        public void EsppNavBarSettingsPlans_TC28777()
        {
            NavBar.EsppPlans();
        }

        [Test]
        public void EsppNavBarSettingsPatricipantPortalConfig()
        {
            NavBar.EsppParticipantPortal();
        }

        [Test]
        public void EsppNavBarSettingsSalaries()
        {
            NavBar.Salaries();
        }


        [Test]
        public void EsppNavBarSettingsForfeiturePercentage()
        {
            NavBar.EsppForfeiturePercentage();
        }

        [Test]
        public void EsppNavBarSettingsVolatilityRates()
        {
            NavBar.EsppVolatilityRate();
        }

        //[Test]
        //public void EsppNavBarSettingsLookupTables()
        //{
        //    NavBar.EsppLookupTables();
        //}

        [Test]
        public void EsppNavBarSettingsSecurities()
        {
            NavBar.Securities();
        }

        [Test]
        [Priority(2)]
        public void EsppNavBarSettingsUtilities_TC34762()
        {
            NavBar.UtilitiesExpectingLookupTables();
        }

        [Test]
        [Priority(2)]
        public void EsppNavBarHelp_TC37258()
        {
            NavBar.EsppHelp();
        }
    }
}
