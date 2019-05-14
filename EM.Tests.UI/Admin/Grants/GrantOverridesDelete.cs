using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class GrantOverridesDelete : BaseDiabloTest
    {
        private StockIncentivePlan plan;
        private PerformanceCycleParameter cycle;
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            cycle = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(cycle);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Priority(2)]
        [TestCase(26750, AwardType.NQSO)]
        [TestCase(26751, AwardType.CPSUM)]
        [TestCase(26752, AwardType.CRSU)]
        [TestCase(26753, AwardType.CSAR)]
        [TestCase(26754, AwardType.ISO)]
        [TestCase(26755, AwardType.PNQ)]
        [TestCase(26756, AwardType.PSSB)]
        [TestCase(26757, AwardType.PSSM)]
        [TestCase(26758, AwardType.PSUB)]
        [TestCase(26759, AwardType.PSUM)]
        [TestCase(26760, AwardType.RSA)]
        [TestCase(26761, AwardType.RSP)]
        [TestCase(26762, AwardType.RSU)]
        [TestCase(26763, AwardType.SSAR)]
        public void GrantOverridesExpense(int TC, AwardType awardType)
        {
            var grantDate = DateTime.Now.AddYears(-1);
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, null, cycle.Id, grantDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetails = new GrantDetailsOverrides(Driver, award.AwardType, award.Id, SecuredPage);

            grantDetails.Load();
            var localGrantDate = grantDetails.GrantDateAsDateTime;

            grantDetails.AddExpense(localGrantDate.AddMonths(2), 100, 100, 100);
            Assert.That(grantDetails.ExpenseGrid.Count, Is.EqualTo(1));
            grantDetails.AddExpense(localGrantDate.AddMonths(4), 150, 150, 150);
            Assert.That(grantDetails.ExpenseGrid.Count, Is.EqualTo(2));
            grantDetails.AddExpense(localGrantDate.AddMonths(6), 200, 200, 200);
            Assert.That(grantDetails.ExpenseGrid.Count, Is.EqualTo(3));
            GrantDetailsActions.Save();
            grantDetails.Load();

            //Select two 
            Assert.That(grantDetails.ExpenseGrid.Count, Is.EqualTo(3));
            grantDetails.ExpenseGrid.SelectRow(0);
            grantDetails.ExpenseGrid.SelectRow(1);

            grantDetails.DeleteSelectedExpense();
            GrantDetailsActions.Save();
            grantDetails.Load();

            Assert.That(grantDetails.ExpenseGrid.Count, Is.EqualTo(1));
        }

        [Priority(2)]
        [TestCase(15780, AwardType.ISO)]
        [TestCase(15780, AwardType.NQSO)]
        [TestCase(15780, AwardType.PNQ)]
        [TestCase(15780, AwardType.SSAR)]
        [TestCase(15780, AwardType.CSAR)]
        public void GrantOverridesFairValue(int TC, AwardType awardType)
        {
            var grantDate = DateTime.Now.AddYears(-1);
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, null, cycle.Id, grantDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetails = new GrantDetailsOverrides(Driver, award.AwardType, award.Id, SecuredPage);

            grantDetails.Load();
            grantDetails.AddOptionFairValue(DateTime.Today.AddMonths(6), DateTime.Today.AddMonths(6), 100, 100, 100);
            Assert.That(grantDetails.FairValuesGrid, Has.Count.EqualTo(1));
            grantDetails.AddOptionFairValue(DateTime.Today.AddMonths(9), DateTime.Today.AddMonths(9), 150, 150, 150);
            Assert.That(grantDetails.FairValuesGrid, Has.Count.EqualTo(2));
            grantDetails.AddOptionFairValue(DateTime.Today, DateTime.Today, 200, 200, 200);
            Assert.That(grantDetails.FairValuesGrid, Has.Count.EqualTo(3));
            GrantDetailsActions.Save();
            grantDetails.Load();

            // TODO sort by date
            // Select 
            Assert.That(grantDetails.FairValuesGrid, Has.Count.EqualTo(3));
            grantDetails.FairValuesGrid.SelectRow(0);

            grantDetails.DeleteSelectedFairValue();
            GrantDetailsActions.Save();
            grantDetails.Load();

            Assert.That(grantDetails.FairValuesGrid, Has.Count.EqualTo(2));
        }

        [Priority(2)]
        [TestCase(15780, AwardType.ISO)]
        [TestCase(15780, AwardType.NQSO)]
        [TestCase(15780, AwardType.PNQ)]
        [TestCase(15780, AwardType.SSAR)]
        [TestCase(15780, AwardType.CSAR)]
        public void GrantOverridesForfeitureRate(int TC, AwardType awardType)
        {
            var grantDate = DateTime.Now.AddYears(-1);
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, null, cycle.Id, grantDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetails = new GrantDetailsOverrides(Driver, award.AwardType, award.Id, SecuredPage);

            grantDetails.Load();
            grantDetails.AddForfeitureRate(DateTime.Today.AddMonths(6), 100);
            Assert.That(grantDetails.ForfeitureRateGrid, Has.Count.EqualTo(1));
            grantDetails.AddForfeitureRate(DateTime.Today.AddMonths(9), 100);
            Assert.That(grantDetails.ForfeitureRateGrid, Has.Count.EqualTo(2));
            grantDetails.AddForfeitureRate(DateTime.Today, 100);
            Assert.That(grantDetails.ForfeitureRateGrid, Has.Count.EqualTo(3));
            GrantDetailsActions.Save();
            grantDetails.Load();

            // TODO sort by date
            // Select 
            Assert.That(grantDetails.ForfeitureRateGrid, Has.Count.EqualTo(3));
            grantDetails.ForfeitureRateGrid.SelectRow(0);

            grantDetails.DeleteSelectedForfeitureRates();
            GrantDetailsActions.Save();
            grantDetails.Load();

            Assert.That(grantDetails.ForfeitureRateGrid, Has.Count.EqualTo(2));
        }

        [Priority(2)]
        [TestCase(15780, AwardType.ISO)]
        [TestCase(15780, AwardType.NQSO)]
        [TestCase(15780, AwardType.PNQ)]
        [TestCase(15780, AwardType.SSAR)]
        [TestCase(15780, AwardType.CSAR)]
        public void GrantOverridesServicePeriod(int TC, AwardType awardType)
        {
            var grantDate = DateTime.Now.AddYears(-1);
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, null, cycle.Id, grantDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetails = new GrantDetailsOverrides(Driver, award.AwardType, award.Id, SecuredPage);

            grantDetails.Load();
            grantDetails.AddServicePeriodOverride(DateTime.Today.AddMonths(6), DateTime.Today.AddMonths(6), DateTime.Today.AddYears(1), false);
            Assert.That(grantDetails.ServicePeriodGrid, Has.Count.EqualTo(1));
            grantDetails.AddServicePeriodOverride(DateTime.Today.AddMonths(9), DateTime.Today.AddMonths(9), DateTime.Today.AddYears(1), false);
            Assert.That(grantDetails.ServicePeriodGrid, Has.Count.EqualTo(2));
            grantDetails.AddServicePeriodOverride(DateTime.Today, DateTime.Today, DateTime.Today.AddYears(1), false);
            Assert.That(grantDetails.ServicePeriodGrid, Has.Count.EqualTo(3));
            GrantDetailsActions.Save();
            grantDetails.Load();

            // TODO sort by date
            // Select 
            Assert.That(grantDetails.ServicePeriodGrid, Has.Count.EqualTo(3));
            grantDetails.ServicePeriodGrid.SelectRow(0);

            grantDetails.DeleteServicePeriods();
            GrantDetailsActions.Save();
            grantDetails.Load();

            Assert.That(grantDetails.ServicePeriodGrid, Has.Count.EqualTo(2));
        }
    }
}
