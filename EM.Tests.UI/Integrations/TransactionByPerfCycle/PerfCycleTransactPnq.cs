using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;

namespace EM.Tests.UI.Integrations
{
    public class PerfCycleTransactPnq : BaseDiabloTest
    {
        PNQ PNQ1;
        PNQ PNQ2;

        PerformanceCycleParameter perfCycle1;
        PerformanceCycleParameter perfCycle2;

        EquityHolder equityHolder;
        VestingTemplate vestingTemplate;

        readonly string VestingTemplateName = nameof(PerfCycleTransactPnq) + StaticRandom.GetString();

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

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
            var result = ApiClient.CreatePerformanceCycleParameter(perfCycle1).CheckSuccess();
            perfCycle1.Id = result.CreatedIds.First();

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
                CycleStartDate = DateTime.Now.AddYears(-4).AddDays(-1)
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
            perfCycle2.Id = ApiClient.CreatePerformanceCycleParameter(perfCycle2).CheckSuccess().CreatedIds.First();

            var segment = new VestingTemplateSegment();
            segment.SegmentNumber = 1;
            segment.PeriodicUnits = 4;
            segment.PeriodicUnitType = CommonDateType.Years;
            segment.VestFrequency = VestFrequency.OnceAtEnd;
            segment.VestingPercent = 100;

            vestingTemplate = new VestingTemplate();
            vestingTemplate.ScheduleName = VestingTemplateName;
            vestingTemplate.Description = VestingTemplateName;
            vestingTemplate.VestingTemplateSegments.Add(segment);

            vestingTemplate.Id = FixtureTemporaryEntities.CreateVestingTemplate(vestingTemplate);
        }

        [SetUp]
        public void SetUp()
        {
            var planId = TestData.PlanId.OptionPlan;
            var date = DateTime.Now.AddYears(-4).AddDays(-1);

            PNQ1 = new PNQ()
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = equityHolder,
                PlanId = planId,
                VestingTemplateId = vestingTemplate.Id,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceScheduleId = perfCycle1.Id,
                SharesGranted = 400,
                GrantPrice = 100,
                AwardNumber = GetNextName()
            };
            PNQ1 = ApiClient.CreateAndGetAward(PNQ1, true);
            PNQ2 = new PNQ()
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = equityHolder,
                PlanId = planId,
                VestingTemplateId = vestingTemplate.Id,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceScheduleId = perfCycle2.Id,
                SharesGranted = 400,
                GrantPrice = 100,
                AwardNumber = GetNextName()
            };
            PNQ2 = ApiClient.CreateAndGetAward(PNQ2, true);
        }

        [TearDown]
        public void TearDown()
        {
            ApiClient.DeletePerformanceStockOption(PNQ1.Id).CheckSuccess();
            ApiClient.DeletePerformanceStockOption(PNQ2.Id).CheckSuccess();
        }

        [Priority(1)]
        [TestCase(50, 20115)]
        [TestCase(100, 20117)]
        [TestCase(200, 20119)]
        public void Pnq_Grant(int factor, int tc)
        {
            var grantPage = new GrantDetailsProfile(Driver, output, "PNQ", PNQ1.Id.ToString(), SecuredPage);

            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.PerformanceBanking(PNQ1.AwardNumber, factor);

            // Verify no exers shares
            grantPage.Load();
            Assert.AreEqual("0", grantPage.ExercisableShares);

            ProcessPerformanceEvents.Load().PerformanceBanking(PNQ1.AwardNumber, factor);
            ProcessPerformanceEvents.Load().PerformanceBanking(PNQ1.AwardNumber, factor);
            ProcessPerformanceEvents.Load().PerformanceBanking(PNQ1.AwardNumber, factor);
            ProcessPerformanceEvents.Load().PerformanceNqVesting(PNQ1.AwardNumber);

            // Verify that possible to exersice shares
            grantPage.Load();
            var valueExpected = PNQ1.SharesGranted * ((decimal)factor / 100);
            Assert.AreEqual((int)valueExpected, grantPage.ExercisableSharesAsInt);
        }

        [Priority(1)]
        [TestCase(50, 20116)]
        [TestCase(100, 20118)]
        [TestCase(200, 20120)]
        public void Pnq_OwnDate(int factor, int tc)
        {
            var grantPage = new GrantDetailsProfile(Driver, output, "PNQ", PNQ2.Id.ToString(), SecuredPage);

            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.PerformanceBanking(PNQ2.AwardNumber, factor);

            // Verify no exers shares
            grantPage.Load();
            Assert.AreEqual("0", grantPage.ExercisableShares);

            ProcessPerformanceEvents.Load().PerformanceBanking(PNQ2.AwardNumber, factor);
            ProcessPerformanceEvents.Load().PerformanceBanking(PNQ2.AwardNumber, factor);
            ProcessPerformanceEvents.Load().PerformanceBanking(PNQ2.AwardNumber, factor);
            ProcessPerformanceEvents.Load().PerformanceNqVesting(PNQ2.AwardNumber);

            // Verify that possible to exersice shares
            grantPage.Load();
            var valueExpected = PNQ1.SharesGranted * ((decimal)factor / 100);
            Assert.AreEqual((int)valueExpected, grantPage.ExercisableSharesAsInt);
        }
    }
}
