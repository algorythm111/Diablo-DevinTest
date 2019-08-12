using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.Tests.Baml.RetrieveMerrillInfoReference;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using NUnit.Framework;

namespace EM.Tests.Baml.WcfTests
{
    public class BamlWcfTemporaryEntities : BaseBamlWcfTest
    {
        private const int AwardNotFoundErrorCode = 1038;

        [Test]
        public void AwardConfirmation()
        {
            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create OfferingPeriod
            var offeringPeriod = CreateTemporaryActiveOfferingPeriod();

            EnrollEquityHolder(offeringPeriod, equityHolder);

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
                        NumericPortion(offeringPeriod.OfferingPeriodNumber),
                        Channel,
                        ClientCompanyId,
                        ref ElectionOption,
                        ElectionValue,
                        LumpSumPayment,
                        equityHolder.EquityHolderCode,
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

            if (ErrorCode == AwardNotFoundErrorCode)
                Assert.Inconclusive("Temporary offering period is inaccessible until cache is invalidated");

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(AwardCurrencyCode, Is.EqualTo("USD"));
            Assert.That(AwardID1, Is.EqualTo(NumericPortion(offeringPeriod.OfferingPeriodNumber)));
        }

        [Test]
        public void AwardEstimation()
        {
            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create OfferingPeriod
            var offeringPeriod = CreateTemporaryActiveOfferingPeriod();

            EnrollEquityHolder(offeringPeriod, equityHolder);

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
                        NumericPortion(offeringPeriod.OfferingPeriodNumber),
                        Channel,
                        ClientCompanyId,
                        ref ElectionOption,
                        ElectionValue,
                        LumpSumPayment,
                        equityHolder.EquityHolderCode,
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

            if (ErrorCode == AwardNotFoundErrorCode)
                Assert.Inconclusive("Temporary offering period is inaccessible until cache is invalidated");

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(AwardCurrencyCode, Is.EqualTo("USD"));
            Assert.That(AwardID1, Is.EqualTo(NumericPortion(offeringPeriod.OfferingPeriodNumber)));
        }

        [Test]
        public void AwardInstruction()
        {
            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create OfferingPeriod
            var offeringPeriod = CreateTemporaryPastOfferingPeriod();

            EnrollEquityHolder(offeringPeriod, equityHolder);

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
                        NumericPortion(offeringPeriod.OfferingPeriodNumber),
                        Channel,
                        ClientCompanyId,
                        equityHolder.EquityHolderCode,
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

            if (ErrorCode == AwardNotFoundErrorCode)
                Assert.Inconclusive("Temporary offering period is inaccessible until cache is invalidated");

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(AwardCurrencyCode, Is.EqualTo("USD"));
            Assert.That(AwardID1, Is.EqualTo(NumericPortion(offeringPeriod.OfferingPeriodNumber)));
        }

        [Test]
        public void CancelEnrolment()
        {
            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create OfferingPeriod
            var offeringPeriod = CreateTemporaryActiveOfferingPeriod();

            EnrollEquityHolder(offeringPeriod, equityHolder);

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
                NumericPortion(offeringPeriod.OfferingPeriodNumber),
                CancelationChoice,
                Channel,
                ClientCompanyId,
                equityHolder.EquityHolderCode,
                ref RequestId,
                out CancelChoice,
                out ErrorCode,
                out ErrorDescription,
                out SystemError,
                out TimeEnd,
                out TimeStart,
                out TransactionID);

            if (ErrorCode == AwardNotFoundErrorCode)
                Assert.Inconclusive("Temporary offering period is inaccessible until cache is invalidated");

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(CancelChoice, Is.EqualTo(CancelationChoice));
        }

        [Test]
        public void CancelEnrolmentDetails()
        {
            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create OfferingPeriod
            var offeringPeriod = CreateTemporaryActiveOfferingPeriod();

            EnrollEquityHolder(offeringPeriod, equityHolder);

            string RequestId = StaticRandom.GetString();
            string CancelChoice;
            int ErrorCode;
            string ErrorDescription;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.CancelEnrolmentDetails(
                NumericPortion(offeringPeriod.OfferingPeriodNumber),
                Channel,
                ClientCompanyId,
                equityHolder.EquityHolderCode,
                ref RequestId,
                out CancelChoice,
                out ErrorCode,
                out ErrorDescription,
                out SystemError,
                out TimeEnd,
                out TimeStart);

            if (ErrorCode == AwardNotFoundErrorCode)
                Assert.Inconclusive("Temporary offering period is inaccessible until cache is invalidated");

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(CancelChoice, Is.EqualTo("Refund"));
        }

        [Test]
        public void GetClassCodeInfo()
        {
            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create Plan
            var tempPlan = EsppFactory.CreateEsppPlan(SecurityId, GetNextName());
            tempPlan.Id = EsppTestTemporaryEntities.CreateEsppPlan(tempPlan);

            // Create OfferingPeriod
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(tempPlan, GetNextName());
            offeringPeriod.OfferingPeriodNumber = StaticRandom.GetLowercaseLatinLetters(6) + StaticRandom.GetInt(100000, 1000000);
            offeringPeriod.UseCertentForEligibility = false;
            offeringPeriod.OfferingPeriodUnits = "M";
            offeringPeriod.OfferingPeriodDuration = 6;
            offeringPeriod.PurchasePeriodDuration = 6;
            offeringPeriod.BeginDate = DateTime.SpecifyKind(DateTime.Today.AddMonths(-2), DateTimeKind.Unspecified);
            offeringPeriod.EndDate = offeringPeriod.BeginDate.Value.AddMonths(8);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            string RequestId = StaticRandom.GetString();
            int ErrorCode;
            string ErrorDescription;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            ClassItem[] result = bamlClient.GetClassCodeInfo(
                Channel,
                ClientCompanyId,
                equityHolder.EquityHolderCode,
                ref RequestId,
                out ErrorCode,
                out ErrorDescription,
                out SystemError,
                out TimeEnd,
                out TimeStart);

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
            Assert.That(result, Has.Some.Matches<ClassItem>(c => c.ClassDescription == tempPlan.PlanName));
        }

        [Test]
        public void GetHolderAccount()
        {
            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create OfferingPeriod
            var offeringPeriod = CreateTemporaryActiveOfferingPeriod();

            EnrollEquityHolder(offeringPeriod, equityHolder);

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

            Assert.That(SystemError, Is.False, ErrorDescription);
            Assert.That(awards, Is.Not.Null, "awards");
            Assert.That(awards.Select(a => a.AwardID), Does.Contain(NumericPortion(offeringPeriod.OfferingPeriodNumber)));
        }

        [Test]
        public void GetOfferingsDetails()
        {
            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create OfferingPeriod
            var offeringPeriod = CreateTemporaryActiveOfferingPeriod();

            EnrollEquityHolder(offeringPeriod, equityHolder);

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
            Assert.That(OfferingsAwards.Select(a => a.AwardID), Does.Contain(NumericPortion(offeringPeriod.OfferingPeriodNumber)));
        }

        [Test]
        public void GetPurchaseActivity()
        {
            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create OfferingPeriod
            var offeringPeriod = CreateTemporaryPastOfferingPeriod();

            EnrollEquityHolder(offeringPeriod, equityHolder);

            // Create Contribution
            var purchasePeriod = EsppTestTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).First();
            var contribution = EsppFactory.CreateContribution(purchasePeriod.Id, equityHolder, purchasePeriod.BeginDate.Value);
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, contribution);

            // Process Purchase
            var purchase = EsppTestTemporaryEntities.CreatePurchase(PrimaryEsppPlan.Id, offeringPeriod.Id, purchasePeriod.Id, purchasePeriod.PurchaseDate.Value, 5, false).Single();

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
                       PrimaryEsppPlan.ClientPlanID,
                       ClientCompanyId,
                       DateFrom,
                       DateTo,
                       LastItem,
                       MaxNoOfItems,
                       equityHolder.EquityHolderCode,
                       ref RequestId,
                       TransactionType,
                       out ErrorDescription,
                       out MoreItems,
                       out PurchaseActivityAwards,
                       out SystemError,
                       out TimeEnd,
                       out TimeStart);

            Assert.That(result, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False, ErrorDescription);
            Assert.That(PurchaseActivityAwards, Has.One.Items);
            Assert.That(PurchaseActivityAwards.Single().ClassCode, Is.EqualTo(PrimaryEsppPlan.ClientPlanID));
            Assert.That(PurchaseActivityAwards.Single().TransactionType, Is.EqualTo("Purchase"));
            Assert.That(PurchaseActivityAwards.Single().SharePrice, Is.EqualTo(purchase.PurchasePrice));
            Assert.That(PurchaseActivityAwards.Single().Amount, Is.EqualTo(contribution.Amount));
            Assert.That(PurchaseActivityAwards.Single().ActivityStatus, Is.EqualTo("Complete"));
            Assert.That(PurchaseActivityAwards.Single().Date, Is.EqualTo(purchase.PurchaseDate));
        }

        [Test]
        public void RetrieveSolicitationDetails()
        {
            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create OfferingPeriod
            var offeringPeriod = CreateTemporaryPastOfferingPeriod();

            EnrollEquityHolder(offeringPeriod, equityHolder);

            // Create Contribution
            var purchasePeriod = EsppTestTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).First();
            var contribution = EsppFactory.CreateContribution(purchasePeriod.Id, equityHolder, purchasePeriod.BeginDate.Value);
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, contribution);

            // Process Purchase
            var purchase = EsppTestTemporaryEntities.CreatePurchase(PrimaryEsppPlan.Id, offeringPeriod.Id, purchasePeriod.Id, purchasePeriod.PurchaseDate.Value, 5, false).Single();

            // Create Disposition
            var disposition = EsppFactory.CreateDisposition(equityHolder, 8, 15);
            disposition.Id = EsppTestTemporaryEntities.CreateEsppDisposition(disposition);

            string RequestId = StaticRandom.GetString();
            string ErrorDescription;
            Lot[] Lots;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.RetrieveSolicitationDetails(
               Channel,
               ClientCompanyId,
               equityHolder.EquityHolderCode,
               ref RequestId,
               out ErrorDescription,
               out Lots,
               out SystemError,
               out TimeEnd,
               out TimeStart);

            Assert.That(result, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False, ErrorDescription);
            Assert.That(Lots, Is.Not.Empty);
            Assert.That(Lots.Single().DisposedDate, Is.EqualTo(disposition.DispositionDate));
            Assert.That(Lots.Single().Units, Is.EqualTo(purchase.TransactionShares));
        }

        [Test]
        public void SuspendResumeEnrolment()
        {
            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create OfferingPeriod
            var offeringPeriod = CreateTemporaryActiveOfferingPeriod();

            EnrollEquityHolder(offeringPeriod, equityHolder);

            string RequestId = StaticRandom.GetString();
            string RequestType = "Suspend";
            int ErrorCode;
            string ErrorDescription;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int TransactionID;
            int result = bamlClient.SuspendResumeEnrolment(
               NumericPortion(offeringPeriod.OfferingPeriodNumber),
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

            if (ErrorCode == AwardNotFoundErrorCode)
                Assert.Inconclusive("Temporary offering period is inaccessible until cache is invalidated");

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
        }

        [Test]
        public void SuspendResumeEnrolmentDetails()
        {
            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create OfferingPeriod
            var offeringPeriod = CreateTemporaryPastOfferingPeriod();

            EnrollEquityHolder(offeringPeriod, equityHolder);

            string RequestId = StaticRandom.GetString();
            int ErrorCode;
            string ErrorDescription;
            string SuspendChoice;
            bool SystemError;
            DateTime TimeEnd;
            DateTime TimeStart;
            int result = bamlClient.SuspendResumeEnrolmentDetails(
               NumericPortion(offeringPeriod.OfferingPeriodNumber),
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

            if (ErrorCode == AwardNotFoundErrorCode)
                Assert.Inconclusive("Temporary offering period is inaccessible until cache is invalidated");

            Assert.That(ErrorCode, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
        }

        [Test]
        public void UpdateSolicitationDetails()
        {
            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create OfferingPeriod
            var offeringPeriod = CreateTemporaryPastOfferingPeriod();

            EnrollEquityHolder(offeringPeriod, equityHolder);

            // Create Contribution
            var purchasePeriod = EsppTestTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).First();
            var contribution = EsppFactory.CreateContribution(purchasePeriod.Id, equityHolder, purchasePeriod.BeginDate.Value);
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, contribution);

            // Process Purchase
            var purchase = EsppTestTemporaryEntities.CreatePurchase(PrimaryEsppPlan.Id, offeringPeriod.Id, purchasePeriod.Id, purchasePeriod.PurchaseDate.Value, 5, false).Single();

            // Create Disposition
            var disposition = EsppFactory.CreateDisposition(equityHolder, 8, 15);
            disposition.Id = EsppTestTemporaryEntities.CreateEsppDisposition(disposition);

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
               equityHolder.EquityHolderCode,
               ref RequestId,
               out ErrorDescription,
               out SystemError,
               out TimeEnd,
               out TimeStart);

            Assert.That(result, Is.Zero, ErrorDescription);
            Assert.That(SystemError, Is.False);
        }

        private ESPPOfferingPeriod CreateTemporaryPastOfferingPeriod()
        {
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(PrimaryEsppPlan, GetNextName());
            offeringPeriod.OfferingPeriodNumber = StaticRandom.GetLowercaseLatinLetters(6) + StaticRandom.GetInt(10000, 100000);
            offeringPeriod.UseCertentForEligibility = false;
            offeringPeriod.RollForwardEnrollments = "N";
            offeringPeriod.OfferingPeriodUnits = "M";
            offeringPeriod.OfferingPeriodDuration = 6;
            offeringPeriod.PurchasePeriodDuration = 6;
            offeringPeriod.BeginDate = DateTime.SpecifyKind(DateTime.Today.AddMonths(-12), DateTimeKind.Unspecified);
            offeringPeriod.EndDate = offeringPeriod.BeginDate.Value.AddMonths(8);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            return offeringPeriod;
        }

        private ESPPOfferingPeriod CreateTemporaryActiveOfferingPeriod()
        {
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(PrimaryEsppPlan, GetNextName());
            offeringPeriod.OfferingPeriodNumber = StaticRandom.GetLowercaseLatinLetters(6) + StaticRandom.GetInt(100000, 1000000);
            offeringPeriod.UseCertentForEligibility = false;
            offeringPeriod.OfferingPeriodUnits = "M";
            offeringPeriod.OfferingPeriodDuration = 6;
            offeringPeriod.PurchasePeriodDuration = 6;
            offeringPeriod.BeginDate = DateTime.SpecifyKind(DateTime.Today.AddMonths(-2), DateTimeKind.Unspecified);
            offeringPeriod.EndDate = offeringPeriod.BeginDate.Value.AddMonths(8);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            return offeringPeriod;
        }

        private void EnrollEquityHolder(ESPPOfferingPeriod offeringPeriod, EquityHolder equityHolder)
        {
            // Create EnrollmentPeriod
            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            // Create Enrollment
            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);
        }
    }
}
