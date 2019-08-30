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
    ///
    /// This class contains test cases for a temporary company
    /// </summary>
     [Category(TestCategory.TdaOnly)]
    public class NotificationCenterTempCompanyTdaTests : BaseDiabloTempCompanyTest
    {
        [SetUp]
        public void SetUp()
        {
            Db.CreateTdaIssuerAssociation(CompanyId);
            Db.AddFeatureRecord(CompanyId, 1);

        }

        [TearDown]
        public void TearDown()
        {
            Db.EnableOnboardingFeature(CompanyId);
        }

     [Test]
        [Priority(2)]
        public void ActivationNotificationsTabNotDisplayedWhenFeatureDisabledTest_TC45868()
        {
            Db.DisableOnboardingFeature(CompanyId);
            NotificationsDashboard.Reload();
            var tabDisplayed = NotificationCenterTabBar.ActivationNotificationsDisplayed;

            Assert.That(tabDisplayed, Is.False);
            }

        [Test]
        [Priority(2)]
        public void NotificationStatusTabNotDisplayedWhenFeatureDisabledTest_TC45868()
        {
            Db.DisableOnboardingFeature(CompanyId);
            NotificationsDashboard.Reload();
            var tabDisplayed = NotificationCenterTabBar.NotificationStatusDisplayed;

            Assert.That(tabDisplayed, Is.False);
            
        }

        [Test]
        public void ActivationNotificationsTabWhenDeletedAndCreatedAssiciationTest()
        {

            NotificationsDashboard.Reload();
            var tabDisplayed = NotificationCenterTabBar.ActivationNotificationsDisplayed;
            Assert.That(tabDisplayed, Is.True);

            Db.DeleteTdaIssuerAssociation(CompanyId);

            NotificationsDashboard.Reload();
            var tabDisplayed2 = NotificationCenterTabBar.ActivationNotificationsDisplayed;
            Assert.That(tabDisplayed2, Is.False);

            Db.CreateTdaIssuerAssociation(CompanyId);
            Db.AddFeatureRecord(CompanyId, 1);

            NotificationsDashboard.Reload();
            var tabDisplayed3 = NotificationCenterTabBar.ActivationNotificationsDisplayed;
            Assert.That(tabDisplayed3, Is.True);
        }

        [Test]
        public void NotificationStatusTabWhenDeletedAndCreatedAssiciationTest()
        {

            NotificationsDashboard.Reload();
            var tabDisplayed = NotificationCenterTabBar.NotificationStatusDisplayed;
            Assert.That(tabDisplayed, Is.True);

            Db.DeleteTdaIssuerAssociation(CompanyId);

            NotificationsDashboard.Reload();
            var tabDisplayed2 = NotificationCenterTabBar.NotificationStatusDisplayed;
            Assert.That(tabDisplayed2, Is.False);

            Db.CreateTdaIssuerAssociation(CompanyId);
            Db.AddFeatureRecord(CompanyId, 1);

            NotificationsDashboard.Reload();
            var tabDisplayed3 = NotificationCenterTabBar.NotificationStatusDisplayed;
            Assert.That(tabDisplayed3, Is.True);
        }

    }
}
