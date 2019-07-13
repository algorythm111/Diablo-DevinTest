using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;

namespace EM.Tests.UI.Integrations
{
    public class GpfpIsoSarAppreciationSsar : BaseDiabloTest
    {
        AwardType awardType;
        int awardId;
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

        [TearDown]
        public void TearDown()
        {
            if (awardId != 0 && awardType != 0)
                ApiClient.DeleteAward(awardType, awardId).CheckSuccess();
        }


        [Priority(2)]
        [Category(TestCategory.ActiveBug)] //         [ActiveBug("Bug 26954 : UX - FMV for SAR exercises doesn't takes Plan settings into calculation (normal) (1 test)")]
        [TestCase(19749, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19750, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19751, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19752, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19753, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        public void PlanSettingsFmw50(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis);

        [Priority(2)]
        [TestCase(19747, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19748, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        public void PlanSettingsFmw20(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis);

        void TestMethod(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis)
        {
            awardType = AwardType.SSAR;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, Security.Id);
            GrantPricePlan.AddPaymentMethodsToPlan(plan);
            GrantPricePlan.ChangeDefinitionsForPlan(plan, PlanDetailsFmv.Record.RecordsRows.IsoSarAppreciation, FairMarketValueCategory.Options, basis, priceDay, ex);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            var grant = new GrantManager(Driver, output, SecuredPage)
            {
                EquityHolderCode = EquityHolder.EquityHolderCode,
                VestingTemplate = TestData.VestingTemplateName.Cliff,
                GrantDate = DiabloHelper.Date(DateTime.Now.AddDays(-1)),
                Plan = plan.PlanName,
            };
            var profile = grant.Create(awardType).ActivateAndOpen();
            profile.EnterOptionExpirationDate(DiabloHelper.Date(DateTime.Now.AddYears(1)));
            profile.EnterGrantNumber(GetNextName());
            awardId = profile.Id;
            GrantDetailsActions.Save();

            var newExercise = GrantDetailsActions.NewOptionExercise();
            newExercise
                .EnterExerciseDate(DiabloHelper.Today())
                .EnterSharesToExercise(grant.SharesGranted)
                .SelectExcersiceMode(NewOptionExercisePage.ExerciseMode.Transacted)
                .SelectTaxesDuePaymentMethod(SoePayments.PayrollWithholding);

            var transactionDetails = newExercise.SaveExercise();
            Assert.AreEqual(GrantPricePlan.BasisExpectation(basis), transactionDetails.FmvOnExerciseDateAsDecimal);
        }
    }
}
