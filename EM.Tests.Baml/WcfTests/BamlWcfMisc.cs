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
    public class BamlWcfMisc : BaseEmTest
    {
        private const int COMPANYID = 664690;
        private const string Channel = "Web";
        private const string ActiveOfferingPeriodNumber = "OFR201901";
        private const int ActiveOfferingPeriodId = 551642;

        string ClientCompanyId;
        ESPPOfferingPeriod activeOfferingPeriod;

        RetrieveMerrillInfoClient bamlClient;

        public BamlWcfMisc() : base(COMPANYID)
        {
            var binding = new WSHttpBinding(EnvironmentManager.Instance.TestingEnvironment.BindingConfiguration);
            var endpointAddress = new EndpointAddress(EnvironmentManager.Instance.TestingEnvironment.EndpointAddress);
            bamlClient = new RetrieveMerrillInfoClient(binding, endpointAddress);
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var company = ApiClient.GetCompany(CompanyId);
            ClientCompanyId = company.ClientCompanyId;

            activeOfferingPeriod = EsppApiClient.GetOfferingPeriod(ActiveOfferingPeriodId);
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

        [Test]
        public void GetHolderAccountWithTemporaryOfferingPeriod()
        {
            var offeringPeriodNumber = StaticRandom.GetInt(100, 1000);

            // Create Security
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create ESPPPlan
            var plan = EsppFactory.CreateEsppPlan(security.Id, GetNextName());
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            // Create OfferingPeriod
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.OfferingPeriodNumber = StaticRandom.GetLowercaseLatinLetters(6) + offeringPeriodNumber.ToString();
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            // Create EnrollmentPeriod
            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            // Create Enrollment
            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            string RequestId = StaticRandom.GetString();
            int ErrorCode;
            string ErrorDescription;
            string SOLTRNInd;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            Award[] awards = bamlClient.GetHolderAccount(
                Channel,
                ClientCompanyId,
                equityHolder.EquityHolderCode,
                ref RequestId,
                out ErrorCode,
                out ErrorDescription,
                out SOLTRNInd,
                out SystemError,
                out TimeEnd,
                out TimeStart);

            Assert.That(awards.Select(a => a.AwardID), Does.Contain(offeringPeriodNumber));
        }

        private int NumericPortion(string s) => int.Parse(string.Join("", s.Where(char.IsDigit)));
    }
}
