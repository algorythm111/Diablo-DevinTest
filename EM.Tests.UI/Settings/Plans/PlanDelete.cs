using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Settings.Plans;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Collections.Generic;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Plans
{
    public class PlanDelete : BaseDiabloTest
    {
        [Test]
        [Priority(1)]
        public void PlanDelete_TC32413()
        {
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.Id = ApiClient.CreatePlan(plan).CreatedPlanId;

            PlansList.Reload();
            PlansList.Grid.FilterReset(PlansList.Column.PlanName, plan.PlanName);
            var selected = PlansList.Grid.SelectAllWhereEquals(PlansList.Column.PlanName, plan.PlanName);
            Assert.That(selected, Is.EqualTo(1));
            var list = PlansListActions.DeleteSelectedAndConfirm();

            list.Grid.FilterReset(PlansList.Column.PlanName, plan.PlanName);
            Assert.That(list.Grid.Count, Is.Zero);
        }

        [Test]
        [Priority(1)]
        public void PlanCannotDeleteWithAssignedGrants_TC32413()
        {
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateNQSO(FixtureEntityBin.EquityHolder.BusinessObject.Id, plan.Id);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award);

            var filter = new Dictionary<string, string[]>()
            {
                { PlansList.Column.PlanName, new[] { plan.PlanName }}
            };

            PlansList.Reload();
            PlansList.Grid.FilterReset(filter);
            Assert.That(PlansList.Grid, Has.Count.EqualTo(1));
            var selected = PlansList.Grid.SelectAllWhereEquals(PlansList.Column.PlanName, plan.PlanName);
            Assert.That(selected, Is.EqualTo(1));
            var alert = PlansListActions.DeleteSelectedExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Cannot delete a plan with assigned grants/awards"));

            PlansList.Reload();
            PlansList.Grid.FilterReset(filter);
            Assert.That(PlansList.Grid, Has.Count.EqualTo(1));
        }

        [Test]
        [Priority(1)]
        public void PlanDeleteAfterRemovingAssignedGrants_TC32413()
        {
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.Id = ApiClient.CreatePlan(plan).CreatedPlanId;

            var award = AwardFactory.CreateNQSO(FixtureEntityBin.EquityHolder.BusinessObject.Id, planId: plan.Id);
            award.AwardNumber = GetNextName();
            award = ApiClient.CreateAndGetAward(award);

            GrantsList.Reload();
            GrantsList.Grid.FilterReset(GrantsList.Column.GrantNumber, award.AwardNumber);
            GrantsList.Grid.SelectAllWhereEquals(GrantsList.Column.GrantNumber, award.AwardNumber);
            GrantsListActions.DeleteSelectedAndConfirm();

            PlansList.Load();
            PlansList.Grid.FilterReset(PlansList.Column.PlanName, plan.PlanName);
            var selected = PlansList.Grid.SelectAllWhereEquals(PlansList.Column.PlanName, plan.PlanName);
            Assert.That(selected, Is.EqualTo(1));
            var list = PlansListActions.DeleteSelectedAndConfirm();

            list.Grid.FilterReset(PlansList.Column.PlanName, plan.PlanName);
            Assert.That(list.Grid.Count, Is.Zero);
        }
    }
}
