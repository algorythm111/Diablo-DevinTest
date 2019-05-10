using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    // Bug 28141:UX - Payment method cannot be changed for CPSU and CRSU grants
    public class CpsuRelease : BaseDiabloTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.AddMarketPrices(DateTime.Today.AddMonths(-4), 62);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = security.SecurityName;
            plan.AddAllTaxPaymentMethods();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);
        }

        [SetUp]
        public void SetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        /// Keep in mind that these are CPSU and CRSU, so they settle in cash.  
        /// So we want to ignore the first and last payment item in the title.  
        /// Only focus on the second payment which is how the taxes are getting paid.
        /// Also we can not pay taxes with shares when we settle in cash so those are invalid tests. 

        [Priority(2)]
        [TestCase(17917, TaxPaymentMethod.CashCheck)]
        [TestCase(17918, TaxPaymentMethod.FromAccount)]
        [TestCase(17919, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(17920, TaxPaymentMethod.Loan)]
        public void CpsuReleaseTest(int TC, TaxPaymentMethod method)
        {
            var award = AwardFactory.CreateCPSUM(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Change tax payment method on the award profile page
            var awardProfilePage = new GrantDetailsProfile(Driver, AwardType.CPSUM, award.Id, SecuredPage).Load();
            awardProfilePage.GetTaxEvent(TransactionType.CPSUPayout).SelectTaxPaymentMethod(method);
            GrantDetailsActions.Load().Save();

            // Complete a CPSU payout event
            ProcessPerformanceEvents.Load().CpsuPayoutWithReleaseMultiplier(award.AwardNumber, 100);

            // Open transaction and verify that the tax payment method is correct
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            Assert.That(transactionPage.TaxPaymentMethodAsEnum, Is.EqualTo(method));
        }

        [Priority(2)]
        [TestCase(AwardType.CPSUM, 50)]
        [TestCase(AwardType.CPSUB, 50)]
        [TestCase(AwardType.CPSUM, 100)]
        [TestCase(AwardType.CPSUB, 100)]
        [TestCase(AwardType.CPSUM, 150)]
        [TestCase(AwardType.CPSUB, 150)]
        public void CpsuVestingWithPayout_TC17913(AwardType awardType, decimal performanceFactor)
        {
            var sharesGranted = 150;
            var expectedSharesReleased = sharesGranted * performanceFactor / 100;

            // Create an award
            var award = (PerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, DateTime.Today.AddMonths(-6));
            award.SharesGranted = sharesGranted;
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Complete a CPSU payout event
            if (awardType.IsBankingModel())
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, performanceFactor);
                ProcessPerformanceEvents.Load().CpsuPayoutWithReleaseBanking(award.AwardNumber);
            }
            else
            {
                ProcessPerformanceEvents.Load().CpsuPayoutWithReleaseMultiplier(award.AwardNumber, performanceFactor);
            }

            // Open transaction and verify that the number of released shares is correct
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesReleased));
        }
    }
}
