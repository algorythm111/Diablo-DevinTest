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
    public class GpfpIsoPaymentShares : BaseDiabloTest
    {
        int awardId;
        AwardType awardType;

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

        [Priority(1)]
        [Category(TestCategory.ActiveBug)] //  [ActiveBug("Bug 26954 : UX - FMV for SAR exercises doesn't takes Plan settings into calculation (normal) (1 test)")]
        [TestCase(19736, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19737, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19738, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19739, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19740, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        public void PlanSettingsFmw50(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis, AwardType.ISO);

        [Priority(2)]
        [TestCase(19732, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19733, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19734, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19735, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        public void PlanSettingsFmw20(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis, AwardType.SSAR);

        [Priority(2)]
        [Category(TestCategory.ActiveBug)] // [ActiveBug("Bug 26954 : UX - FMV for SAR exercises doesn't takes Plan settings into calculation (normal) (1 test)")]
        [TestCase(19728, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19729, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19730, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19731, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        public void PlanSettingsFmw25(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis, AwardType.SSAR);

        void TestMethod(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis, AwardType awardType)
        {
            this.awardType = awardType;

            var plan = PlanFactory.CreateStockIncentivePlan(Security.CompanyId, Security.Id);
            GrantPricePlan.AddPaymentMethodsToPlan(plan);
            GrantPricePlan.ChangeDefinitionsForPlan(plan, PlanDetailsFmv.Record.RecordsRows.IsoPaymentShares, FairMarketValueCategory.Options, basis, priceDay, ex);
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
            profile.EnterOptionExpirationDate(DiabloHelper.Date(DateTime.Now.AddYears(1)));
            profile.EnterGrantNumber(GetNextName());
            GrantDetailsActions.Save();

            var newExercise = GrantDetailsActions.NewOptionExercise();
            newExercise
                .EnterExerciseDate(DiabloHelper.Today())
                .EnterSharesToExercise(grant.SharesGranted)
                .SelectExcersiceMode(NewOptionExercisePage.ExerciseMode.Transacted);
            if (awardType == AwardType.SSAR)
                newExercise.SelectTaxesDuePaymentMethod(SoePayments.WithholdToCover);
            if (awardType == AwardType.ISO)
                newExercise.SelectGrantPricePaymentMethod(SoePayments.PayrollWithholding)
                    .SelectTaxesDuePaymentMethod(SoePayments.StockSwap)
                    .AttestationBox.Select();

            var transactionDetails = newExercise.SaveExercise();
            Assert.AreEqual(GrantPricePlan.BasisExpectation(basis), transactionDetails.FmvOnExerciseDateAsDecimal);
        }
    }
}
