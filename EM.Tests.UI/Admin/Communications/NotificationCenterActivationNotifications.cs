using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Communication.NotificationCenter;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core.Db;

namespace EM.Tests.UI.Admin.Communications
{
    [Category(TestCategory.TdaOnly)]
    class NotificationCenterActivationNotifications : BaseTdaDiabloTest
    {
        private string notificationType = "On-boarding Introduction Notification";
        private string notificationTemplate = "TdaOnBoardingIntro";

        [SetUp]
        public void SetUp()
        {
            Assert.That(Db.FeatureRepository.IsFeatureEnabled(TestData.Feature.OnBoarding, CompanyId).Enabled, Is.True, "OnBoarding feature is disabled for the company " + CompanyName);
        }

        /// <summary>
        /// 1. Create a new participant, who is pre-qualified for getting onboarding notifications, using API
        /// 2. Go to the UI and make sure the participant appears on ActivationNotifications page 
        /// </summary>     

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.PSUM)] //Attention: Hidden Performance Cycle for Performance ... Multiplier awards
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.CPSUB)] //Performance Cycle is needed
        [TestCase(AwardType.PSSB)] //Performance Cycle is needed
        [TestCase(AwardType.PSUB)] //Performance Cycle is needed

        //[TestCase(AwardType.NQSO)] //For runs from time to time
        //[TestCase(AwardType.SSAR)] //For runs from time to time
        //[TestCase(AwardType.CSAR)] //For runs from time to time
        //[TestCase(AwardType.PNQ)] //For runs from time to time
        //[TestCase(AwardType.RSU)] //For runs from time to time
        //[TestCase(AwardType.RSP)] //For runs from time to time
        //[TestCase(AwardType.CRSU)] //For runs from time to time
        //[TestCase(AwardType.CPSUM)] //For runs from time to time
        //[TestCase(AwardType.PSSM)] //For runs from time to time
        [Priority(2)]
        public void EquityHolderQualificationTest_TC40773(AwardType awardType)
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            var name = equityHolder.DisplayName.Trim();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Prepare an outstanding shares 
            OutstandingShare(awardType, equityHolder.Id);
            //Go to the UI
            var activationNotifications = ActivationNotifications.Reload();
            activationNotifications.ShowListQualifiedParticipants(notificationType, notificationTemplate);
            ActivationNotifications.Grid.FilterReset(ActivationNotifications.Column.Name, name);
            var names = activationNotifications.Grid.GetColumn(ActivationNotifications.Column.Name);

            Assert.That(names.Count, Is.EqualTo(1));
            Assert.That(names, Is.All.EqualTo(name).IgnoreCase);
        }

        [Test]
        [Ignore("Ignore this test because the ESPP is disabled for onboarding")]
        public void EquityHolderEsppQualificationTest_TC40773()
        {
            //Prepare new data
            // Create Security (SOA)
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create EquityHolder (SOA)
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            var name = equityHolder.DisplayName.Trim();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create ESPPPlan (ESPP Plan Admin)
            var plan = EsppFactory.CreateEsppPlan(security.Id, GetNextName());
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            // Create OfferingPeriod (ESPP Plan Admin)
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);
            var purchasePeriod = EsppTestTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).First();

            // Create EnrollmentPeriod (ESPP Plan Admin)
            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            // Create Enrollment (ESPP Plan Admin)
            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            //go to the UI
            var activationNotifications = ActivationNotifications.Reload();
            activationNotifications.ShowListQualifiedParticipants(notificationType, notificationTemplate);
            ActivationNotifications.Grid.FilterReset(ActivationNotifications.Column.Name, name);
            var names = activationNotifications.Grid.GetColumn(ActivationNotifications.Column.Name);

            Assert.That(names.Count, Is.EqualTo(1));
            Assert.That(names, Is.All.EqualTo(name).IgnoreCase);
        }
        [Test]
        [Priority(2)]
        public void EquityHolderNotDisplayedWithoutOutstandingShareTest_TC40774()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            var name = equityHolder.DisplayName.Trim();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Go to the UI
            var activationNotifications = ActivationNotifications.Reload();
            activationNotifications.ShowListQualifiedParticipants(notificationType, notificationTemplate);
            ActivationNotifications.Grid.FilterReset(ActivationNotifications.Column.Name, name);
            var names = activationNotifications.Grid.GetColumn(ActivationNotifications.Column.Name);

            Assert.That(names.Count, Is.EqualTo(0));
        }

        [Test]
        [Priority(2)]
        public void EquityHolderNotDisplayedWithoutEmailAddressTest_TC40776()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.EmailAddress = null;
            var name = equityHolder.DisplayName.Trim();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Prepare am outstanding shares 
            OutstandingShare(AwardType.NQSO, equityHolder.Id);
            //go to the UI
            var activationNotifications = ActivationNotifications.Reload();
            activationNotifications.ShowListQualifiedParticipants(notificationType, notificationTemplate);
            ActivationNotifications.Grid.FilterReset(ActivationNotifications.Column.Name, name);
            var names = activationNotifications.Grid.GetColumn(ActivationNotifications.Column.Name);

            Assert.That(names.Count, Is.EqualTo(0));
        }

        [Test]
        [Priority(2)]
        public void EquityHolderNotDisplayedWithoutDobTest_TC40778()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.DateOfBirth = null;
            var name = equityHolder.DisplayName.Trim();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Prepare am outstanding shares 
            OutstandingShare(AwardType.NQSO, equityHolder.Id);
            //go to the UI
            var activationNotifications = ActivationNotifications.Reload();
            activationNotifications.ShowListQualifiedParticipants(notificationType, notificationTemplate);
            ActivationNotifications.Grid.FilterReset(ActivationNotifications.Column.Name, name);
            var names = activationNotifications.Grid.GetColumn(ActivationNotifications.Column.Name);

            Assert.That(names.Count, Is.EqualTo(0));
        }

        [Test]
        [Priority(2)]
        public void EquityHolderNotDisplayedWithoutAddress1Test_TC40779()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.ResidentialAddress.AddressLine1 = null;
            var name = equityHolder.DisplayName.Trim();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Prepare an outstanding shares 
            OutstandingShare(AwardType.NQSO, equityHolder.Id);
            //go to the UI
            var activationNotifications = ActivationNotifications.Reload();
            activationNotifications.ShowListQualifiedParticipants(notificationType, notificationTemplate);
            ActivationNotifications.Grid.FilterReset(ActivationNotifications.Column.Name, name);
            var names = activationNotifications.Grid.GetColumn(ActivationNotifications.Column.Name);

            Assert.That(names.Count, Is.EqualTo(0));
        }

        [Test]
        [Priority(2)]
        public void EquityHolderNotDisplayedWithoutZipCodeTest_TC40780()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.ResidentialAddress.PostalCode = null;
            var name = equityHolder.DisplayName.Trim();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Prepare an outstanding shares 
            OutstandingShare(AwardType.NQSO, equityHolder.Id);
            //go to the UI
            var activationNotifications = ActivationNotifications.Reload();
            activationNotifications.ShowListQualifiedParticipants(notificationType, notificationTemplate);
            ActivationNotifications.Grid.FilterReset(ActivationNotifications.Column.Name, name);
            var names = activationNotifications.Grid.GetColumn(ActivationNotifications.Column.Name);

            Assert.That(names.Count, Is.EqualTo(0));
        }

        [Test]
        [Priority(2)]
        public void EquityHolderNotDisplayedWithoutCountyResidenceTest_TC40781()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.ResidentialAddress.Country = null;
            var name = equityHolder.DisplayName.Trim();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Prepare an outstanding shares 
            OutstandingShare(AwardType.NQSO, equityHolder.Id);
            //go to the UI
            var activationNotifications = ActivationNotifications.Reload();
            activationNotifications.ShowListQualifiedParticipants(notificationType, notificationTemplate);
            ActivationNotifications.Grid.FilterReset(ActivationNotifications.Column.Name, name);
            var names = activationNotifications.Grid.GetColumn(ActivationNotifications.Column.Name);

            Assert.That(names.Count, Is.EqualTo(0));
        }

        [Test]
        [Priority(2)]
        public void EquityHolderNotDisplayedWithAccountNumberTest_TC40781()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            var name = equityHolder.DisplayName.Trim();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Add an account number to te participant
            string brokerId = "101845";
            string lastModUserId = "3821265";
            string accountNumber = "AccountN" + StaticRandom.GetDigits(5);
            Db.AddAccountNumber(brokerId, equityHolder.Id, "Y", lastModUserId, accountNumber);
            //Prepare an outstanding shares 
            OutstandingShare(AwardType.NQSO, equityHolder.Id);
            //go to the UI
            var activationNotifications = ActivationNotifications.Reload();
            activationNotifications.ShowListQualifiedParticipants(notificationType, notificationTemplate);
            ActivationNotifications.Grid.FilterReset(ActivationNotifications.Column.Name, name);
            var names = activationNotifications.Grid.GetColumn(ActivationNotifications.Column.Name);

            Assert.That(names.Count, Is.EqualTo(0));
        }

        [Test]
        [Priority(2)]
        public void ActivationNotificationListFilterByEmail_TC46577()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Prepare an outstanding shares 
            OutstandingShare(AwardType.ISO, equityHolder.Id);
            //Go to the UI
            var activationNotifications = ActivationNotifications.Reload();
            activationNotifications.ShowListQualifiedParticipants(notificationType, notificationTemplate);
            ActivationNotifications.Grid.FilterReset(ActivationNotifications.Column.EmailAddress, equityHolder.EmailAddress);
            var columnValue = activationNotifications.Grid.GetColumn(ActivationNotifications.Column.EmailAddress);

            Assert.That(columnValue.Count, Is.EqualTo(1));
            Assert.That(columnValue, Is.All.EqualTo(equityHolder.EmailAddress.Trim()).IgnoreCase);
        }

        [Test]
        [Priority(2)]
        public void ActivationNotificationListFilterByDob_TC46577()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            var dateOfBirth = string.Format("{0:M/d/yyyy}", equityHolder.DateOfBirth);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Prepare an outstanding shares 
            OutstandingShare(AwardType.ISO, equityHolder.Id);
            //Go to the UI
            var activationNotifications = ActivationNotifications.Reload();
            activationNotifications.ShowListQualifiedParticipants(notificationType, notificationTemplate);

            ActivationNotifications.Grid.CustomizeColumns().MakeColumnsSelected(ActivationNotifications.Column.Dob).Ok();
            ActivationNotifications.Grid.FilterReset(ActivationNotifications.Column.Dob, dateOfBirth);
            ActivationNotifications.Grid.ScrollToColumn(ActivationNotifications.Column.Dob);
            var columnValue = activationNotifications.Grid.GetColumn(ActivationNotifications.Column.Dob);

            Assert.That(columnValue.Count, Is.GreaterThan(0));
            Assert.That(columnValue, Is.All.EqualTo(dateOfBirth));
        }

        [Test]
        [Priority(2)]
        public void ActivationNotificationListFilterByAddr1_TC46577()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            var addresLine1 = equityHolder.ResidentialAddress.AddressLine1;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Prepare an outstanding shares 
            OutstandingShare(AwardType.ISO, equityHolder.Id);
            //Go to the UI
            var activationNotifications = ActivationNotifications.Reload();
            activationNotifications.ShowListQualifiedParticipants(notificationType, notificationTemplate);

            ActivationNotifications.Grid.CustomizeColumns().MakeColumnsSelected(ActivationNotifications.Column.Address1).Ok();
            ActivationNotifications.Grid.FilterReset(ActivationNotifications.Column.Address1, addresLine1);
            ActivationNotifications.Grid.ScrollToColumn(ActivationNotifications.Column.Address1);
            var columnValue = activationNotifications.Grid.GetColumn(ActivationNotifications.Column.Address1);

            Assert.That(columnValue.Count, Is.GreaterThan(0));
            Assert.That(columnValue, Is.All.EqualTo(addresLine1));
        }


        [Test]
        [Priority(2)]
        public void ActivationNotificationListFilterByZip_TC46577()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            var zipCode = equityHolder.ResidentialAddress.PostalCode;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Prepare an outstanding shares 
            OutstandingShare(AwardType.ISO, equityHolder.Id);
            //Go to the UI
            var activationNotifications = ActivationNotifications.Reload();
            activationNotifications.ShowListQualifiedParticipants(notificationType, notificationTemplate);

            ActivationNotifications.Grid.CustomizeColumns().MakeColumnsSelected(ActivationNotifications.Column.ZipCode).Ok();
            ActivationNotifications.Grid.FilterReset(ActivationNotifications.Column.ZipCode, zipCode);
            ActivationNotifications.Grid.ScrollToColumn(ActivationNotifications.Column.ZipCode);
            var columnValue = activationNotifications.Grid.GetColumn(ActivationNotifications.Column.ZipCode);

            Assert.That(columnValue.Count, Is.GreaterThan(0));
            Assert.That(columnValue, Is.All.EqualTo(zipCode));
        }

    }
}
