using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Communication.NotificationCenter;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;

namespace EM.Tests.UI.Admin.Communications
{

    [Category(TestCategory.TdaOnly)]
   
    class NotificationCenterActivationNotifications : BaseTdaDiabloTest
    {
        private int threeYearsVestingScheduleId = 121095;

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
            var awardDate = DateTime.Today.AddDays(-10);
            var notificationType = "On-boarding Introduction Notification";
            var notificationTemplate = "TdaOnBoardingIntro";
             
            //Prepare new data
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            var name = equityHolder.DisplayName.Trim();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Prepare the Plan
            var tempPlan = FixtureEntityBin.Plan.BusinessObject;
            ////Prepare the Vesting Schedule
            //var tempVestingSchedule = VestingTemplateFactory.CreateOneMonth(GetNextName());
            //tempVestingSchedule.Id = TestTemporaryEntities.CreateVestingTemplate(threeYearsVestingScheduleId);
            //Prepare Performance Cycle
            var tempPerformanceCycle = PerformanceCycleFactory.CreatePerformanceCycleOneMonth(tempPlan, GetNextName());
            tempPerformanceCycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(tempPerformanceCycle);
            //Prepare an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, tempPlan.Id, threeYearsVestingScheduleId, tempPerformanceCycle.Id,  awardDate);
            award.AwardNumber = GetNextName();
            TestTemporaryEntities.CreateAndGetAward(award, true); //1) Creates an award 2) Changes it's name 3) Activates the award
            //go to the UI
            var activationNotifications = ActivationNotifications.Reload();
            activationNotifications.SelectNotificationType(notificationType);
            activationNotifications.SelectNotificationTemplate(notificationTemplate);
            ActivationNotifications.Grid.FilterReset(ActivationNotifications.Column.Name, name);
            var names = activationNotifications.Grid.GetColumn(ActivationNotifications.Column.Name);

        Assert.That(names.Count, Is.EqualTo(1));
            Assert.That(names, Is.All.Contain(name).IgnoreCase);
        }

        [Test]
        [Ignore("Ignore this test because the ESPP is disabled for onboarding")]
        public void EquityHolderEsppQualificationTest_TC40773()
        {
            var awardDate = DateTime.Today.AddDays(-10);
            var notificationType = "On-boarding Introduction Notification";
            var notificationTemplate = "TdaOnBoardingIntro";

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
            activationNotifications.SelectNotificationType(notificationType);
            activationNotifications.SelectNotificationTemplate(notificationTemplate);
            ActivationNotifications.Grid.FilterReset(ActivationNotifications.Column.Name, name);
            var names = activationNotifications.Grid.GetColumn(ActivationNotifications.Column.Name);

            Assert.That(names.Count, Is.EqualTo(1));
            Assert.That(names, Is.All.Contain(name).IgnoreCase);
        }
        }
}
