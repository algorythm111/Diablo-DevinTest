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
    public class GpfpIsoSarAppreciation : BaseDiabloTest
    {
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

        AwardType awardType;
        int awardId;

        [TearDown]
        public void TearDown()
        {
            if (awardId != 0 && awardType != 0)
                ApiClient.DeleteAward(awardType, awardId).CheckSuccess();
        }

        [Priority(1)]
        [Category(TestCategory.ActiveBug)] //  [ActiveBug("Bug 26954 : UX - FMV for SAR exercises doesn't takes Plan settings into calculation (normal)")]
        [TestCase(19741, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19742, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19743, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19744, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        public void PlanSettingsFmw25(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis);

        [Priority(1)]
        [TestCase(19745, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19746, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        public void PlanSettingsFmw20(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis);

        void TestMethod(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis)
        {
            awardType = AwardType.SSAR;

            var plan = PlanFactory.CreateStockIncentivePlan(Security.CompanyId, Security.Id);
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
            awardId = profile.Id;
            profile.EnterOptionExpirationDate(DateTime.Now.AddYears(1));
            profile.EnterGrantNumber(GetNextName());
            GrantDetailsActions.Save();

            var newExercise = GrantDetailsActions.NewOptionExercise();
            newExercise
                .EnterExerciseDate(DiabloHelper.Today())
                .EnterSharesToExercise(grant.SharesGranted)
                .SelectExcersiceMode(NewOptionExercisePage.ExerciseMode.Transacted)
                .SelectTaxesDuePaymentMethod(SoePayments.WithholdToCover);

            var transactionDetails = newExercise.SaveExercise();
            Assert.AreEqual(GrantPricePlan.BasisExpectation(basis), transactionDetails.FmvOnExerciseDateAsDecimal);
        }
    }
}
