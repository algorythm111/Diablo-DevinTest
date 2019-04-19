using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;

namespace EM.Tests.UI.Admin.Transactions
{
    public class PrioOneTransactionsSet : BaseDiabloTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity2(CompanyId);
            security.AddMarketPrices(DateTime.Today, 7, 42);
            security.AddMarketPrices(DateTime.Today.AddMonths(-1).AddDays(1), 7, 42);
            security.AddMarketPrices(DateTime.Today.AddMonths(-1).AddDays(-6), 7, 42);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = security.SecurityName;
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.AddAllTaxPaymentMethods();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Test]
        [Priority(1)]
        // Bug 30521:UX - grant list on Process RS Events page never loads
        public void TransactionCrsuPayoutRelease_TC17926()
        {
            var award = AwardFactory.CreateCRSU(equityHolder.Id, plan.Id, null, DateTime.Today.AddDays(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var rsEvent = ProcessRsEventsPage.Load()
                .Process(award.AwardNumber, RsEventTypes.CrsuPayoutWithRelease)
                .OpenTransaction(award.AwardNumber);
            Assert.That(rsEvent.VestedReleasedAsDecimal, Is.EqualTo(award.SharesGranted));
        }

        [Test]
        [Priority(1)]
        public void TransactionVestWithReleaseMultiplierPSSM_TC17937()
        {
            var date = DateTime.Today.AddMonths(-1).AddDays(-1);
            var award = AwardFactory.CreatePSSM(equityHolder.Id, awardDate: date);
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            ProcessPerformanceEvents.Load();
            var list = ProcessPerformanceEvents.VestWithReleaseMultiplier(award.AwardNumber, 100);
            list.FilterByGrantNumber(award.AwardNumber);
            Assert.That(list.Grid.GetRow(0)["EVENT TYPE"], Is.EqualTo("Normal Vesting w/ Release"));
        }

        [Test]
        [Priority(1)]
        public void TransactionDeferredReleaseRSU_TC17950()
        {
            var date = DateTime.Today.AddMonths(-1);
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, null, date);
            award.ReleaseDateAfterDeferral = DateTime.Now.AddDays(-10);
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, ProcessRsEventsPage.RsEventTypes.VestWithDeferral);
            var list = ProcessRsEventsPage.Load().Process(award.AwardNumber, ProcessRsEventsPage.RsEventTypes.DeferredRelease);

            list.FilterByGrantNumber(award.AwardNumber);
            Assert.True("Deferred Release" == list.Grid.GetRow(0)["EVENT TYPE"] || "Deferred Release" == list.Grid.GetRow(1)["EVENT TYPE"]);
        }

        [Test]
        [Priority(1)]
        public void TransactionVestWithDeferralRSU_TC17951()
        {
            var date = DateTime.Today.AddMonths(-1);
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, null, date);
            award.ReleaseDateAfterDeferral = DateTime.Now.AddDays(1);
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            ProcessRsEventsPage.Load();
            var page = ProcessRsEventsPage.Process(award.AwardNumber, ProcessRsEventsPage.RsEventTypes.VestWithDeferral);

            page.FilterByGrantNumber(award.AwardNumber);
            Assert.That(page.Grid.GetRow(0)["EVENT TYPE"], Is.EqualTo("Vesting w/ Deferral"));
        }

        [Test]
        [Priority(1)]
        // Bug 32062:UX - PSUB cannot be processed when grant date is Feb 28
        public void TransactionPerformanceBankingVestWithReleasePSUB_TC17962()
        {
            var award = AwardFactory.CreatePSUB(equityHolder.Id, plan.Id, null, null, DateTime.Today.AddMonths(-1).AddDays(-7));
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 100);
            var list = ProcessPerformanceEvents.Load().VestWithReleaseBanking(award.AwardNumber);

            list.FilterByGrantNumber(award.AwardNumber);
            Assert.That(list.Grid.GetRow(0)["EVENT TYPE"], Is.EqualTo("Normal Vesting w/ Release"));
        }

        [Test]
        [Priority(1)]
        public void TransactionVestWithReleaseRSP_TC17972()
        {
            var award = AwardFactory.CreateRSP(equityHolder.Id, plan.Id, null, DateTime.Today.AddDays(-1));
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            ProcessRsEventsPage.Load();
            var list = ProcessRsEventsPage.Process(award.AwardNumber, ProcessRsEventsPage.RsEventTypes.VestWithRelease);
            list.FilterByGrantNumber(award.AwardNumber);
            Assert.That(list.Grid.GetRow(0)["EVENT TYPE"], Is.EqualTo("Normal Vesting w/ Release"));
        }

        [Test]
        [Priority(1)]
        // Bug 31113:UX - error processing Deferred Release event -- fixed?
        // Bug 32062:UX - PSUB cannot be processed when grant date is Feb 28
        public void TransactionVestWithDeferralPSUB_TC17973()
        {
            var award = AwardFactory.CreatePSUB(equityHolder.Id, plan.Id, null, null, DateTime.Today.AddMonths(-1).AddDays(-7));
            award.AwardNumber = GetNextName();
            award.ReleaseDateAfterDeferral = DateTime.Now.AddDays(-1);
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 100);
            ProcessPerformanceEvents.Load().VestWithDeferalBanking(award.AwardNumber);
            var page = ProcessPerformanceEvents.Load().DefferedRelease(award.AwardNumber);

            page.FilterByGrantNumber(award.AwardNumber);
            Assert.True("Deferred Release" == page.Grid.GetRow(0)["EVENT TYPE"] || "Deferred Release" == page.Grid.GetRow(1)["EVENT TYPE"]);
        }

        [Priority(1)]
        [TestCase(17976, 20, ElectionMethod.HoldAll, TaxPaymentMethod.CashCheck, ShareElectionMethod.HoldAll)]
        [TestCase(17977, 120, ElectionMethod.HoldAll, TaxPaymentMethod.FromAccount, ShareElectionMethod.HoldAll)]
        [TestCase(17978, 20, ElectionMethod.HoldAll, TaxPaymentMethod.PayrollWithholding, ShareElectionMethod.HoldAll)]
        [TestCase(17979, 20, ElectionMethod.HoldAll, TaxPaymentMethod.Loan, ShareElectionMethod.HoldAll)]
        [TestCase(17980, 120, ElectionMethod.SellAll, TaxPaymentMethod.FromSaleProceeds, ShareElectionMethod.SellAll)]
        [TestCase(17981, 20, ElectionMethod.SellToCover, TaxPaymentMethod.SellToCover, ShareElectionMethod.HoldRemaining)]
        [TestCase(17982, 120, ElectionMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining)]
        [TestCase(17983, 20, ElectionMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover, ShareElectionMethod.SellRemaining)]
        public void TransactionReleasePSUB_TC17976_TC17983(int tc, int performanceFactor, ElectionMethod electionMethod, TaxPaymentMethod paymentMethod, ShareElectionMethod shareElectionMethod)
        {
            var grant = AwardFactory.CreatePSUB(equityHolder.Id, plan.Id, null, null, DateTime.Today.AddMonths(-1).AddDays(-7));
            grant.AwardNumber = GetNextName();
            grant = FixtureTemporaryEntities.CreateAndGetAward(grant, true);

            var grantProfilePage = new GrantDetailsProfile(Driver, grant.AwardType, grant.Id, SecuredPage).Load();
            var taxEventSection = grantProfilePage.TaxEvents.Single(e => e.TransactionType == TransactionType.FullRSTax);
            taxEventSection.SelectElection(electionMethod);
            taxEventSection.SelectTaxPaymentMethod(paymentMethod);
            taxEventSection.SelectShareElection(shareElectionMethod);
            grantProfilePage.SaveAndRefresh();

            ProcessPerformanceEvents.Load().PerformanceBanking(grant.AwardNumber, performanceFactor);
            ProcessPerformanceEvents.Load().VestWithReleaseBanking(grant.AwardNumber);
        }

        [Test] // TODO is it same of TransactionDeferredReleaseRSU_TC17950 ?
        [Priority(1)]
        public void TransactionDeferredReleaseRSU_TC17985()
        {
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, null, DateTime.Today.AddMonths(-1));
            award.ReleaseDateAfterDeferral = DateTime.Now.AddDays(-10);
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            ProcessRsEventsPage.Load().Process(award.AwardNumber, ProcessRsEventsPage.RsEventTypes.VestWithDeferral);
            var page = ProcessRsEventsPage.Load().Process(award.AwardNumber, ProcessRsEventsPage.RsEventTypes.DeferredRelease);

            page.FilterByGrantNumber(award.AwardNumber);
            Assert.True("Deferred Release" == page.Grid.GetRow(0)["EVENT TYPE"] || "Deferred Release" == page.Grid.GetRow(1)["EVENT TYPE"]);
        }

        [Test]
        [Priority(1)]
        public void TransactionVestWithDeferralRSU_TC17986()
        {
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, null, DateTime.Today.AddMonths(-1));
            award.ReleaseDateAfterDeferral = DateTime.Now.AddDays(1);
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);
            var list = ProcessRsEventsPage.Load().Process(award.AwardNumber, ProcessRsEventsPage.RsEventTypes.VestWithDeferral);
            list.FilterByGrantNumber(award.AwardNumber);
            Assert.That(list.Grid.GetRow(0)["EVENT TYPE"], Is.EqualTo("Vesting w/ Deferral"));
        }
    }
}
