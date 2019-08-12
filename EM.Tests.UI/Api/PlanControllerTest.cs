using EM.BusinessLogic.Plans;
using EM.Entities.Results;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.Smoke)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class PlanControllerTest : BaseEmTest
    {
        private int securityId;

        public PlanControllerTest() : base(EnvironmentManager.Instance.CompanyId) { }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            if (EnvironmentManager.Instance.IsBaml)
                securityId = FixtureEntityBin.Security.BusinessObject.Id;
            else
                securityId = TestData.SecurityId.OptionShares;
        }

        [Test]
        public void Api_PlanController_GetPlanList()
        {
            var plans = ApiClient.GetPlanList();
            Assert.That(plans.Select(x => x.Id), Is.All.GreaterThan(0));
        }

        [Test]
        public void Api_PlanController_GetPlanNamesList()
        {
            var plans = ApiClient.GetPlanNamesList();
            Assert.That(plans, Is.All.Not.Empty);
        }

        [Test]
        public void Api_PlanController_CreateAndDeletePlan()
        {
            // Create a plan.
            StockIncentivePlan plan = PlanFactory.CreateStockIncentivePlan(EnvironmentManager.Instance.CompanyId, securityId);
            plan.PlanName = "TestApiClient_" + StaticRandom.GetString();
            SavePlanResult creationResult = ApiClient.CreatePlan(plan);
            Assert.True(creationResult.Successful);

            // Retrieve the list of plan names and verify that the newly created plan is in it.
            List<string> names = ApiClient.GetPlanNamesList();
            Assert.That(names, Does.Contain(plan.PlanName));

            // Retrieve the plan by id and verify that the name is correct.
            StockIncentivePlan receivedPlan = ApiClient.GetPlan(creationResult.CreatedPlanId);
            Assert.That(receivedPlan.PlanName, Is.EqualTo(plan.PlanName));

            // Delete the plan.
            SaveResult deletionResult = ApiClient.DeletePlan(creationResult.CreatedPlanId);
            Assert.True(deletionResult.Successful);

            // Retrieve the list of plan names again and verify that the deleted plan is not in it.
            names = ApiClient.GetPlanNamesList();
            Assert.That(names, Does.Not.Contain(plan.PlanName));
        }

        [Test]
        public void Api_PlanController_UpdatePlan()
        {
            StockIncentivePlan plan = PlanFactory.CreateStockIncentivePlan(EnvironmentManager.Instance.CompanyId, securityId);
            plan.PlanName = "TestApiClient_" + StaticRandom.GetString();
            SavePlanResult creationResult = ApiClient.CreatePlan(plan);
            Assert.True(creationResult.Successful);

            int planId = creationResult.CreatedPlanId;
            StockIncentivePlan updatedPlan = ApiClient.GetPlan(planId);
            Assert.That(updatedPlan.PlanName, Is.EqualTo(plan.PlanName));

            updatedPlan.PlanName = "TestApiClient_" + StaticRandom.GetString();
            SaveResult updateResult = ApiClient.UpdatePlan(updatedPlan);
            Assert.True(updateResult.Successful);

            StockIncentivePlan receivedPlan = ApiClient.GetPlan(planId);
            Assert.That(receivedPlan.PlanName, Is.EqualTo(updatedPlan.PlanName));

            SaveResult deletionResult = ApiClient.DeletePlan(planId);
            Assert.True(deletionResult.Successful);
        }
    }
}
