using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.NewOptionExercisePage;

namespace EM.Tests.UI.Admin.Grants
{
    public class GrantSettings : BaseDiabloTest
    {
        StockIncentivePlan plan;
        VestingTemplate vestingTemplate;
        PerformanceCycleParameter cycle;
        EquityHolder equityHolder;

        PlanDetailsGeneral planPage;
        GrantManager grant;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            // create plan
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = "GrantSettings_" + StaticRandom.GetString();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            vestingTemplate = VestingTemplateFactory.CreateOneDay();
            vestingTemplate.Id = FixtureTemporaryEntities.CreateVestingTemplate(vestingTemplate);

            cycle = PlanFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(cycle);

            // Create participant
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [SetUp]
        public void SetUp()
        {
            // Define plan page
            planPage = new PlanDetailsGeneral(Driver, output, plan.Id.ToString(), SecuredPage);

            // Define grant
            grant = new GrantManager(Driver, output, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = plan.PlanName,
                GrantPrice = StaticRandom.GetString(10, 50),
                SharesGranted = StaticRandom.GetString(100, 500),
                VestingTemplate = vestingTemplate.ScheduleName,
                PerformanceCycle = cycle.CycleScheduleName,
            };
        }

        [Priority(3)]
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
        public void TestOptionExpirationDate(int TC, AwardType grantType, int years, int months, int days)
        {
            var grantNumber = GetNextName();
            var grantDate = DateTime.Today.AddYears(-years).AddMonths(-months).AddDays(-days).AddDays(-1);
            grant.GrantDate = DiabloHelper.Date(grantDate);

            planPage.Load().EnterExpiresIn(grantType, years, months, days);
            PlanDetailsActions.Save();
            var page = grant.Create(grantType).ActivateAndOpen();
            Assert.AreEqual(grantType, page.AwardType);

            page.EnterGrantNumber(grantNumber);
            grant.GrantNumber = grantNumber;
            GrantDetailsActions.Save().Close();

            var expected = page.GrantDateAsDateTime.AddYears(years).AddMonths(months).AddDays(days);
            Assert.AreEqual(expected, page.OptionExpirationDateAsDateTime);

            // For PNQ grants, process banking events before trying to exercise shares
            if (grantType==AwardType.PNQ)
            {
                ProcessPerformanceEvents.CompleteCycle(PerformanceEventType.PerformanceBanking, grantNumber, 100);
                ProcessPerformanceEvents.CompleteCycle(PerformanceEventType.PerformanceNqVesting, grantNumber, 100);
                grant.Open();
            }

            // Try to exercise 1 share
            var optionExercisePage = GrantDetailsActions.NewOptionExercise();
            optionExercisePage.EnterExerciseDate(DateTime.Today);
            optionExercisePage.EnterSharesToExercise(1);
            optionExercisePage.SelectExcersiceMode(ExerciseMode.Transacted);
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
            Assert.AreEqual("Exercise is not allowed because this grant expired prior to the Exercise Date.", alert.MessageText);
        }
    }
}
