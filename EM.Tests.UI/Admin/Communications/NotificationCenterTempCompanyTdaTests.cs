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
    /// This class contains test cases for a temporary company
    /// </summary>
    [Category(TestCategory.TdaOnly)]
    public class NotificationCenterTempCompanyTdaTests : BaseDiabloTempCompanyTest
    {
        [SetUp]
        public void SetUp()
        {
            Db.CreateTdaIssuerAssociation(CompanyId);
            Db.AddFeatureRecord(CompanyId, TestData.Feature.OnBoarding);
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
        [Priority(2)]
        public void ActivationNotificationsTabWhenDeletedAndCreatedAssociationTest_TC45868()
        {
            //Make sure the ActivationNotifications tab is deployed from the beginning
            NotificationsDashboard.Reload();
            var tabDisplayed = NotificationCenterTabBar.ActivationNotificationsDisplayed;
            Assert.That(tabDisplayed, Is.True);

            //Delete Tda (or as Issuer) association and make sure the ActivationNotifications tab is not displayed
            Db.DeleteTdaIssuerAssociation(CompanyId);
            NotificationsDashboard.Reload();
            var tabDisplayed2 = NotificationCenterTabBar.ActivationNotificationsDisplayed;
            Assert.That(tabDisplayed2, Is.False);

            //Add Tda (or as Issuer) association and make sure the ActivationNotifications tab is not displayed,
            //before the enabled feature is added
            Db.CreateTdaIssuerAssociation(CompanyId);
            NotificationsDashboard.Reload();
            var tabDisplayed3 = NotificationCenterTabBar.ActivationNotificationsDisplayed;
            Assert.That(tabDisplayed3, Is.False);

            //Add the enabled feature and make sure the ActivationNotifications tab is displayed now
            Db.AddFeatureRecord(CompanyId, TestData.Feature.OnBoarding);
            NotificationsDashboard.Reload();
            var tabDisplayed4 = NotificationCenterTabBar.ActivationNotificationsDisplayed;
            Assert.That(tabDisplayed4, Is.True);
        }

        [Test]
        [Priority(2)]
        public void NotificationStatusTabWhenDeletedAndCreatedAssociationTest_TC45868()
        {
            //Make sure the NotificationStatus tab is deployed from the beginning
            NotificationsDashboard.Reload();
            var tabDisplayed = NotificationCenterTabBar.NotificationStatusDisplayed;
            Assert.That(tabDisplayed, Is.True);

            //Delete Tda (or as Issuer) association and make sure the NotificationStatus tab is not displayed
            Db.DeleteTdaIssuerAssociation(CompanyId);
            NotificationsDashboard.Reload();
            var tabDisplayed2 = NotificationCenterTabBar.NotificationStatusDisplayed;
            Assert.That(tabDisplayed2, Is.False);

            //Add Tda (or as Issuer) association and make sure the NotificationStatus tab is not displayed,
            //before the enabled feature is added
            Db.CreateTdaIssuerAssociation(CompanyId);
            NotificationsDashboard.Reload();
            var tabDisplayed3 = NotificationCenterTabBar.NotificationStatusDisplayed;
            Assert.That(tabDisplayed3, Is.False);

            //Add the enabled feature and make sure the NotificationStatus tab is displayed now
            Db.AddFeatureRecord(CompanyId, TestData.Feature.OnBoarding);
            NotificationsDashboard.Reload();
            var tabDisplayed4 = NotificationCenterTabBar.NotificationStatusDisplayed;
            Assert.That(tabDisplayed4, Is.True);
        }

    }
}
