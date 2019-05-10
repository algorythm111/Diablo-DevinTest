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
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    [Priority(2)]
    //[ActiveBug("Bug 28141:UX - Payment method cannot be changed for CPSU and CRSU grants")]
    public class CrsuRelease : BaseDiabloTest
    {
        GrantDetailsProfile page;

        CRSU award;
        StockIncentivePlan plan;
        EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            award = AwardFactory.CreateCRSU(equityHolder.Id, plan.Id, awardDate: DateTime.Now);
            award.AwardNumber = StaticRandom.GetString();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);
        }

        [SetUp]
        public void SetUp()
        {
            page = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
        }


        [TestCase(17929, TaxPaymentMethod.CashCheck)]
        [TestCase(17930, TaxPaymentMethod.FromAccount)]
        [TestCase(17931, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(17932, TaxPaymentMethod.Loan)]
        // [TestCase(17933, AwardPaymentMethod.FromSaleProceeds)]
        // [TestCase(17935, AwardPaymentMethod.WithholdToCover)]
        // [TestCase(17936, AwardPaymentMethod.WithholdToCover)]
        public void CrsuReleaseTest(int TC, TaxPaymentMethod method)
        {
            var item = page.Load().GetTaxEvent(TransactionType.CRSUPayout);
            Assert.That(item, Is.Not.Null);
            item.SelectTaxPaymentMethod(method);
            var alert = GrantDetailsActions.Save();
            Assert.That(alert.MessageText, Is.EqualTo("Grant updated successfully."));

            item = page.Load().GetTaxEvent(TransactionType.CRSUPayout);
            Assert.That(item.SelectedTaxPaymentMethodAsEnum, Is.EqualTo(method));
        }
    }
}
