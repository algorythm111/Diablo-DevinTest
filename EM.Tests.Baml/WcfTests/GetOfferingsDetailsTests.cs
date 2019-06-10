using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.ESPP;
using EM.Tests.Baml.RetrieveMerrillInfoReference;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using NUnit.Framework;

namespace EM.Tests.Baml.WcfTests
{
    public class GetOfferingsDetailsTests : BaseBamlWcfTest
    {
        [Test]
        public void GetOfferingsDetailsWithEnrollmentPeriodUnderway_TC41875()
        {
            bool offeringIsAvailable = GetOfferingsDetailsDependingOnOfferingAndEnrollmentPeriodDates(
                DateTime.Today.AddMonths(2), DateTime.Today.AddMonths(5),
                DateTime.Today.AddMonths(-2), DateTime.Today.AddMonths(1),
                false);

            Assert.That(offeringIsAvailable, Is.True);
        }

        [Test]
        public void GetOfferingsDetailsWithPastEnrollmentAndOfferingPeriodUnderway_TC41875()
        {
            bool offeringIsAvailable = GetOfferingsDetailsDependingOnOfferingAndEnrollmentPeriodDates(
                DateTime.Today.AddMonths(-3), DateTime.Today.AddMonths(2),
                DateTime.Today.AddMonths(-3), DateTime.Today.AddMonths(-1),
                true);

            Assert.That(offeringIsAvailable, Is.True);
        }

        [Test]
        public void GetOfferingsDetailsWithoutEnrollmentAndOfferingPeriodUnderway_TC41875()
        {
            bool offeringIsAvailable = GetOfferingsDetailsDependingOnOfferingAndEnrollmentPeriodDates(
                DateTime.Today.AddMonths(-3), DateTime.Today.AddMonths(2),
                DateTime.Today.AddMonths(-3), DateTime.Today.AddMonths(-1),
                false);

            Assert.That(offeringIsAvailable, Is.False);
        }

        [Test]
        public void GetOfferingsDetailsWithOfferingAndEnrollmentPeriodUnderway_TC41875()
        {
            bool offeringIsAvailable = GetOfferingsDetailsDependingOnOfferingAndEnrollmentPeriodDates(
                DateTime.Today.AddMonths(-1), DateTime.Today.AddMonths(4),
                DateTime.Today.AddMonths(-1), DateTime.Today.AddMonths(1),
                false);

            Assert.That(offeringIsAvailable, Is.True);
        }

        [Test]
        public void GetOfferingsDetailsWithOfferingPeriodUnderwayAndEnrollmentPeriodInFuture_TC41875()
        {
            bool offeringIsAvailable = GetOfferingsDetailsDependingOnOfferingAndEnrollmentPeriodDates(
                DateTime.Today.AddMonths(-2), DateTime.Today.AddMonths(5),
                DateTime.Today.AddMonths(3), DateTime.Today.AddMonths(4),
                false);

            Assert.That(offeringIsAvailable, Is.True);
        }

        [Test]
        public void GetOfferingsDetailsWithOfferingAndEnrollmentPeriodInFuture_TC41875()
        {
            bool offeringIsAvailable = GetOfferingsDetailsDependingOnOfferingAndEnrollmentPeriodDates(
                DateTime.Today.AddMonths(2), DateTime.Today.AddMonths(5),
                DateTime.Today.AddMonths(3), DateTime.Today.AddMonths(4),
                false);

            Assert.That(offeringIsAvailable, Is.False);
        }

        [Test]
        public void GetOfferingsDetailsWithOfferingAndEnrollmentPeriodInPast_TC41875()
        {
            bool offeringIsAvailable = GetOfferingsDetailsDependingOnOfferingAndEnrollmentPeriodDates(
                DateTime.Today.AddMonths(-4), DateTime.Today.AddMonths(-1),
                DateTime.Today.AddMonths(-5), DateTime.Today.AddMonths(-3),
                false);

            Assert.That(offeringIsAvailable, Is.False);
        }

        [Test]
        public void GetOfferingsDetailsWithRollForward_TC41875()
        {
            var offeringPeriodNumber1 = StaticRandom.GetInt(100000, 1000000);
            var offeringPeriodNumber2 = StaticRandom.GetInt(100000, 1000000);

            var offerings = GetOfferingsDetailsDependingOnRollForwardSetting(
                DateTime.Today.AddMonths(-2), DateTime.Today.AddMonths(1), offeringPeriodNumber1,
                DateTime.Today.AddMonths(2), DateTime.Today.AddMonths(5), offeringPeriodNumber2,
                DateTime.Today.AddMonths(-1), DateTime.Today.AddMonths(3), true);

            //Assert.That(offerings.Select(a => a.AwardID), Does.Contain(offeringPeriodNumber1));
            //Assert.That(offerings.Select(a => a.AwardID), Does.Contain(offeringPeriodNumber2));
            Assert.That(offerings.Select(a => a.AwardID), Is.SupersetOf(new[] { offeringPeriodNumber1, offeringPeriodNumber2 }));
        }

        [Test]
        public void GetOfferingsDetailsWithDoNotRollForwardAndNeitherUnderway_TC41875()
        {
            var offeringPeriodNumber1 = StaticRandom.GetInt(100000, 1000000);
            var offeringPeriodNumber2 = StaticRandom.GetInt(100000, 1000000);

            var offerings = GetOfferingsDetailsDependingOnRollForwardSetting(
                DateTime.Today.AddMonths(-5), DateTime.Today.AddMonths(-2), offeringPeriodNumber1,
                DateTime.Today.AddMonths(2), DateTime.Today.AddMonths(5), offeringPeriodNumber2,
                DateTime.Today.AddMonths(2), DateTime.Today.AddMonths(5), false);

            Assert.That(offerings.Select(a => a.AwardID), Does.Contain(offeringPeriodNumber1));
            Assert.That(offerings.Select(a => a.AwardID), Does.Not.Contain(offeringPeriodNumber2));
        }

        [Test]
        public void GetOfferingsDetailsWithDoNotRollForwardAndFirstOfferingUnderway_TC41875()
        {
            var offeringPeriodNumber1 = StaticRandom.GetInt(100000, 1000000);
            var offeringPeriodNumber2 = StaticRandom.GetInt(100000, 1000000);

            var offerings = GetOfferingsDetailsDependingOnRollForwardSetting(
                DateTime.Today.AddMonths(-2), DateTime.Today.AddMonths(1), offeringPeriodNumber1,
                DateTime.Today.AddMonths(2), DateTime.Today.AddMonths(5), offeringPeriodNumber2,
                DateTime.Today.AddMonths(2), DateTime.Today.AddMonths(5), false);

            Assert.That(offerings.Select(a => a.AwardID), Does.Contain(offeringPeriodNumber1));
            Assert.That(offerings.Select(a => a.AwardID), Does.Not.Contain(offeringPeriodNumber2));
        }

        [Test]
        public void GetOfferingsDetailsWithDoNotRollForwardAndSecondOfferingUnderway_TC41875()
        {
            var offeringPeriodNumber1 = StaticRandom.GetInt(100000, 1000000);
            var offeringPeriodNumber2 = StaticRandom.GetInt(100000, 1000000);

            var offerings = GetOfferingsDetailsDependingOnRollForwardSetting(
                DateTime.Today.AddMonths(-5), DateTime.Today.AddMonths(-2), offeringPeriodNumber1,
                DateTime.Today.AddMonths(-1), DateTime.Today.AddMonths(3), offeringPeriodNumber2,
                DateTime.Today.AddMonths(-1), DateTime.Today.AddMonths(3), false);

            Assert.That(offerings.Select(a => a.AwardID), Does.Contain(offeringPeriodNumber1));
            Assert.That(offerings.Select(a => a.AwardID), Does.Contain(offeringPeriodNumber2));
        }

        [Test]
        public void GetOfferingsDetailsWithDoNotRollForwardAndSecondEnrollmentPeriodUnderway_TC41875()
        {
            var offeringPeriodNumber1 = StaticRandom.GetInt(100000, 1000000);
            var offeringPeriodNumber2 = StaticRandom.GetInt(100000, 1000000);

            var offerings = GetOfferingsDetailsDependingOnRollForwardSetting(
                DateTime.Today.AddMonths(-5), DateTime.Today.AddMonths(-2), offeringPeriodNumber1,
                DateTime.Today.AddMonths(2), DateTime.Today.AddMonths(4), offeringPeriodNumber2,
                DateTime.Today.AddMonths(-1), DateTime.Today.AddMonths(1), false);

            Assert.That(offerings.Select(a => a.AwardID), Does.Contain(offeringPeriodNumber1));
            Assert.That(offerings.Select(a => a.AwardID), Does.Contain(offeringPeriodNumber2));
        }

        private bool GetOfferingsDetailsDependingOnOfferingAndEnrollmentPeriodDates(DateTime offeringPeriodBeginDate, DateTime offeringPeriodEndDate, DateTime enrollmentPeriodBeginDate, DateTime enrollmentPeriodEndDate, bool enroll)
        {
            var offeringPeriodNumber = StaticRandom.GetInt(10000, 100000);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create OfferingPeriod
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(PrimaryEsppPlan, StaticRandom.GetLowercaseLatinLetters(6) + offeringPeriodNumber);
            offeringPeriod.BeginDate = offeringPeriodBeginDate;
            offeringPeriod.EndDate = offeringPeriodEndDate;
            offeringPeriod.UseCertentForEligibility = false;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            // Create EnrollmentPeriod
            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.BeginDate = enrollmentPeriodBeginDate;
            enrollmentPeriod.EndDate = enrollmentPeriodEndDate;
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            if (enroll)
            {
                // Enroll the participant
                var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
                enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);
            }

            string RequestId = StaticRandom.GetString();
            string ErrorDescription;
            OfferingsAward[] OfferingsAwards;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.GetOfferingsDetails(
               Channel,
               ClientCompanyId,
               equityHolder.EquityHolderCode,
               ref RequestId,
               out ErrorDescription,
               out OfferingsAwards,
               out SystemError,
               out TimeEnd,
               out TimeStart);

            Assert.That(SystemError, Is.False, ErrorDescription);

            return OfferingsAwards.Select(a => a.AwardID).Contains(offeringPeriodNumber);
        }

        private OfferingsAward[] GetOfferingsDetailsDependingOnRollForwardSetting(
            DateTime offeringPeriodBeginDate1, DateTime offeringPeriodEndDate1, int offeringPeriodNumber1,
            DateTime offeringPeriodBeginDate2, DateTime offeringPeriodEndDate2, int offeringPeriodNumber2,
            DateTime enrollmentPeriodBeginDate2, DateTime enrollmentPeriodEndDate2,
            bool rollForwardEnrollments)
        {
            var offeringPeriodNumber = StaticRandom.GetInt(10000, 100000);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a plan
            var plan = EsppFactory.CreateEsppPlan(SecurityId, GetNextName());
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            // Create Offering Period 1
            var offeringPeriod1 = EsppFactory.CreateOfferingPeriod(plan, StaticRandom.GetLowercaseLatinLetters(6) + offeringPeriodNumber1);
            offeringPeriod1.BeginDate = offeringPeriodBeginDate1;
            offeringPeriod1.EndDate = offeringPeriodEndDate1;
            offeringPeriod1.UseCertentForEligibility = false;
            offeringPeriod1.RollForwardEnrollments = rollForwardEnrollments ? "Y" : "N";
            offeringPeriod1.RollForwardOn = "E";
            offeringPeriod1.Id = EsppApiClient.CreateOfferingPeriod(offeringPeriod1).CreatedId();

            // Create Enrollment Period 1
            var enrollmentPeriod1 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod1, GetNextName());
            enrollmentPeriod1.BeginDate = offeringPeriodBeginDate1;
            enrollmentPeriod1.EndDate = offeringPeriodEndDate1;
            enrollmentPeriod1.Id = EsppApiClient.CreateEnrollmentPeriod(offeringPeriod1.Id, enrollmentPeriod1).CreatedId();

            // Create Offering Period 2
            var offeringPeriod2 = EsppFactory.CreateOfferingPeriod(plan, StaticRandom.GetLowercaseLatinLetters(6) + offeringPeriodNumber2);
            offeringPeriod2.BeginDate = offeringPeriodBeginDate2;
            offeringPeriod2.EndDate = offeringPeriodEndDate2;
            offeringPeriod2.UseCertentForEligibility = false;
            offeringPeriod2.Id = EsppApiClient.CreateOfferingPeriod(offeringPeriod2).CreatedId();

            // Create Enrollment Period 2
            var enrollmentPeriod2 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod2, GetNextName());
            enrollmentPeriod2.BeginDate = enrollmentPeriodBeginDate2;
            enrollmentPeriod2.EndDate = enrollmentPeriodEndDate2;
            enrollmentPeriod2.Id = EsppApiClient.CreateEnrollmentPeriod(offeringPeriod2.Id, enrollmentPeriod2).CreatedId();

            // Enroll the participant in the Offering Period 1
            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod1, enrollmentPeriod1.Id, equityHolder);
            enrollment.Id = EsppApiClient.CreateEnrollment(offeringPeriod1.Id, enrollment).CreatedId();

            // Process enrollment roll-forwarding
            Db.Database.Database.ExecuteSqlCommand("BEGIN pkg_espp_offeringperiods.sp_espp_rfenroll_epbegin; END;");

            // The roll-forwarded enrollment needs to be deleted before deleting the enrollment period
            //EsppTestTemporaryEntities.QueueDisposal(
            //    acl => acl.GetOfferingPeriodEnrollmentsList(offeringPeriod2.Id)
            //    .ForEach(enr => acl.DeleteEnrollment(offeringPeriod2.Id, int.Parse(enr.Id))));

            string RequestId = StaticRandom.GetString();
            string ErrorDescription;
            OfferingsAward[] OfferingsAwards;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.GetOfferingsDetails(
               Channel,
               ClientCompanyId,
               equityHolder.EquityHolderCode,
               ref RequestId,
               out ErrorDescription,
               out OfferingsAwards,
               out SystemError,
               out TimeEnd,
               out TimeStart);

            Assert.That(SystemError, Is.False, ErrorDescription);

            return OfferingsAwards;
        }
    }
}
