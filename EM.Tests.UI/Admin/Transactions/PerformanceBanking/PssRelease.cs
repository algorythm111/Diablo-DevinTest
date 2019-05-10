using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class PssRelease : BaseDiabloTest
    {
        StockIncentivePlan plan;
        EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllTaxPaymentMethods();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);
        }

        [SetUp]
        public void SetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Priority(1)]
        [TestCase(17941, ElectionMethod.HoldAll, TaxPaymentMethod.CashCheck, ShareElectionMethod.HoldAll)]
        [TestCase(17942, ElectionMethod.HoldAll, TaxPaymentMethod.FromAccount, ShareElectionMethod.HoldAll)]
        [TestCase(17943, ElectionMethod.HoldAll, TaxPaymentMethod.PayrollWithholding, ShareElectionMethod.HoldAll)]
        [TestCase(17944, ElectionMethod.HoldAll, TaxPaymentMethod.Loan, ShareElectionMethod.HoldAll)]
        [TestCase(17945, ElectionMethod.SellAll, TaxPaymentMethod.FromSaleProceeds, ShareElectionMethod.SellAll)]
        [TestCase(17946, ElectionMethod.SellToCover, TaxPaymentMethod.SellToCover, ShareElectionMethod.HoldRemaining)]
        [TestCase(17947, ElectionMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining)]
        [TestCase(17948, ElectionMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover, ShareElectionMethod.SellRemaining)]
        public void SelectingPaymentMethodForPssRelease(int TC, ElectionMethod electionMethod, TaxPaymentMethod taxPaymentMethod, ShareElectionMethod shareElectionMethod)
        {
            var award = AwardFactory.CreatePSSM(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Change tax payment method on the award profile page
            var awardProfilePage = new GrantDetailsProfile(Driver, AwardType.PSSM, award.Id, SecuredPage).Load();
            var taxEventLine = awardProfilePage.GetTaxEvent(TransactionType.FullRSTax);
            taxEventLine.SelectElection(electionMethod);
            taxEventLine.SelectTaxPaymentMethod(taxPaymentMethod);
            taxEventLine.SelectShareElection(shareElectionMethod);
            GrantDetailsActions.Load().Save();

            // Complete a release event
            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, 100);

            // Open transaction and verify that the tax payment method is correct
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            Assert.That(transactionPage.TaxPaymentMethodAsEnum, Is.EqualTo(taxPaymentMethod));
        }

        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSSB)]
        [Priority(2)]
        public void DeferralNotAllowedForPss_TC17938(AwardType awardType)
        {
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var awardProfilePage = new GrantDetailsProfile(Driver, AwardType.PSSM, award.Id, SecuredPage).Load();
            Assert.That(awardProfilePage.ReleaseDateAfterDeferralEnabled, Is.False);
            Assert.That(awardProfilePage.ReleaseDateAfterDeferral, Is.Empty);
        }

        [Test]
        [Priority(2)]
        public void ReleaseAfter83b_TC17942()
        {
            var awardType = AwardType.PSSM;
            var taxPaymentMethod = TaxPaymentMethod.FromAccount;

            // Create an award with 83(b) election opted
            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, DateTime.Today.AddDays(-7));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.Opted83bElection = true;
            ApiClient.UpdateAward(award);

            // Change tax payment method on the award profile page
            var awardProfilePage = new GrantDetailsProfile(Driver, AwardType.PSSM, award.Id, SecuredPage).Load();
            var taxEventLine = awardProfilePage.GetTaxEvent(TransactionType.FullRSTax);
            taxEventLine.SelectElection(ElectionMethod.HoldAll);
            taxEventLine.SelectTaxPaymentMethod(taxPaymentMethod);
            taxEventLine.SelectShareElection(ShareElectionMethod.HoldAll);
            taxEventLine = awardProfilePage.GetTaxEvent(TransactionType._83bElection);
            taxEventLine.SelectElection(ElectionMethod.HoldAll);
            taxEventLine.SelectTaxPaymentMethod(taxPaymentMethod);
            taxEventLine.SelectShareElection(ShareElectionMethod.HoldAll);
            GrantDetailsActions.Load().Save();

            // Make an 83(b) election
            Assume.That(() => ProcessRsEventsPage.Load().CompleteEvent(RsEventTypes.Event83b, award.AwardNumber),
                Throws.Nothing, "Bug 25628:UX - PSS Release : With 83b Election fails to show up in the Event Details");

            // Complete a release event
            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, 100);

            // Open transaction and verify that the tax payment method is correct
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            Assert.That(transactionPage.TaxPaymentMethodAsEnum, Is.EqualTo(taxPaymentMethod));
        }
    }
}
