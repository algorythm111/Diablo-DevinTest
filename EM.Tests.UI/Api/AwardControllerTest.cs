using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Equityholders;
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
    public class AwardControllerTest : BaseWebDriverTest
    {
        private EquityHolder equityHolder;

        public AwardControllerTest()
            : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Test]
        public void Api_AwardController_GetAllAwards()
        {
            var awards = ApiClient.GetAllAwards();
            Assert.That(awards, Is.Not.Empty);
            Assert.That(awards.Select(x => x.Id), Is.All.GreaterThan(0));
        }

        [Test]
        public void Api_AwardController_GetAllAwardsWithPlanFilter()
        {
            const string planName = TestData.PlanName.OptionPlan;
            var filters = new Dictionary<string, List<string>>
            {
                { "PlanName", new List<string> { planName } }
            };

            var optionPlanAwards = ApiClient.GetAllAwards(filters);
            Assert.That(optionPlanAwards, Is.Not.Empty);
            Assert.That(optionPlanAwards.Select(x => x.PlanName), Is.All.EqualTo(planName));
        }

        [TestCase(AwardType.CPSUB)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSP)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.SSAR)]
        public void Api_AwardController_CreateAndActivateAward(AwardType awardType)
        {
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
        }

        [Test]
        public void Api_AwardController_CreateAndDeletePerformanceCycleParameter()
        {
            PerformanceCycleParameter performanceCycle = PerformanceCycleFactory.PerformanceCycle(TestData.PlanId.OptionPlan, TestData.PlanName.OptionPlan);
            performanceCycle.CycleScheduleName = "TestApiClient_" + StaticRandom.GetString();
            SaveResult creationResult = ApiClient.CreatePerformanceCycleParameter(performanceCycle);
            Assert.True(creationResult.Successful);
            Assert.That(creationResult.CreatedIds, Has.Exactly(1).Items);

            var names = ApiClient.GetPerformanceCycleParameters().Select(s => s.CycleScheduleName);
            Assert.That(names, Does.Contain(performanceCycle.CycleScheduleName));

            var id = creationResult.CreatedIds.First();
            SaveResult deletionResult = ApiClient.DeletePerformanceCycleParameter(id);
            Assert.True(deletionResult.Successful);

            names = ApiClient.GetPerformanceCycleParameters().Select(s => s.CycleScheduleName);
            Assert.That(names, Does.Not.Contain(performanceCycle.CycleScheduleName));
        }

        [Test]
        public void Api_AwardController_UpdatePerformanceCycleParameter()
        {
            int maximumPerformanceFactor1 = 200;
            int maximumPerformanceFactor2 = 300;

            PerformanceCycleParameter performanceCycle = PerformanceCycleFactory.PerformanceCycle(TestData.PlanId.OptionPlan, TestData.PlanName.OptionPlan);
            performanceCycle.CycleScheduleName = "TestApiClient_" + StaticRandom.GetString();
            performanceCycle.PerformanceCycleSegments[0].PerformanceMetricSegments[0].MaximumPerformanceFactor = maximumPerformanceFactor1;
            SaveResult creationResult = ApiClient.CreatePerformanceCycleParameter(performanceCycle);
            Assert.True(creationResult.Successful);
            Assert.That(creationResult.CreatedIds, Has.Exactly(1).Items);

            var id = creationResult.CreatedIds.First();
            PerformanceCycleParameter updatedPerformanceCycle = ApiClient.GetPerformanceCycleParameter(id);
            Assert.That(updatedPerformanceCycle.CycleScheduleName, Is.EqualTo(performanceCycle.CycleScheduleName));

            updatedPerformanceCycle.PerformanceCycleSegments[0].PerformanceMetricSegments[0].MaximumPerformanceFactor = maximumPerformanceFactor2;
            SaveResult updateResult = ApiClient.UpdatePerformanceCycleParameter(updatedPerformanceCycle);
            Assert.True(updateResult.Successful);

            PerformanceCycleParameter receivedPerformanceCycle = ApiClient.GetPerformanceCycleParameter(id);
            Assert.That(receivedPerformanceCycle.PerformanceCycleSegments[0].PerformanceMetricSegments[0].MaximumPerformanceFactor, Is.EqualTo(maximumPerformanceFactor2));

            SaveResult deletionResult = ApiClient.DeletePerformanceCycleParameter(id);
            Assert.True(deletionResult.Successful);
        }

        [Test]
        public void Api_AwardController_CreateAndDeleteVestingTemplate()
        {
            VestingTemplate vestingTemplate = new VestingTemplate
            {
                ScheduleName = "TestApiClient_" + StaticRandom.GetString()
            };
            vestingTemplate.VestingTemplateSegments.Add(new VestingTemplateSegment()
            {
                SegmentNumber = 1,
                PeriodicUnits = 1,
                PeriodicUnitType = CommonDateType.Years,
                VestFrequency = VestFrequency.OnceAtEnd,
                VestingPercent = 100
            });

            SaveResult creationResult = ApiClient.SaveVestingTemplate(vestingTemplate, false);
            Assert.True(creationResult.Successful);
            Assert.That(creationResult.CreatedIds, Has.Exactly(1).Items);

            var names = ApiClient.GetVestingTemplates().Select(s => s.ScheduleName);
            Assert.That(names, Does.Contain(vestingTemplate.ScheduleName));

            var id = creationResult.CreatedIds.First();
            SaveResult deletionResult = ApiClient.DeleteVestingTemplate(id);
            Assert.True(deletionResult.Successful);

            names = ApiClient.GetVestingTemplates().Select(s => s.ScheduleName);
            Assert.That(names, Does.Not.Contain(vestingTemplate.ScheduleName));
        }
    }
}
