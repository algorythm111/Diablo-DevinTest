using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Utilities
{
    public class PerformanceCycleDelete : BaseDiabloTest
    {
        /// <summary>
        /// List Page Delete Selected
        /// 
        /// List Page	
        /// Select Quarterly Corporal Punishments
        /// Actions Delete Selected
        /// List Page no longer Shows 
        /// 
        /// Verify in List Page
        /// </summary>
        [Test]
        [Priority(1)]
        public void CanDeleteExistingPerfCycle_TC20114()
        {
            var cycle = PerformanceCycleFactory.PerformanceCycle(TestData.PlanId.OptionPlan, TestData.PlanName.OptionPlan);
            cycle.CycleScheduleName = GetNextName();
            ApiClient.CreatePerformanceCycleParameter(cycle).CheckSuccess();

            PerformanceCyclesList.Load().FilterByName(cycle.CycleScheduleName).SelectByName(cycle.CycleScheduleName);
            var list = PerformanceCyclesListActions.DeleteSelectedAndConfirm();
            list.FilterByName(cycle.CycleScheduleName);
            Assert.That(list.Grid.Count, Is.Zero);
        }
    }
}
