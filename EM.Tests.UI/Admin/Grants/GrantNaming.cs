using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class GrantNaming : BaseDiabloTest
    {
        StockIncentivePlan plan;
        PerformanceCycleParameter performanceCycleParameter;
        EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            const int securityId = TestData.SecurityId.OptionShares;
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, securityId);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            performanceCycleParameter = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            performanceCycleParameter.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(performanceCycleParameter);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Priority(2)]
        [TestCase(19673, AwardType.NQSO, "2001", "ABC", "-XYZ1")]
        [TestCase(19674, AwardType.NQSO, "2001", "ABC", "-NQSO")]
        [TestCase(19675, AwardType.ISO, "2001", "ABC", "-ISO1")]
        [TestCase(19676, AwardType.PNQ, "2001", "ABC", "-PNQ1")]
        [TestCase(19677, AwardType.SSAR, "2001", "ABC", "-SSAR")]
        [TestCase(19678, AwardType.CSAR, "2001", "ABC", "-CSAR")]
        public void GrantNamingAtPlanLevel(int TC, AwardType awardType, string number, string prefix, string suffix)
        {
            // Edit plan
            var plan = new PlanDetailsGeneral(Driver, this.plan.Id.ToString(), SecuredPage).Load();
            plan.ClearGrantNamingBox();
            plan.EnterPlanPrefix(prefix);
            plan.EnterPlanNumber(number);
            plan.EnterPlanSuffix(suffix);
            PlanDetailsActions.Save();

            // Create grant
            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                Plan = this.plan.PlanName,
                EquityHolderCode = equityHolder.EquityHolderCode,
                PerformanceCycle = performanceCycleParameter.CycleScheduleName,
            };
            grantManager.Create(awardType);

            // Open grant and assert
            var page = grantManager.Open();
            Assert.That(page.Prefix, Is.EqualTo(prefix));
            Assert.That(page.Suffix, Is.EqualTo(suffix));
            Assume.That(page.GrantNumber, Is.EqualTo(number),
                "Bug 31206:UX - Grant Number from plan level is being ignored; " +
                "Bug 26732:UX - ISO grant number does not match plan's Grant Naming settings");
        }
    }
}
