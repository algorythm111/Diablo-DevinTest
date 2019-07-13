using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;

namespace EM.Tests.UI.Integrations
{
    public class AcceptPerfCycle : BaseDiabloTest
    {
        GrantDetailsProfile grantDetails;
        PNQ Award;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var vestingTemlate = ApiClient.GetVestingTemplates().Single(x => x.ScheduleName == TestData.VestingTemplateName.Cliff5Years);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            var cycle = PlanFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(cycle);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            Award = AwardFactory.CreatePNQ(equityHolder.Id, plan.Id, vestingTemlate.Id, cycle.Id, DateTime.Today.AddYears(-4));
            Award.SharesGranted = 400;
            Award.GrantPrice = 50;
            Award.AwardNumber = StaticRandom.GetString();
            Award = FixtureTemporaryEntities.CreateAndGetAward(Award, true);
        }

        [SetUp]
        public void SetUp()
        {
            grantDetails = new GrantDetailsProfile(Driver, output, Award.AwardType, Award.Id, SecuredPage);
        }

        [Test]
        [Priority(1)]
        public void PerformanceScheduleFieldShouldBeEditableEvenWhenGrantActionStatusIsAccepted_TC29093()
        {
            // Grant Action Setup: Acceptance Requested
            // Open Detauls -> Performance Cycle is editable
            grantDetails.Load();
            Assert.True(grantDetails.PerformanceCycleEnabled);

            // New Performance event -> Exercise 100 shares
            ProcessPerformanceEvents.Load().PerformanceBanking(Award.AwardNumber, 100);
            // Open Detauls -> Performance Cycle isn't editable
            grantDetails.Load();
            Assert.False(grantDetails.PerformanceCycleEnabled);

            // Transactions -> Banking events -> Delete transactions
            var grid = BankingCycleEvents.Load().Grid;
            grid.FilterBy(EquityTransactionsColumns.GrantNumber, Award.AwardNumber);
            var numberOfEvents = grid.SelectAllWhereEquals(EquityTransactionsColumns.GrantNumber, Award.AwardNumber);
            Assert.AreEqual(1, numberOfEvents);
            BankingCycleEventsActions.DeleteSelectedAndConfirm();

            // Open Detauls -> Performance Cycle is editable            
            grantDetails.Load();
            Assert.True(grantDetails.PerformanceCycleEnabled);

            // Change Grant Action Status: to Accepted -> Save OK
            grantDetails.SelectGrantActionSetup(GrantActionSetup.AcceptanceEnforced);
            GrantDetailsActions.Save();

            // Performance Cycle -> Quarterly Corporal Punishments -> Save OK
            grantDetails.Load().SelectPerformanceCycle(TestData.PerformanceCycleName.Quarterly);
            GrantDetailsActions.Save();
        }
    }
}
