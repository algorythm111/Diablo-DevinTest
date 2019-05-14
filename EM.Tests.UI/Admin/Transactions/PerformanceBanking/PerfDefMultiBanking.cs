using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class PerDefMultiBanking : BaseDiabloTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.AddMarketPrices(DateTime.Today.AddDays(1), 100);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = security.SecurityName;
            plan.AddAllTaxPaymentMethods();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Priority(2)]
        [TestCase(16325, 100, false)]
        [TestCase(16326, 80, false)]
        [TestCase(16327, 145, false)]
        [TestCase(16332, 100, true)]
        [TestCase(16333, 80, true)]
        [TestCase(16334, 160, true)]
        //Bug 31113:UX - error processing Deferred Release event -- fixed?
        public void TransactionVestWithDeferralPsum(int TC, int performanceFactor, bool multiTranche)
        {
            var awardDate = DateTime.Now.AddMonths(-3);
            var vestingTemplateId = multiTranche ? TestData.VestingTemplateId.TwoDay50 : TestData.VestingTemplateId.Cliff;

            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, vestingTemplateId, awardDate);
            award.AwardNumber = GetNextName();
            award.MinimumPerformanceFactor = 0;
            award.MaximumPerformanceFactor = 200;
            award.ReleaseDateAfterDeferral = DateTime.Now.AddMonths(-1);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
            var grantDetailsTransactions = new GrantDetailsTransactions(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage);

            grantDetailsTransactions.Load();
            Assert.That(grantDetailsTransactions.SecurityTransactionsGrid.Count, Is.Zero);
            Assert.That(grantDetailsTransactions.TaxableEventsGrid.Count, Is.Zero);

            // Process vest with Deferral and then Deferred Release
            ProcessPerformanceEvents.Load().VestWithDeferralMultiplier(award.AwardNumber, performanceFactor);
            ProcessPerformanceEvents.Load().DeferredRelease(award.AwardNumber);

            grantDetailsProfile.Load();
            // Assert.AreEqual(100, int.Parse(grantProfilePage.VestedBalance)); // TODO what is expected value?
            Assert.That(grantDetailsProfile.VestedReleasedAsDecimal, Is.Zero);
            Assert.That(grantDetailsProfile.VestedDeferredAsDecimal, Is.EqualTo(award.SharesGranted * performanceFactor / 100));
            Assert.That(grantDetailsProfile.CancelledSharesAsDecimal, Is.EqualTo(performanceFactor < 100 ? 100 - performanceFactor : 0)); // TODO fix

            grantDetailsTransactions.Load();

            // In case of 0 we have no vested shares -> no securities
            var expectedSecuritiesNum = performanceFactor > 0 ? 1 : 0;
            var expectedTaxableEventNum = 2;

            if (multiTranche)
            {
                expectedSecuritiesNum *= 2;
                expectedTaxableEventNum *= 2;
            }

            Assert.That(grantDetailsTransactions.SecurityTransactionsGrid.Count, Is.EqualTo(expectedSecuritiesNum));
            Assert.That(grantDetailsTransactions.TaxableEventsGrid.Count, Is.EqualTo(expectedTaxableEventNum));
        }
    }
}
