using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.Baml.RetrieveMerrillInfoReference;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;
using NUnit.Framework;

namespace EM.Tests.Baml.WcfTests
{
    public class BamlWcfMisc : BaseBamlWcfTest
    {
        private const string ActiveOfferingPeriodNumber = "OFR201907"; // TODO: Change it to OFR202001 in Jan 2020
        private ESPPOfferingPeriod activeOfferingPeriod;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var offeringPeriods = EsppApiClient.GetOfferingPeriodsByPlan(PrimaryEsppPlan.Id);
            var activeOfferingPeriodId = offeringPeriods.Single(x => x.OfferingPeriodNumber == ActiveOfferingPeriodNumber).Id;
            activeOfferingPeriod = EsppApiClient.GetOfferingPeriod(activeOfferingPeriodId);
        }

        [Test]
        public void ResumeSuspendedEnrollment()
        {
            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Retrieve an enrollment period
            var enrollmentPeriod = EsppApiClient.GetEnrollmentPeriodsByOfferingPeriod(activeOfferingPeriod.Id).First();

            // Make the participant eligible for enrollment
            var eligibility = EsppFactory.CreateEligibility(equityHolder, activeOfferingPeriod.Id, enrollmentPeriod.Id, enrollmentPeriod.EnrollmentNumber);
            EsppTestTemporaryEntities.CreateEligibility(eligibility);

            // Enroll the participant
            var enrollment = EsppFactory.CreateEnrollment(activeOfferingPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(activeOfferingPeriod.Id, enrollment);

            // Retrieve the suspension option presented to the participant
            string RequestId = StaticRandom.GetString();
            int ErrorCode;
            string ErrorDescription;
            string SuspendChoice;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            bamlClient.SuspendResumeEnrolmentDetails(
                NumericPortion(ActiveOfferingPeriodNumber),
                Channel,
                ClientCompanyId,
                equityHolder.EquityHolderCode,
                ref RequestId,
                out ErrorCode,
                out ErrorDescription,
                out SuspendChoice,
                out SystemError,
                out TimeEnd,
                out TimeStart);

            // The participant should be allowed to suspend enrollment
            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SuspendChoice, Is.EqualTo("Suspend"));

            // Suspend the enrollment
            string RequestType = "Suspend";
            int TransactionID;
            bamlClient.SuspendResumeEnrolment(
                NumericPortion(ActiveOfferingPeriodNumber),
                Channel,
                ClientCompanyId,
                equityHolder.EquityHolderCode,
                ref RequestId,
                RequestType,
                out ErrorCode,
                out ErrorDescription,
                out SystemError,
                out TimeEnd,
                out TimeStart,
                out TransactionID);

            // Check that the call is successful
            Assert.That(ErrorCode, Is.Zero, ErrorDescription);

            // Retrieve the suspension option presented to the participant
            bamlClient.SuspendResumeEnrolmentDetails(
                NumericPortion(ActiveOfferingPeriodNumber),
                Channel,
                ClientCompanyId,
                equityHolder.EquityHolderCode,
                ref RequestId,
                out ErrorCode,
                out ErrorDescription,
                out SuspendChoice,
                out SystemError,
                out TimeEnd,
                out TimeStart);

            // Since the enrollment period is over, neither "Suspend" nor "Resume" should be available
            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SuspendChoice, Is.EqualTo("None"));
        }
    }
}
