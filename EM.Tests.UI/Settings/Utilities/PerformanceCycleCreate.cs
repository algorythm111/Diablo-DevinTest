using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.PerformanceCycles;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Utilities
{
    public class PerformanceCycleCreate : BaseDiabloTest
    {
        string scheduleName;

        [SetUp]
        public void SetUp()
        {
            scheduleName = GetNextName();
        }

        [TearDown]
        public void TearDown()
        {
            var cycles = ApiClient.GetPerformanceCycleParameters().Where(x => x.CycleScheduleName == scheduleName);
            if (cycles.Any())
            {
                ApiClient.DeletePerformanceCycleParameter(cycles.Single().Id).CheckSuccess();
            }
        }

        [Test]
        [Priority(2)]
        public void PerformanceCycleCreateWithPerfcycleStartDate_TC16144()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock, GetNextName());
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            NewPerformanceCycle.Reload();
            NewPerformanceCycle.SelectPlan(plan.PlanName);
            NewPerformanceCycle.EnterScheduleName(scheduleName);
            NewPerformanceCycle.CycleMeasurement.Select();
            NewPerformanceCycle.AddSegment(1, CommonDateType.Months, 33);
            NewPerformanceCycle.AddSegment(1, CommonDateType.Months, 33);
            NewPerformanceCycle.AddSegment(1, CommonDateType.Months, 34);
            NewPerformanceCycle.AddMetric(GetNextName(), 100, 50, 150);
            PerformanceCycleDetailsActions.Save();
        }

        [Test]
        [Priority(2)]
        public void PerformanceCycleCreateWithCycleMeasurement_TC16145()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock, GetNextName());
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            NewPerformanceCycle.Reload();
            NewPerformanceCycle.SelectPlan(plan.PlanName);
            NewPerformanceCycle.EnterScheduleName(scheduleName);
            NewPerformanceCycle.PerfcycleStartDate.Select();
            NewPerformanceCycle.EnterStartDate(DateTime.Today);
            NewPerformanceCycle.AddSegment(1, CommonDateType.Months, 33);
            NewPerformanceCycle.AddSegment(1, CommonDateType.Months, 33);
            NewPerformanceCycle.AddSegment(1, CommonDateType.Months, 34);
            NewPerformanceCycle.AddMetric(GetNextName(), 100, 50, 150);
            PerformanceCycleDetailsActions.Save();
        }

        /// <summary>
        /// Verifies a new schedule is added
        /// </summary>
        [Test]
        [Priority(2)]
        public void PerformanceCycleAddNew_TC18489()
        {
            var plan = TestData.PlanName.OptionPlan;
            var metricName = GetNextName();
            var timePeriod = 500;
            var percentage = 100;
            var minFactor = 1;
            var maxFactor = 10;
            var commonDateType = CommonDateType.Years;

            NewPerformanceCycle.Reload();
            NewPerformanceCycle.EnterScheduleName(scheduleName);
            NewPerformanceCycle.SelectPlan(plan);
            NewPerformanceCycle.AddSegment(timePeriod, commonDateType, percentage);
            NewPerformanceCycle.AddMetric(metricName, percentage, minFactor, maxFactor);
            PerformanceCycleDetailsActions.SaveAndExit();

            PerformanceCyclesList.Load();
            var details = PerformanceCyclesList.Open(scheduleName);

            Assert.Multiple(() =>
            {
                Assert.That(details.CycleScheduleName, Is.EqualTo(scheduleName));
                Assert.That(details.AppliesToPlans, Has.One.Items.And.One.EqualTo(plan));
                Assert.That(details.Segments, Has.One.Items);
                var segment = details.Segments.Single();
                Assert.That(segment.CycleNumberAsInt, Is.EqualTo(1));
                Assert.That(segment.MetricNumberAsInt, Is.EqualTo(1));
                Assert.That(segment.TimePeriod, Contains.Substring(timePeriod.ToString()));
                Assert.That(segment.GrantedSharesAsDecimal, Is.EqualTo(percentage));
                Assert.That(segment.MetricName, Is.EqualTo(metricName));
                Assert.That(segment.SegmentSharesAsDecimal, Is.EqualTo(percentage));
                Assert.That(segment.MinFactorAsDecimal, Is.EqualTo(minFactor));
                Assert.That(segment.MaxFactorAsDecimal, Is.EqualTo(maxFactor));
            });
        }

        /// <summary>
        /// Verifies users can update an existing schedule
        /// </summary>
        [Test]
        [Priority(2)]
        public void PerformanceCycleUpdateExisting_TC18490()
        {
            var plan = TestData.PlanName.OptionPlan;
            var metricName = GetNextName();
            var timePeriod = 500;
            var percentage = 100;
            var minFactor = 1;
            var maxFactor = 10;
            var commonDateType = CommonDateType.Years;
            var newMinFactor = 100;
            var newMaxFactor = 200;

            NewPerformanceCycle.Reload();
            NewPerformanceCycle.SelectPlan(plan);
            NewPerformanceCycle.EnterScheduleName(scheduleName);
            NewPerformanceCycle.AddSegment(timePeriod, commonDateType, percentage);
            NewPerformanceCycle.AddMetric(metricName, percentage, minFactor, maxFactor);
            PerformanceCycleDetailsActions.SaveAndExit();

            var detailPage = PerformanceCyclesList.Load().Open(scheduleName);
            var segment = detailPage.Segments.Single();
            segment.EnterMinFactor(newMinFactor);
            segment.EnterMaxFactor(newMaxFactor);
            PerformanceCycleDetailsActions.SaveAndExit();

            detailPage = PerformanceCyclesList.Load().Open(scheduleName);
            segment = detailPage.Segments.Single();
            Assert.That(segment.MinFactorAsDecimal, Is.EqualTo(newMinFactor));
            Assert.That(segment.MaxFactorAsDecimal, Is.EqualTo(newMaxFactor));
        }

        /// <summary>
        /// Verifies that duplicate schedule names are not permitted
        /// </summary>
        [Test]
        [Priority(2)]
        public void PerformanceCycleDuplicateScheduleNamesNotPermitted_TC18491()
        {
            var plan = TestData.PlanName.OptionPlan;
            var metricName = GetNextName();
            var timePeriod = 500;
            var percentage = 100;
            var minFactor = 1;
            var maxFactor = 10;
            var commonDateType = CommonDateType.Years;

            NewPerformanceCycle.Reload();
            NewPerformanceCycle.SelectPlan(plan);
            NewPerformanceCycle.EnterScheduleName(scheduleName);
            NewPerformanceCycle.AddSegment(timePeriod, commonDateType, percentage);
            NewPerformanceCycle.AddMetric(metricName, percentage, minFactor, maxFactor);
            PerformanceCycleDetailsActions.SaveAndExit();

            // Verify duplicates not permitted
            NewPerformanceCycle.Load();
            NewPerformanceCycle.SelectPlan(plan);
            NewPerformanceCycle.EnterScheduleName(scheduleName);
            NewPerformanceCycle.AddSegment(timePeriod, commonDateType, percentage);
            NewPerformanceCycle.AddMetric(metricName, percentage, minFactor, maxFactor);

            var alert = PerformanceCycleDetailsActions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Duplicate Schedule Name"));
        }

        [Test]
        [Priority(2)]
        public void PerformanceCycleSelectAllCheckBoxClearedOnDelete_TC18492()
        {
            var plan = TestData.PlanName.OptionPlan;
            var metricName = GetNextName();
            var timePeriod = 500;
            var percentage = 100;
            var minFactor = 1;
            var maxFactor = 10;
            var commonDateType = CommonDateType.Years;

            NewPerformanceCycle.Reload();
            NewPerformanceCycle.SelectPlan(plan);
            NewPerformanceCycle.EnterScheduleName(scheduleName);
            NewPerformanceCycle.AddSegment(timePeriod, commonDateType, percentage);
            NewPerformanceCycle.AddMetric(metricName, percentage, minFactor, maxFactor);
            PerformanceCycleDetailsActions.SaveAndExit();

            PerformanceCyclesList.Load();
            PerformanceCyclesList.Grid.FilterBy(PerformanceCyclesList.Column.ScheduleName, scheduleName);
            PerformanceCyclesList.Grid.SelectAll();
            PerformanceCyclesListActions.DeleteSelectedAndConfirm();
            Assert.That(PerformanceCyclesList.Grid.IsAllSelected, Is.False);
        }

        [Test]
        [Priority(2)]
        public void PerformanceCycleStartDateOnListPage_TC24303()
        {
            var performanceCycle = PerformanceCycleFactory.PerformanceCycle(TestData.PlanId.OptionPlan, TestData.PlanName.OptionPlan);
            performanceCycle.CycleStartDate = new DateTime(2016, 8, 12);
            performanceCycle.UseGrantDateForCycleStartFlag = "N";
            performanceCycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(performanceCycle);

            PerformanceCyclesList.Reload();
            PerformanceCyclesList.Grid.FilterReset(PerformanceCyclesList.Column.ScheduleName, performanceCycle.CycleScheduleName);
            var date = PerformanceCyclesList.Grid.GetRow(0)[PerformanceCyclesList.Column.CycleStartDate];
            Assert.That(date, Is.Not.Empty);
            Assert.That(DiabloHelper.ParseDate(date), Is.EqualTo(performanceCycle.CycleStartDate));
        }
    }
}
