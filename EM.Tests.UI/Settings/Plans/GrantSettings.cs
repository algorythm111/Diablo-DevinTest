using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Plans
{
    public class GrantSettings : BaseDiabloTest
    {
        private StockIncentivePlan plan;
        private VestingTemplate vestingTemplate;
        private PerformanceCycleParameter cycle;
        private EquityHolder equityHolder;
        private PlanDetailsGeneral planPage;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            // create plan
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = "GrantSettings_" + StaticRandom.GetString();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            vestingTemplate = VestingTemplateFactory.CreateOneDay();
            vestingTemplate.Id = FixtureTemporaryEntities.CreateVestingTemplate(vestingTemplate);

            cycle = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(cycle);

            // Create participant
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            planPage = new PlanDetailsGeneral(Driver, plan.Id.ToString(), SecuredPage);
        }

        [Priority(2)]
        [TestCase(19658, AwardType.ISO, 5, 0, 0)]
        [TestCase(19659, AwardType.NQSO, 5, 0, 0)]
        [TestCase(19660, AwardType.PNQ, 5, 0, 0)]
        [TestCase(19661, AwardType.CSAR, 5, 0, 0)]
        [TestCase(19662, AwardType.SSAR, 5, 0, 0)]

        [TestCase(19663, AwardType.ISO, 0, 5, 0)]
        [TestCase(19664, AwardType.NQSO, 0, 5, 0)]
        [TestCase(19665, AwardType.PNQ, 0, 5, 0)]
        [TestCase(19666, AwardType.CSAR, 0, 5, 0)]
        [TestCase(19667, AwardType.SSAR, 0, 5, 0)]

        [TestCase(19668, AwardType.ISO, 0, 0, 5)]
        [TestCase(19669, AwardType.NQSO, 0, 0, 5)]
        [TestCase(19670, AwardType.PNQ, 0, 0, 5)]
        [TestCase(19671, AwardType.CSAR, 0, 0, 5)]
        [TestCase(19672, AwardType.SSAR, 0, 0, 5)]

        [TestCase(35104, AwardType.ISO, 10, 0, -1)]
        public void TestOptionExpirationDate(int TC, AwardType grantType, int years, int months, int days)
        {
            var grantDate = DateTime.Today.AddYears(-years).AddMonths(-months).AddDays(-days).AddDays(-1);

            planPage.Load().EnterExpiresIn(grantType, years, months, days);
            PlanDetailsActions.Save();

            var award = AwardFactory.CreateAward(grantType, equityHolder.Id, plan.Id, vestingTemplate.Id, cycle.Id, grantDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var page = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
            page.Load();
            var expected = page.GrantDateAsDateTime.AddYears(years).AddMonths(months).AddDays(days);
            Assert.That(page.OptionExpirationDateAsDateTime, Is.EqualTo(expected));

            // For PNQ grants, process banking events before trying to exercise shares
            if (grantType == AwardType.PNQ)
            {
                ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, 100);
                ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceNqVesting, 100);
            }

            // Try to exercise 1 share
            var optionExercisePage = GrantDetailsActions.NewOptionExercise();
            optionExercisePage.EnterExerciseDate(DateTime.Today);
            optionExercisePage.EnterSharesToExercise(1);
            optionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);
            if (optionExercisePage.GrantPricePaymentMethodDisplayed)
            {
                if (grantType == AwardType.SSAR)
                    optionExercisePage.SelectGrantPricePaymentMethod("Other");
                else
                    optionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            }
            optionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);

            // Check the alert message saying that the grant has expired
            var alert = optionExercisePage.SaveExerciseExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Exercise is not allowed because this grant expired prior to the Exercise Date."));
        }
    }
}
