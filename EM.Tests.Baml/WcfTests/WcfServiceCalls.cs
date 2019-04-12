using System;
using System.Linq;
using System.ServiceModel;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.Baml.RetrieveMerrillInfoReference;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.Baml.WcfTests
{
    public class WcfServiceCalls : BaseWebDriverTest
    {
        const int COMPANYID = 664690;
        const string Channel = "Web";
        const string PlanName = "Primary ESPP Plan";
        const string PastOfferingPeriodNumber = "OFR201801";
        const string ActiveOfferingPeriodNumber = "OFR201901"; // TODO: Change it to OFR201907 in Jul 2019
        const string participantEnrolledInPastOfferingPeriod = "Abantes";

        string ClientCompanyId;
        string ClientPlanID;
        ESPPOfferingPeriod pastOfferingPeriod;
        ESPPOfferingPeriod activeOfferingPeriod;

        RetrieveMerrillInfoClient bamlClient;

        public WcfServiceCalls() : base(COMPANYID)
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

            var planId = EsppApiClient.GetEsppPlanList().Single(x => x.PlanName == PlanName).Id;
            var plan = EsppApiClient.GetEsppPlan(planId);
            ClientPlanID = plan.ClientPlanID;

            var offeringPeriods = EsppApiClient.GetOfferingPeriodsByPlan(planId);
            var pastOfferingPeriodId = offeringPeriods.Single(x => x.OfferingPeriodNumber == PastOfferingPeriodNumber).Id;
            pastOfferingPeriod = EsppApiClient.GetOfferingPeriod(pastOfferingPeriodId);
            var activeOfferingPeriodId = offeringPeriods.Single(x => x.OfferingPeriodNumber == ActiveOfferingPeriodNumber).Id;
            activeOfferingPeriod = EsppApiClient.GetOfferingPeriod(activeOfferingPeriodId);
        }

        [SetUp]
        public void SetUp()
        {
        }

        [Test]
        public void AwardConfirmation()
        {
            var equityHolderCode = CreateTemporaryEnrolledParticipant();

            string RequestId = StaticRandom.GetString();
            string ElectionOption = "Money";
            decimal ElectionValue = 200;
            bool LumpSumPayment = false;
            string AwardCurrencyCode;
            int AwardCurrencyPrecision;
            int AwardID1;
            decimal ElectionPercentage;
            decimal ElectionShares;
            int ErrorCode;
            string ErrorDescription;
            bool LumpSumElection;
            int SharesPrecision;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int TransactionID;
            decimal result = bamlClient.AwardConfirmation(
                        NumericPortion(ActiveOfferingPeriodNumber),
                        Channel,
                        ClientCompanyId,
                        ref ElectionOption,
                        ElectionValue,
                        LumpSumPayment,
                        equityHolderCode,
                        ref RequestId,
                        out AwardCurrencyCode,
                        out AwardCurrencyPrecision,
                        out AwardID1,
                        out ElectionPercentage,
                        out ElectionShares,
                        out ErrorCode,
                        out ErrorDescription,
                        out LumpSumElection,
                        out SharesPrecision,
                        out SystemError,
                        out TimeEnd,
                        out TimeStart,
                        out TransactionID);

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(AwardCurrencyCode, Is.EqualTo("USD"));
            Assert.That(AwardID1, Is.EqualTo(NumericPortion(ActiveOfferingPeriodNumber)));
        }

        [Test]
        public void AwardEstimation()
        {
            var equityHolderCode = CreateTemporaryEnrolledParticipant();

            string RequestId = StaticRandom.GetString();
            string ElectionOption = "Money";
            decimal ElectionValue = 200;
            bool LumpSumPayment = false;
            string AwardCurrencyCode;
            int AwardCurrencyPrecision;
            int AwardID1;
            decimal ElectionPercentage;
            decimal ElectionShares;
            int ErrorCode;
            string ErrorDescription;
            bool LumpSumElection;
            int SharesPrecision;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            decimal result = bamlClient.AwardEstimation(
                        NumericPortion(ActiveOfferingPeriodNumber),
                        Channel,
                        ClientCompanyId,
                        ref ElectionOption,
                        ElectionValue,
                        LumpSumPayment,
                        equityHolderCode,
                        ref RequestId,
                        out AwardCurrencyCode,
                        out AwardCurrencyPrecision,
                        out AwardID1,
                        out ElectionPercentage,
                        out ElectionShares,
                        out ErrorCode,
                        out ErrorDescription,
                        out LumpSumElection,
                        out SharesPrecision,
                        out SystemError,
                        out TimeEnd,
                        out TimeStart);

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(AwardCurrencyCode, Is.EqualTo("USD"));
            Assert.That(AwardID1, Is.EqualTo(NumericPortion(ActiveOfferingPeriodNumber)));
        }

        [Test]
        public void AwardInstruction()
        {
            string RequestId = StaticRandom.GetString();
            bool AllowPercentageElection;
            decimal AmountInLocalCurrency;
            decimal AnnualSalary;
            string AwardCurrencyCode;
            int AwardCurrencyPrecision;
            DateTime AwardDate;
            int AwardID1;
            decimal AwardPrice;
            string Description;
            string ElectionOption;
            decimal ElectionPercentage;
            decimal ElectionShares;
            DateTime EnrolmentEndDate;
            int ErrorCode;
            string ErrorDescription;
            string LumpSumChoice;
            string LumpSumElection;
            decimal MaxAmount;
            decimal MaxPercentage;
            decimal MaxShares;
            decimal MinAmount;
            decimal MinPercentage;
            decimal MinShares;
            decimal MultipleAmount;
            decimal MultiplePercent;
            decimal MultipleShares;
            int SharesPrecision;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            bool result = bamlClient.AwardInstruction(
                        NumericPortion(PastOfferingPeriodNumber),
                        Channel,
                        ClientCompanyId,
                        participantEnrolledInPastOfferingPeriod,
                        ref RequestId,
                        out AllowPercentageElection,
                        out AmountInLocalCurrency,
                        out AnnualSalary,
                        out AwardCurrencyCode,
                        out AwardCurrencyPrecision,
                        out AwardDate,
                        out AwardID1,
                        out AwardPrice,
                        out Description,
                        out ElectionOption,
                        out ElectionPercentage,
                        out ElectionShares,
                        out EnrolmentEndDate,
                        out ErrorCode,
                        out ErrorDescription,
                        out LumpSumChoice,
                        out LumpSumElection,
                        out MaxAmount,
                        out MaxPercentage,
                        out MaxShares,
                        out MinAmount,
                        out MinPercentage,
                        out MinShares,
                        out MultipleAmount,
                        out MultiplePercent,
                        out MultipleShares,
                        out SharesPrecision,
                        out SystemError,
                        out TimeEnd,
                        out TimeStart);

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(AwardCurrencyCode, Is.EqualTo("USD"));
            Assert.That(AwardID1, Is.EqualTo(NumericPortion(PastOfferingPeriodNumber)));
        }

        [Test]
        public void CancelEnrolment()
        {
            var equityHolderCode = CreateTemporaryEnrolledParticipant();

            string RequestId = StaticRandom.GetString();
            string CancelationChoice = "Refund";
            string CancelChoice;
            int ErrorCode;
            string ErrorDescription;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int TransactionID;
            int result = bamlClient.CancelEnrolment(
                NumericPortion(ActiveOfferingPeriodNumber),
                CancelationChoice,
                Channel,
                ClientCompanyId,
                equityHolderCode,
                ref RequestId,
                out CancelChoice,
                out ErrorCode,
                out ErrorDescription,
                out SystemError,
                out TimeEnd,
                out TimeStart,
                out TransactionID);

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(CancelChoice, Is.EqualTo(CancelationChoice));
        }

        [Test]
        public void CancelEnrolmentDetails()
        {
            var equityHolderCode = CreateTemporaryEnrolledParticipant();

            string RequestId = StaticRandom.GetString();
            string CancelChoice;
            int ErrorCode;
            string ErrorDescription;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.CancelEnrolmentDetails(
                NumericPortion(ActiveOfferingPeriodNumber),
                Channel,
                ClientCompanyId,
                equityHolderCode,
                ref RequestId,
                out CancelChoice,
                out ErrorCode,
                out ErrorDescription,
                out SystemError,
                out TimeEnd,
                out TimeStart);

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(CancelChoice, Is.EqualTo("Refund"));
        }

        [Test]
        public void GetClassCodeInfo()
        {
            string RequestId = StaticRandom.GetString();
            int ErrorCode;
            string ErrorDescription;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            ClassItem[] result = bamlClient.GetClassCodeInfo(
                Channel,
                ClientCompanyId,
                participantEnrolledInPastOfferingPeriod,
                ref RequestId,
                out ErrorCode,
                out ErrorDescription,
                out SystemError,
                out TimeEnd,
                out TimeStart);

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(result, Has.Some.Matches<ClassItem>(c => c.ClassDescription == PlanName));
        }

        [Test]
        public void GetHolderAccount()
        {
            string RequestId = StaticRandom.GetString();
            int ErrorCode;
            string ErrorDescription;
            string SOLTRNInd;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            Award[] result = bamlClient.GetHolderAccount(
                Channel,
                ClientCompanyId,
                participantEnrolledInPastOfferingPeriod,
                ref RequestId,
                out ErrorCode,
                out ErrorDescription,
                out SOLTRNInd,
                out SystemError,
                out TimeEnd,
                out TimeStart);

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(result, Has.Some.Matches<Award>(a => a.AwardID == NumericPortion(PastOfferingPeriodNumber)));
        }

        [Test]
        public void GetOfferingsDetails()
        {
            string RequestId = StaticRandom.GetString();
            string ErrorDescription;
            OfferingsAward[] OfferingsAwards;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.GetOfferingsDetails(
               Channel,
               ClientCompanyId,
               participantEnrolledInPastOfferingPeriod,
               ref RequestId,
               out ErrorDescription,
               out OfferingsAwards,
               out SystemError,
               out TimeEnd,
               out TimeStart);

            Assert.That(result, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(OfferingsAwards, Has.Some.Matches<OfferingsAward>(a => a.LocalCurrencyCode == "USD"));
        }

        [Test]
        public void GetPurchaseActivity()
        {
            string RequestId = StaticRandom.GetString();
            DateTime DateFrom = new DateTime(2010, 1, 1);
            DateTime DateTo = new DateTime(2020, 1, 1);
            int LastItem = 0;
            int MaxNoOfItems = 25;
            string TransactionType = "A"; // "A" means All
            string ErrorDescription;
            string MoreItems;
            PurchaseActivityAward[] PurchaseActivityAwards;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.GetPurchaseActivity(
                       Channel,
                       ClientPlanID,
                       ClientCompanyId,
                       DateFrom,
                       DateTo,
                       LastItem,
                       MaxNoOfItems,
                       participantEnrolledInPastOfferingPeriod,
                       ref RequestId,
                       TransactionType,
                       out ErrorDescription,
                       out MoreItems,
                       out PurchaseActivityAwards,
                       out SystemError,
                       out TimeEnd,
                       out TimeStart);

            Assert.That(result, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(PurchaseActivityAwards, Is.Not.Empty);
            Assert.That(PurchaseActivityAwards.Select(a => a.ClassCode).ToList(), Has.All.EqualTo(ClientPlanID));
            Assert.That(PurchaseActivityAwards.Select(a => a.Currency), Has.All.EqualTo("USD"));
            Assert.That(PurchaseActivityAwards.Select(a => a.TransactionType), Has.All.EqualTo("Purchase"));
        }

        [Test]
        public void RetrieveSolicitationDetails()
        {
            string RequestId = StaticRandom.GetString();
            string ErrorDescription;
            Lot[] Lots;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.RetrieveSolicitationDetails(
               Channel,
               ClientCompanyId,
               participantEnrolledInPastOfferingPeriod,
               ref RequestId,
               out ErrorDescription,
               out Lots,
               out SystemError,
               out TimeEnd,
               out TimeStart);

            Assert.That(result, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(Lots, Is.Not.Empty);
            Assert.That(Lots.Select(l => l.DisposedDate), Has.All.GreaterThanOrEqualTo(pastOfferingPeriod.BeginDate));
            Assert.That(Lots.Select(l => l.RegisterCode), Has.All.EqualTo("PQL"));
        }

        [Test]
        public void SuspendResumeEnrolment()
        {
            var equityHolderCode = CreateTemporaryEnrolledParticipant();

            string RequestId = StaticRandom.GetString();
            string RequestType = "Suspend";
            int ErrorCode;
            string ErrorDescription;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int TransactionID;
            int result = bamlClient.SuspendResumeEnrolment(
               NumericPortion(ActiveOfferingPeriodNumber),
               Channel,
               ClientCompanyId,
               equityHolderCode,
               ref RequestId,
               RequestType,
               out ErrorCode,
               out ErrorDescription,
               out SystemError,
               out TimeEnd,
               out TimeStart,
               out TransactionID);

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
        }

        [Test]
        public void SuspendResumeEnrolmentDetails()
        {
            string RequestId = StaticRandom.GetString();
            int ErrorCode;
            string ErrorDescription;
            string SuspendChoice;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.SuspendResumeEnrolmentDetails(
               NumericPortion(PastOfferingPeriodNumber),
               Channel,
               ClientCompanyId,
               participantEnrolledInPastOfferingPeriod,
               ref RequestId,
               out ErrorCode,
               out ErrorDescription,
               out SuspendChoice,
               out SystemError,
               out TimeEnd,
               out TimeStart);

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
        }

        [Test]
        public void TestMethod()
        {
            string requestId = StaticRandom.GetString();
            int errorCode = 0;
            string ErrorDescription;
            string RequestId1;
            string ResponseMessage;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.Test(
               Channel,
               errorCode,
               requestId,
               out ErrorDescription,
               out RequestId1,
               out ResponseMessage,
               out SystemError,
               out TimeEnd,
               out TimeStart);

            Assert.That(result, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(RequestId1, Is.EqualTo(requestId));
        }

        [Test]
        public void UpdateSolicitationDetails()
        {
            string RequestId = StaticRandom.GetString();
            string ActionCode = "CompleteStockLotList";
            UpdateLot[] Lots = new UpdateLot[] { };
            string ErrorDescription;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.UpdateSolicitationDetails(
               ActionCode,
               Channel,
               ClientCompanyId,
               Lots,
               participantEnrolledInPastOfferingPeriod,
               ref RequestId,
               out ErrorDescription,
               out SystemError,
               out TimeEnd,
               out TimeStart);

            Assert.That(result, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
        }

        private string CreateTemporaryEnrolledParticipant()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollmentPeriod = EsppApiClient.GetEnrollmentPeriodsByOfferingPeriod(activeOfferingPeriod.Id).First();

            var eligibility = EsppFactory.CreateEligibility(equityHolder, activeOfferingPeriod.Id, enrollmentPeriod.Id, enrollmentPeriod.EnrollmentNumber);
            EsppTestTemporaryEntities.CreateEligibility(eligibility);

            var enrollment = EsppFactory.CreateEnrollment(activeOfferingPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.AsOfDate = enrollmentPeriod.BeginDate;
            enrollment.ElectionType = ElectionContributionMethod.Dollar;
            enrollment.ElectionAmount = 100;
            enrollment.PayrollElections.Single().ElectionDate = enrollment.AsOfDate;
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(activeOfferingPeriod.Id, enrollment);

            return equityHolder.EquityHolderCode;
        }

        private int NumericPortion(string s) => int.Parse(string.Join("", s.Where(char.IsDigit)));
    }
}
