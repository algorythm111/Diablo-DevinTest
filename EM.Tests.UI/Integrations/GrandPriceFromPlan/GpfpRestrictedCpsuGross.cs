using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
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
    public class GpfpRestrictedCpsuGross : BaseDiabloTest
    {
        AwardType awardType;
        int awardId;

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

        [Category(TestCategory.ActiveBug)] // [ActiveBug("Bug 26954 : UX - FMV for SAR exercises doesn't takes Plan settings into calculation (normal) (1 test)")]
        [Priority(2)]
        [TestCase(19827, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19828, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19829, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19830, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19831, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        public void PlanSettingsFmw50(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis);

        [Category(TestCategory.ActiveBug)] //    [ActiveBug("Bug 26954 : UX - FMV for SAR exercises doesn't takes Plan settings into calculation (normal) (1 test)")]
        [Priority(2)]
        [TestCase(19819, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19820, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19821, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19822, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        public void PlanSettingsFmw25(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis);

        [Priority(2)]
        [TestCase(19823, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19824, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19825, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19826, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        public void PlanSettingsFmw20(int tc, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis) => TestMethod(tc, priceDay, ex, basis);

        void TestMethod(int TC, PriceDay priceDay, ExchangeClosedRule ex, FMVBasis basis)
        {
            awardType = AwardType.CPSUM;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, Security.Id);
            GrantPricePlan.AddPaymentMethodsToPlan(plan);
            GrantPricePlan.ChangeDefinitionsForPlan(plan, PlanDetailsFmv.Record.RecordsRows.RestrictedCpsuGross, FairMarketValueCategory.RestrictedStock, basis, priceDay, ex);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            var cycle = CreatePerfCycle(plan, plan.PlanName);
            FixtureTemporaryEntities.CreatePerformanceCycleParameter(cycle);

            var grant = new GrantManager(Driver, output, SecuredPage)
            {
                EquityHolderCode = EquityHolder.EquityHolderCode,
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                GrantDate = DiabloHelper.Date(DateTime.Now.AddMonths(-1)),
                Plan = plan.PlanName,
                PerformanceTreatmentType = TestData.PerformanceBased,
                PerformanceCycle = cycle.CycleScheduleName,
            };
            var profile = grant.Create(awardType).ActivateAndOpen();
            awardId = profile.Id;
            var newExercise = GrantDetailsActions.NewOptionExercise();
            newExercise.EnterExerciseDate(DiabloHelper.Today());
            Assert.AreEqual(GrantPricePlan.BasisExpectation(basis), newExercise.FmvForExerciseDateInt);
        }

        PerformanceCycleParameter CreatePerfCycle(StockIncentivePlan plan, string planName)
        {
            var perf = new PerformanceCycleParameter();
            perf.CycleScheduleName = planName;
            perf.StockOptionPlans.Add(plan.Id, planName);
            perf.UseGrantDateForCycleStartFlag = "Y";
            perf.PerformanceAwardType = PerformanceAwardType.Banking;
            perf.PerformanceCycleSegments.Add(new PerformanceCycleSegment()
            {
                CycleNumber = 1,
                PercentSharesGranted = 100,
                Time = 1,
                Unit = "Day(s)"
            });
            perf.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(new PerformanceMetricSegment()
            {
                MetricNumber = 1,
                MetricName = "TEST Metric 1",
                PercentOfCycleSegmentShares = 100,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 210
            });

            return perf;
        }
    }
}
