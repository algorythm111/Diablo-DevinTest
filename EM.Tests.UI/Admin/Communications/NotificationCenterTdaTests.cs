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

    [Category(TestCategory.TdaOnly)]
    class NotificationCenterTdaTests : BaseTdaDiabloTest
    {

        [TearDown]
        public void TearDown()
        {
            Db.EnableOnboardingFeature(TdaClientCompanyId);
            Db.EnableLongSharesFeature(TdaClientCompanyId);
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
        //This should be tested for temporary companies 
        //[Test]
        //[Priority(2)]
        //public void ActivationNotificationsTabNotDisplayedWhenFeatureDisabledTest_TC45868()
        //{
        //    Db.DisableOnboardingFeature(TdaClientCompanyId);
        //    NotificationsDashboard.Reload();
        //    var tabDisplayed = NotificationCenterTabBar.ActivationNotificationsDisplayed;

        //    Assert.That(tabDisplayed, Is.False);
        //}

        //[Test]
        //[Priority(2)]
        //public void NotificationStatusTabNotDisplayedWhenFeatureDisabledTest_TC45868()
        //{
        //    Db.DisableOnboardingFeature(TdaClientCompanyId);
        //    NotificationsDashboard.Reload();
        //    var tabDisplayed = NotificationCenterTabBar.NotificationStatusDisplayed;

        //    Assert.That(tabDisplayed, Is.False);
        //}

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
