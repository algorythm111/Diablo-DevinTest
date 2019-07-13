using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;

namespace EM.Tests.UI.Integrations
{
    public class GpfpRestrictedCrsuGross : BaseDiabloTest
    {
        int awardId;
        AwardType awardType;
        Security Security;
        EquityHolder EquityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            Security = SecurityFactory.CreateSecurity2(CompanyId);
            Security.Id = FixtureTemporaryEntities.CreateSecurity(Security);

            EquityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            EquityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(EquityHolder);
        }

        [TearDown]
        public void TearDown()
        {
            if (awardId != 0 && awardType != 0)
                ApiClient.DeleteAward(awardType, awardId).CheckSuccess();
        }


        [Priority(2)]
        [Category(TestCategory.ActiveBug)] //     [ActiveBug("Bug 26954 : UX - FMV for SAR exercises doesn't takes Plan settings into calculation (normal)")]
        [TestCase(19801, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19802, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19803, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19804, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19805, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        public void PlanSettingsFmw50(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis);


        [Priority(2)]
        [Category(TestCategory.ActiveBug)] //      [ActiveBug("Bug 26954 : UX - FMV for SAR exercises doesn't takes Plan settings into calculation (normal)")]
        [TestCase(19793, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19794, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19795, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19796, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        public void PlanSettingsFmw25(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis);

        [Priority(2)]

        [TestCase(19797, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19798, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19799, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19800, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        public void PlanSettingsFmw20(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis);

        void TestMethod(int TC, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis)
        {
            awardType = AwardType.SSAR;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, Security.Id);
            GrantPricePlan.AddPaymentMethodsToPlan(plan);
            GrantPricePlan.ChangeDefinitionsForPlan(plan, PlanDetailsFmv.Record.RecordsRows.RestrictedCrsuGross, FairMarketValueCategory.RestrictedStock, basis, priceDay, ex);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            var grant = new GrantManager(Driver, output, SecuredPage)
            {
                EquityHolderCode = TestData.EquityHolderCode.Imashithead,
                VestingTemplate = TestData.VestingTemplateName.Cliff,
                GrantDate = DiabloHelper.Date(DateTime.Now.AddDays(-1)),
                Plan = plan.PlanName,
            };
            var profile = grant.Create(awardType).ActivateAndOpen();
            awardId = profile.Id;
            var newExercise = GrantDetailsActions.NewOptionExercise();
            newExercise.EnterExerciseDate(DiabloHelper.Today());
            Assert.AreEqual(GrantPricePlan.BasisExpectation(basis), newExercise.FmvForExerciseDateAsDecimal);
        }
    }
}
