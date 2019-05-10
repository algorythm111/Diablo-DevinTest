using EM.Tests.Core;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.PerformanceCycles;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Utilities
{
    public class PerformanceCycleMisc : BaseDiabloTest
    {
        /// <summary>
        /// Create performance cycle parameters - cycle start=grant date	
        /// Choose plan(s)
        /// Set cycle measurement start date to the grant date
        /// Add cycles and metrics cycles and metrics must each  total 100
        /// Enter min and max factors.Min 0 max 200	min less than max and not equal
        /// Save
        /// </summary>
        [Test]
        [Priority(1)]
        public void CreatePerformanceCycleParametersCycleStartGrantDate_TC16164()
        {
            DashboardPage.Load();
            var page = NewPerformanceCycle.Load();
            page.SelectPlan(TestData.PlanName.OptionPlan);
            page.EnterScheduleName(GetNextName());
            page.CycleMeasurement.Select();

            page.AddSegment("1", "Month(s)", "50");
            page.AddMetric("Lorem", "50", "0", "200");
            var alert = NewPerformanceCycleActions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Percentage of Granted Shares and Percentage of Cycle Shares must be 100%"));

            page.AddSegment("1", "Year(s)", "50");
            alert = NewPerformanceCycleActions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Percentage of Granted Shares and Percentage of Cycle Shares must be 100%"));

            page.AddMetric("Lorem", "50", "100", "0");
            alert = NewPerformanceCycleActions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Minimum Performance Factor must be less than Maximum Performance Factor"));
        }

        /// <summary>
        /// Create performance cycle parameters - user defined start date	
        /// Choose plan(s)
        /// Performance Cycle Start Date    only used to drive the cycle end date
        /// Add cycles and metrics cycles and metrics must each total 100
        /// Enter min and max factors.Min 0 max 200	min less than max and not equal
        /// Save
        /// </summary>
        [Test]
        [Priority(1)]
        public void CreatePerformanceCycleParametersUserDefinedStartDate_TC16165()
        {
            DashboardPage.Load();
            var page = NewPerformanceCycle.Load();
            page.SelectPlan(TestData.PlanName.OptionPlan);
            page.EnterScheduleName(GetNextName());
            page.PerfcycleStartDate.Select();
            page.SetCycleStartDate(DiabloHelper.Today());

            page.AddSegment("1", "Month(s)", "50");
            page.AddMetric("Lorem", "50", "0", "200");
            var alert = NewPerformanceCycleActions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Percentage of Granted Shares and Percentage of Cycle Shares must be 100%"));

            page.AddSegment("1", "Year(s)", "50");
            alert = NewPerformanceCycleActions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Percentage of Granted Shares and Percentage of Cycle Shares must be 100%"));

            page.AddMetric("Lorem", "50", "100", "0");
            alert = NewPerformanceCycleActions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Minimum Performance Factor must be less than Maximum Performance Factor"));
        }

        [Test]
        [Priority(2)]
        public void PerformanceCycleListPageColumns_TC18487()
        {
            var expectedHeaders = new[]
            {
                PerformanceCyclesList.Column.ScheduleNumber,
                PerformanceCyclesList.Column.Type,
                PerformanceCyclesList.Column.ScheduleName,
                PerformanceCyclesList.Column.GrantDateUsedForCycleStartDate,
                PerformanceCyclesList.Column.CycleStartDate,
            };

            DashboardPage.Load();
            PerformanceCyclesList.Reload();
            Assert.That(PerformanceCyclesList.Grid.Headers, Is.EquivalentTo(expectedHeaders));
        }
    }
}
