using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Db;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Admin.Communications
{
    /// <summary>
    /// This class contains test cases for the existing company, which has assocation with the broker and the onboarding  feature is enabled
    /// </summary>
    [Category(TestCategory.TdaOnly)]
    public class NotificationCenterTdaTests : BaseTdaDiabloTest
    {
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            Db.CreateTdaIssuerAssociation(TdaClientCompanyId);
        }

        [SetUp]
        public void SetUp()
        {
            Assert.That(Db.FeatureRepository.IsFeatureEnabled(TestData.Feature.OnBoarding, CompanyId).Enabled, Is.True, "OnBoarding feature is disabled for the company " + CompanyName);
        }

        [Test]
        [Priority(2)]
        public void ActivationNotificationsTabDisplayedTest_TC45868()
        {
            NotificationsDashboard.Reload();
            var tabDisplayed = NotificationCenterTabBar.ActivationNotificationsDisplayed;

            Assert.That(tabDisplayed, Is.True);
        }

        [Test]
        [Priority(2)]
        public void NotificationStatusTabDisplayedTest_TC45868()
        {
            NotificationsDashboard.Reload();
            var tabDisplayed = NotificationCenterTabBar.NotificationStatusDisplayed;

            Assert.That(tabDisplayed, Is.True);
        }



        [Category(TestCategory.Smoke)]
        [Test]
        [Priority(2)]
        public void OpenActivationNotificationsTabTest()
        {
            NotificationsDashboard.Reload();
            NotificationCenterTabBar.OpenActivationNotifications();
        }

        [Category(TestCategory.Smoke)]
        [Test]
        [Priority(2)]
        public void OpenNotificationStatusTabTest()
        {
            NotificationsDashboard.Reload();
            NotificationCenterTabBar.OpenNotificationStatus();
        }
    }
}
