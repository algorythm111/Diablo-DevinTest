using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;

namespace EM.Tests.UI.Integrations
{
    public class PerfCycleTransactCpsub : BaseDiabloTest
    {
        PerformanceCycleParameter perfCycle1;
        PerformanceCycleParameter perfCycle2;

        EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var segment1 = new PerformanceCycleSegment
            {
                CycleNumber = 1,
                Time = 4,
                Unit = "Quarter(s)",
                PercentSharesGranted = 25
            };
            var segment2 = new PerformanceCycleSegment
            {
                CycleNumber = 2,
                Time = 4,
                Unit = "Quarter(s)",
                PercentSharesGranted = 25
            };
            var segment3 = new PerformanceCycleSegment
            {
                CycleNumber = 3,
                Time = 4,
                Unit = "Quarter(s)",
                PercentSharesGranted = 25
            };
            var segment4 = new PerformanceCycleSegment
            {
                CycleNumber = 4,
                Time = 4,
                Unit = "Quarter(s)",
                PercentSharesGranted = 25
            };
            var metricA1 = new PerformanceMetricSegment
            {
                MetricNumber = 1,
                MetricName = "Goal A",
                PercentOfCycleSegmentShares = 60,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 210
            };
            var metricB1 = new PerformanceMetricSegment
            {
                MetricNumber = 2,
                MetricName = "Goal B",
                PercentOfCycleSegmentShares = 40,
                MinimumPerformanceFactor = 50,
                MaximumPerformanceFactor = 250
            };
            var metricA2 = new PerformanceMetricSegment
            {
                MetricNumber = 1,
                MetricName = "Goal A",
                PercentOfCycleSegmentShares = 60,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 210
            };
            var metricB2 = new PerformanceMetricSegment
            {
                MetricNumber = 2,
                MetricName = "Goal B",
                PercentOfCycleSegmentShares = 40,
                MinimumPerformanceFactor = 50,
                MaximumPerformanceFactor = 250
            };
            var metricA3 = new PerformanceMetricSegment
            {
                MetricNumber = 1,
                MetricName = "Goal A",
                PercentOfCycleSegmentShares = 60,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 210
            };
            var metricB3 = new PerformanceMetricSegment
            {
                MetricNumber = 2,
                MetricName = "Goal B",
                PercentOfCycleSegmentShares = 40,
                MinimumPerformanceFactor = 50,
                MaximumPerformanceFactor = 250
            };
            var metricA4 = new PerformanceMetricSegment
            {
                MetricNumber = 1,
                MetricName = "Goal A",
                PercentOfCycleSegmentShares = 60,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 210
            };
            var metricB4 = new PerformanceMetricSegment
            {
                MetricNumber = 2,
                MetricName = "Goal B",
                PercentOfCycleSegmentShares = 40,
                MinimumPerformanceFactor = 50,
                MaximumPerformanceFactor = 250
            };

            string uniqueNamePart = StaticRandom.GetString();

            var plan = ApiClient.GetPlan(TestData.PlanId.OptionPlan);
            perfCycle1 = new PerformanceCycleParameter()
            {
                PerformanceAwardType = PerformanceAwardType.Banking,
                CycleScheduleName = "PC1DB_" + uniqueNamePart,
                UseGrantDateForCycleStartFlag = "Y"
            };
            perfCycle1.StockOptionPlans.Add(plan.Id, plan.PlanName);
            perfCycle1.PerformanceCycleSegments.Add(segment1);
            perfCycle1.PerformanceCycleSegments.Add(segment2);
            perfCycle1.PerformanceCycleSegments.Add(segment3);
            perfCycle1.PerformanceCycleSegments.Add(segment4);
            perfCycle1.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(metricA1);
            perfCycle1.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(metricB1);
            perfCycle1.PerformanceCycleSegments[1].PerformanceMetricSegments.Add(metricA2);
            perfCycle1.PerformanceCycleSegments[1].PerformanceMetricSegments.Add(metricB2);
            perfCycle1.PerformanceCycleSegments[2].PerformanceMetricSegments.Add(metricA3);
            perfCycle1.PerformanceCycleSegments[2].PerformanceMetricSegments.Add(metricB3);
            perfCycle1.PerformanceCycleSegments[3].PerformanceMetricSegments.Add(metricA4);
            perfCycle1.PerformanceCycleSegments[3].PerformanceMetricSegments.Add(metricB4);
            perfCycle1.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(perfCycle1);

            var segment12 = new PerformanceCycleSegment
            {
                CycleNumber = 1,
                Time = 4,
                Unit = "Quarter(s)",
                PercentSharesGranted = 25
            };
            var segment22 = new PerformanceCycleSegment
            {
                CycleNumber = 2,
                Time = 4,
                Unit = "Quarter(s)",
                PercentSharesGranted = 25
            };
            var segment32 = new PerformanceCycleSegment
            {
                CycleNumber = 3,
                Time = 4,
                Unit = "Quarter(s)",
                PercentSharesGranted = 25
            };
            var segment42 = new PerformanceCycleSegment
            {
                CycleNumber = 4,
                Time = 4,
                Unit = "Quarter(s)",
                PercentSharesGranted = 25
            };
            var metricA12 = new PerformanceMetricSegment
            {
                MetricNumber = 1,
                MetricName = "Goal A",
                PercentOfCycleSegmentShares = 60,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 210
            };
            var metricB12 = new PerformanceMetricSegment
            {
                MetricNumber = 2,
                MetricName = "Goal B",
                PercentOfCycleSegmentShares = 40,
                MinimumPerformanceFactor = 50,
                MaximumPerformanceFactor = 250
            };
            var metricA22 = new PerformanceMetricSegment
            {
                MetricNumber = 1,
                MetricName = "Goal A",
                PercentOfCycleSegmentShares = 60,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 210
            };
            var metricB22 = new PerformanceMetricSegment
            {
                MetricNumber = 2,
                MetricName = "Goal B",
                PercentOfCycleSegmentShares = 40,
                MinimumPerformanceFactor = 50,
                MaximumPerformanceFactor = 250
            };
            var metricA32 = new PerformanceMetricSegment
            {
                MetricNumber = 1,
                MetricName = "Goal A",
                PercentOfCycleSegmentShares = 60,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 210
            };
            var metricB32 = new PerformanceMetricSegment
            {
                MetricNumber = 2,
                MetricName = "Goal B",
                PercentOfCycleSegmentShares = 40,
                MinimumPerformanceFactor = 50,
                MaximumPerformanceFactor = 250
            };
            var metricA42 = new PerformanceMetricSegment
            {
                MetricNumber = 1,
                MetricName = "Goal A",
                PercentOfCycleSegmentShares = 60,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 210
            };
            var metricB42 = new PerformanceMetricSegment
            {
                MetricNumber = 2,
                MetricName = "Goal B",
                PercentOfCycleSegmentShares = 40,
                MinimumPerformanceFactor = 50,
                MaximumPerformanceFactor = 250
            };
            perfCycle2 = new PerformanceCycleParameter()
            {
                PerformanceAwardType = PerformanceAwardType.Banking,
                CycleScheduleName = "PC2DB_" + uniqueNamePart,
                UseGrantDateForCycleStartFlag = "N",
                CycleStartDate = DateTime.Now.AddYears(-4).AddDays(-7)
            };
            perfCycle2.StockOptionPlans.Add(plan.Id, plan.PlanName);
            perfCycle2.PerformanceCycleSegments.Add(segment12);
            perfCycle2.PerformanceCycleSegments.Add(segment22);
            perfCycle2.PerformanceCycleSegments.Add(segment32);
            perfCycle2.PerformanceCycleSegments.Add(segment42);
            perfCycle2.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(metricA12);
            perfCycle2.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(metricB12);
            perfCycle2.PerformanceCycleSegments[1].PerformanceMetricSegments.Add(metricA22);
            perfCycle2.PerformanceCycleSegments[1].PerformanceMetricSegments.Add(metricB22);
            perfCycle2.PerformanceCycleSegments[2].PerformanceMetricSegments.Add(metricA32);
            perfCycle2.PerformanceCycleSegments[2].PerformanceMetricSegments.Add(metricB32);
            perfCycle2.PerformanceCycleSegments[3].PerformanceMetricSegments.Add(metricA42);
            perfCycle2.PerformanceCycleSegments[3].PerformanceMetricSegments.Add(metricB42);
            perfCycle2.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(perfCycle2);

            // Create Equity Holder
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        // Bug 26552: UX - CPSUB grant details page doesn't opens after 'CPSU Payout with release' completed (normal) (1 test) -- fixed?

        [Priority(1)]
        [TestCase(20133, 50, true)]
        [TestCase(20134, 50, false)]
        [TestCase(20135, 100, true)]
        [TestCase(20136, 100, false)]
        [TestCase(20137, 200, true)]
        [TestCase(20138, 200, false)]
        public void PerformanceCycleParametersMeasurementGrantCPSU(int TC, int performanceFactor, bool useGrantDateForCycleStart)
        {
            var planId = TestData.PlanId.OptionPlan;
            var vestingTemplateId = TestData.VestingTemplateId.FourYear25;
            var performanceCycleId = useGrantDateForCycleStart ? perfCycle1.Id : perfCycle2.Id;
            var awardDate = DateTime.Today.AddYears(-4).AddDays(-7);
            var sharesGranted = 400;

            var award = AwardFactory.CreateCPSUB(equityHolder.Id, planId, vestingTemplateId, performanceCycleId, awardDate);
            award.SharesGranted = sharesGranted;
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetailsPerformance = new GrantDetailsPerformance(Driver, output, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage);

            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, performanceFactor);
            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, performanceFactor);
            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, performanceFactor);

            Assume.That(() =>
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, performanceFactor)
            , Throws.Nothing, "Bug 33609:UX - Unable to complete the last Banking Cycle when using Performance Cycle Start Date");

            ProcessPerformanceEvents.Load().CpsuPayoutWithReleaseBanking(award.AwardNumber);

            grantDetailsPerformance.Load();
            Assert.That(grantDetailsPerformance.ActualSharesEarnedAsDecimal, Is.EqualTo(award.SharesGranted * performanceFactor * 0.01m));
        }
    }
}
