using EM.BusinessLogic.Awards;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.PerformanceCycles;
using EM.Tests.UI.TestBase;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Utilities
{
    public class PerformanceCycleEdit : BaseDiabloTest
    {
        PerformanceCycleParameter PerformanceCycleParameter;
        PerformanceCyclesDetails performanceCyclesDetails;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            PerformanceCycleParameter = PerformanceCycleFactory.PerformanceCycle(TestData.PlanId.OptionPlan, TestData.PlanName.OptionPlan);
            PerformanceCycleParameter.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(PerformanceCycleParameter);
        }

        [SetUp]
        public void SetUp()
        {
            performanceCyclesDetails = new PerformanceCyclesDetails(Driver, SecuredPage, PerformanceCycleParameter.Id);
        }

        /// <summary>
        /// Applies filters to columns and verifies correct by checking values in first item's detail page
        /// </summary>
        [Test]
        [Priority(1)]
        public void ApplyFiltersTest_TC18488()
        {
            var scheduleName = PerformanceCycleParameter.CycleScheduleName;

            var page = PerformanceCyclesList.Load().FilterAndOpen(PerformanceCyclesList.Column.ScheduleName, scheduleName);
            Assert.That(page.CycleScheduleName, Is.EqualTo(scheduleName));
        }

        [Test]
        [Priority(1)]
        public void SaveMaxPerfFactor9999_TC18850()
        {
            var factor = 9999;

            performanceCyclesDetails.Load().Segments.First().EnterMaxFactor(factor);
            PerformanceCycleDetailsActions.SaveAndExit();

            var segment = performanceCyclesDetails.Load().Segments.First();
            Assert.That(segment.MaxFactorAsDecimal, Is.EqualTo(factor));
        }
    }
}
