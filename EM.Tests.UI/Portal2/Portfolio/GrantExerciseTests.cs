using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Extensions;
using NUnit.Framework;
using System;
using System.Linq;

namespace EM.Tests.UI.Portal2.Portfolio
{
    public class GrantExerciseTests : BasePortal2Test
    {
        private Security security;
        private BusinessLogic.Plans.StockIncentivePlan plan;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.AddAllTaxPaymentMethods();
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);
        }

        [Test]
        public void WizardSharesToExerciseValidator()
        {
            var award = AwardFactory.CreateISO(EquityHolder.Id, plan.Id, null, DateTime.Today.AddYears(-1));
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            Page.Portfolio.Reload();
            var stockOptionRecord = Page.Portfolio.StockOptions.Records.Single(x => x.GrantNumber == award.AwardNumber);
            var wizard = stockOptionRecord.Exercise();
            wizard.SelectCashless();

            Assert.That(wizard.SharesToExerciseMessageDisplayed, Is.False);
            Assert.That(wizard.SaveExerciseEnabled, Is.False);

            wizard.EnterSharesToExercise(-1);
            Assert.That(wizard.SharesToExerciseMessageDisplayed, Is.True);
            Assert.That(wizard.SaveExerciseEnabled, Is.False);

            wizard.EnterSharesToExercise(0);
            Assert.That(wizard.SharesToExerciseMessageDisplayed, Is.True);
            Assert.That(wizard.SaveExerciseEnabled, Is.False);

            wizard.EnterSharesToExercise(award.ExercisableShares + 1);
            Assert.That(wizard.SharesToExerciseMessageDisplayed, Is.True);
            Assert.That(wizard.SaveExerciseEnabled, Is.False);

            wizard.EnterSharesToExercise(-award.ExercisableShares);
            Assert.That(wizard.SharesToExerciseMessageDisplayed, Is.True);
            Assert.That(wizard.SaveExerciseEnabled, Is.False);

            wizard.EnterSharesToExercise(award.ExercisableShares);
            Assert.That(wizard.SharesToExerciseMessageDisplayed, Is.False);
            Assert.That(wizard.SaveExerciseEnabled, Is.True);

            wizard.EnterSharesToExercise(award.ExercisableShares / 2);
            Assert.That(wizard.SharesToExerciseMessageDisplayed, Is.False);
            Assert.That(wizard.SaveExerciseEnabled, Is.True);
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.SSAR)]
        public void StockOptionExerciseCashless(AwardType awardType)
        {
            var award = (IStockOption)AwardFactory.CreateAward(awardType, EquityHolder.Id, null, null, null, DateTime.Today.AddYears(-1));
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            Page.Portfolio.Reload();
            var stockOptionRecord = Page.Portfolio.StockOptions.Records.Single(x => x.GrantNumber == award.AwardNumber);
            var wizard = stockOptionRecord.Exercise();

            Assert.That(wizard.GrantNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(wizard.AwardType, Is.EqualTo(award.AwardType));
            Assert.That(wizard.GrantDate, Is.EqualTo(award.GrantDate));
            Assert.That(wizard.GrantPrice, Is.EqualTo(award.GrantPrice));
            Assert.That(wizard.ExerciseableShares, Is.EqualTo(award.ExercisableShares));
            Assert.That(wizard.ExerciseDate, Is.EqualTo(DateTime.Today.Date));

            Assert.That(wizard.ExerciseAllShares, Is.EqualTo(award.ExercisableShares));

            wizard.ClickExerciseAll();
            Assert.That(wizard.SharesToExercise, Is.EqualTo(award.ExercisableShares));

            wizard.SelectCashless();
            wizard.EnterSalePrice(award.GrantPrice);
            wizard.SaveExercise();
        }

        [TestCase(AwardType.ISO, AwardPaymentMethod.SellToCover, TaxPaymentMethod.WithholdToCover)]
        [TestCase(AwardType.ISO, AwardPaymentMethod.WithholdToCover, TaxPaymentMethod.CashCheck)]
        [TestCase(AwardType.ISO, AwardPaymentMethod.CashCheck, TaxPaymentMethod.FromAccount)]
        [TestCase(AwardType.ISO, AwardPaymentMethod.FromAccount, TaxPaymentMethod.Loan)]
        [TestCase(AwardType.ISO, AwardPaymentMethod.Loan, TaxPaymentMethod.CashCheck)]
        //[TestCase(AwardType.ISO, AwardPaymentMethod.CashCheck, TaxPaymentMethod.StockSwap)]    // more fields
        //[TestCase(AwardType.ISO, AwardPaymentMethod.StockSwap, TaxPaymentMethod.SellToCover)]  // more fields
        [TestCase(AwardType.ISO, AwardPaymentMethod.FromAccount, TaxPaymentMethod.FromAccount)]

        [TestCase(AwardType.NQSO, AwardPaymentMethod.SellToCover, TaxPaymentMethod.WithholdToCover)]
        [TestCase(AwardType.NQSO, AwardPaymentMethod.WithholdToCover, TaxPaymentMethod.CashCheck)]
        [TestCase(AwardType.NQSO, AwardPaymentMethod.CashCheck, TaxPaymentMethod.FromAccount)]
        [TestCase(AwardType.NQSO, AwardPaymentMethod.FromAccount, TaxPaymentMethod.Loan)]
        [TestCase(AwardType.NQSO, AwardPaymentMethod.Loan, TaxPaymentMethod.WithholdToCover)]
        //[TestCase(AwardType.NQSO, AwardPaymentMethod.Loan, TaxPaymentMethod.StockSwap)]        // more fields
        //[TestCase(AwardType.NQSO, AwardPaymentMethod.StockSwap, TaxPaymentMethod.SellToCover)] // more fields

        [TestCase(AwardType.SSAR, null, TaxPaymentMethod.SellToCover)]
        [TestCase(AwardType.SSAR, null, TaxPaymentMethod.WithholdToCover)]
        [TestCase(AwardType.SSAR, null, TaxPaymentMethod.CashCheck)]
        [TestCase(AwardType.SSAR, null, TaxPaymentMethod.FromAccount)]
        [TestCase(AwardType.SSAR, null, TaxPaymentMethod.Loan)]
        //[TestCase(AwardType.SSAR, null, TaxPaymentMethod.PayrollWithholding)]

        [TestCase(AwardType.CSAR, null, TaxPaymentMethod.CashCheck)]
        [TestCase(AwardType.CSAR, null, TaxPaymentMethod.FromAccount)]
        [TestCase(AwardType.CSAR, null, TaxPaymentMethod.Loan)]
        [TestCase(AwardType.CSAR, null, TaxPaymentMethod.PayrollWithholding)]
        public void StockOptionExercise(AwardType awardType, AwardPaymentMethod? awardPaymentMethod, TaxPaymentMethod? taxPaymentMethod)
        {
            var award = (IStockOption)AwardFactory.CreateAward(awardType, EquityHolder.Id, plan.Id, null, null, DateTime.Today.AddYears(-1));
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            Page.Portfolio.Reload();
            var stockOptionRecord = Page.Portfolio.StockOptions.Records.Single(x => x.GrantNumber == award.AwardNumber);
            var wizard = stockOptionRecord.Exercise();

            Assert.That(wizard.GrantNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(wizard.AwardType, Is.EqualTo(award.AwardType));
            Assert.That(wizard.GrantDate, Is.EqualTo(award.GrantDate));
            Assert.That(wizard.GrantPrice, Is.EqualTo(award.GrantPrice));
            Assert.That(wizard.ExerciseableShares, Is.EqualTo(award.ExercisableShares));
            Assert.That(wizard.ExerciseDate, Is.EqualTo(DateTime.Today.Date));

            Assert.That(wizard.ExerciseAllShares, Is.EqualTo(award.ExercisableShares));

            wizard.ClickExerciseAll();
            Assert.That(wizard.SharesToExercise, Is.EqualTo(award.ExercisableShares));

            if (!awardType.IsCashSettled())
            {
                wizard.SelectShareElectionOther();
            }

            if (awardPaymentMethod.HasValue)
            {
                wizard.SelectAwardPaymentMethod(awardPaymentMethod.Value);
            }

            if (taxPaymentMethod.HasValue)
            {
                wizard.SelectTaxPaymentMethod(taxPaymentMethod.Value);
            }
            wizard.SaveExercise();
        }
    }
}
