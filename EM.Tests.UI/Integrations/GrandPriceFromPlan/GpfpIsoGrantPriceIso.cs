using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;

namespace EM.Tests.UI.Integrations
{
    public class GpfpIsoGrantPriceIso : BaseDiabloTest
    {
        /*
        int awardId;
        AwardType awardType;
        */

        /*
        public override void Dispose()
        {
            base.Dispose();

            if (awardId != 0 && awardType != 0)
                setup.ApiClient.DeleteAward(awardType, awardId).CheckSuccess();
        }*/

        public Security Security;
        public EquityHolder EquityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            Security = SecurityFactory.CreateSecurity2(CompanyId);
            Security.Id = FixtureTemporaryEntities.CreateSecurity(Security);

            EquityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            EquityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(EquityHolder);
        }

        [Priority(2)]
        [Category(TestCategory.ActiveBug)] //        [ActiveBug("Bug 26954 : UX - FMV for SAR exercises doesn't takes Plan settings into calculation (normal) (1 test)")]
        [TestCase(19723, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19724, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19725, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19726, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19727, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        public void PlanSettingsFmw50(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis);

        [Priority(2)]
        [TestCase(19719, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19720, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19721, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19722, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        public void PlanSettingsFmw20(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis);

        [Priority(2)]
        [Category(TestCategory.ActiveBug)] // [ActiveBug("Bug 26954 : UX - FMV for SAR exercises doesn't takes Plan settings into calculation (normal) (1 test)")]
        [TestCase(19717, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19718, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        public void PlanSettingsFmw25(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis);

        void TestMethod(int TC, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis)
        {
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, Security.Id);
            GrantPricePlan.AddPaymentMethodsToPlan(plan);
            GrantPricePlan.ChangeDefinitionsForPlan(plan, PlanDetailsFmv.Record.RecordsRows.IsoGrantPrice, FairMarketValueCategory.Options, basis, priceDay, ex);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            var date = DateTime.Now.AddMonths(-1);
            var sharesGranted = 200;

            var isoGrant = new ISO
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = EquityHolder,
                PlanId = plan.Id,
                SharesGranted = sharesGranted,
                GrantPrice = 100,
                VestingTemplateId = TestData.VestingTemplateId.Cliff,
                AwardNumber = GetNextName(),
                OptionExpirationDate = DateTime.Now.AddYears(1)
            };

            isoGrant = FixtureTemporaryEntities.CreateAndGetAward(isoGrant, true);

            /*
            awardId = isoGrant.Id;
            awardType = isoGrant.AwardType;
            */
            new GrantDetailsProfile(Driver, output, AwardType.ISO, isoGrant.Id, SecuredPage).Load();
            var newExercise = GrantDetailsActions.NewOptionExercise();
            Assert.AreEqual(sharesGranted, newExercise.GrantFromStorage.SharesExercisableAsDecimal);
            newExercise
                .EnterExerciseDate(DiabloHelper.Today())
                .EnterSharesToExercise(sharesGranted)
                .SelectExcersiceMode(NewOptionExercisePage.ExerciseMode.Transacted)
                .SelectGrantPricePaymentMethod(AwardPaymentMethod.PayrollWithholding)
                .SelectTaxesDuePaymentMethod(TaxPaymentMethod.StockSwap)
                .AttestationBox.Select();

            var transactionDetails = newExercise.SaveExercise();
            Assert.AreEqual(GrantPricePlan.BasisExpectation(basis), transactionDetails.FmvOnExerciseDateAsDecimal);
        }
    }
}
