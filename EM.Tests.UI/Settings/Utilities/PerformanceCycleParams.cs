using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.PerformanceCycles;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Settings.Utilities
{
    public class PerformanceCycleParams : BaseDiabloTest
    {
        string scheduleName;

        [SetUp]
        public void SetUp()
        {
            scheduleName = StaticRandom.GetString();
        }

        [TearDown]
        public void TearDown()
        {
            /*
            dashboardPage.Load();
            perfCyclesListPage.Load().grid.FilterBy("SCHEDULE NAME", scheduleName);
            if (perfCyclesListPage.grid.Count > 0)
            {
                perfCyclesListPage.grid.SelectAll();
                perfCycleListActions.DeleteSelectedAndConfirm();
            }*/
        }

        // TODO ASK difference between TC16164
        //[Fact]
        //public void TC16144() { }

        // TODO ASK difference between TC16165
        //[Fact]
        //public void TC16145() { }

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
            page.ScheduleName = scheduleName;
            page.CycleManagementFromGrantDate = true;

            page.AddPerformanceCycleSegment("1", "Month(s)", "50");
            page.AddPerformanceMetricParams("Lorem", "50", "0", "200");
            var alert = NewPerformanceCycleActions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Percentage of Granted Shares and Percentage of Cycle Shares must be 100%"));

            page.AddPerformanceCycleSegment("1", "Year(s)", "50");
            alert = NewPerformanceCycleActions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Percentage of Granted Shares and Percentage of Cycle Shares must be 100%"));

            page.AddPerformanceMetricParams("Lorem", "50", "100", "0");
            alert = NewPerformanceCycleActions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Minimum Performance Factor must be less than Maximum Performance Factor"));

            //perfCycleCreateActions.SaveAndExit();
            //TODO Save cycle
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
            page.ScheduleName = scheduleName;
            page.CycleManagementFromDefinedDate = true;
            page.SetCycleStartDate(DiabloHelper.Today());

            page.AddPerformanceCycleSegment("1", "Month(s)", "50");
            page.AddPerformanceMetricParams("Lorem", "50", "0", "200");
            var alert = NewPerformanceCycleActions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Percentage of Granted Shares and Percentage of Cycle Shares must be 100%"));

            page.AddPerformanceCycleSegment("1", "Year(s)", "50");
            alert = NewPerformanceCycleActions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Percentage of Granted Shares and Percentage of Cycle Shares must be 100%"));

            page.AddPerformanceMetricParams("Lorem", "50", "100", "0");
            alert = NewPerformanceCycleActions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Minimum Performance Factor must be less than Maximum Performance Factor"));
        }
    }
}
