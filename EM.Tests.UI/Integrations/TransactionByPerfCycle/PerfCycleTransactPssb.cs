using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;

namespace EM.Tests.UI.Integrations
{
    public class PerfCycleTransactPssb : BaseDiabloTest
    {
        public readonly string VestingTemplateName = nameof(PerfCycleTransactPssb) + "_" + StaticRandom.GetString();

        PSSB PSS1;
        PSSB PSS2;

        PerformanceCycleParameter perfCycle1;
        PerformanceCycleParameter perfCycle2;

        EquityHolder equityHolder;
        VestingTemplate vestingTemplate;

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
            perfCycle2.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(perfCycle2);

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
            var date = DateTime.Now.AddYears(-4).AddDays(-1);
            var planId = TestData.PlanId.OptionPlan;

            PSS1 = new PSSB()
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = equityHolder,
                PlanId = planId,
                VestingTemplateId = vestingTemplate.Id,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceAwardType = PerformanceAwardType.Banking,
                PerformanceScheduleId = perfCycle1.Id,
                SharesGranted = 400,
                MarketPriceAtAward = 100,
                AwardNumber = GetNextName()
            };
            PSS1 = ApiClient.CreateAndGetAward(PSS1, true);
            PSS2 = new PSSB()
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = equityHolder,
                PlanId = planId,
                VestingTemplateId = vestingTemplate.Id,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceAwardType = PerformanceAwardType.Banking,
                PerformanceScheduleId = perfCycle2.Id,
                SharesGranted = 400,
                MarketPriceAtAward = 100,
                AwardNumber = GetNextName()
            };
            PSS2 = ApiClient.CreateAndGetAward(PSS2, true);
        }

        [TearDown]
        public void TearDown()
        {
            if (PSS1 != null)
                ApiClient.DeleteAward(PSS1.AwardType, PSS1.Id).CheckSuccess();

            if (PSS2 != null)
                ApiClient.DeleteAward(PSS2.AwardType, PSS2.Id).CheckSuccess();
        }

        [Priority(1)]
        [TestCase(50, 20127)]
        [TestCase(100, 20129)]
        [TestCase(200, 20131)]
        public void Pss_Grant(int factor, int tc)
        {
            var grantPage = new GrantDetailsProfile(Driver, output, "PSSB", PSS1.Id.ToString(), SecuredPage);

            ProcessPerformanceEvents.Load().PerformanceBanking(PSS1.AwardNumber, factor);

            // Verify no exers shares
            grantPage.Load();
            Assert.AreEqual("0", grantPage.VestedReleased);

            ProcessPerformanceEvents.Load().PerformanceBanking(PSS1.AwardNumber, factor);
            ProcessPerformanceEvents.Load().PerformanceBanking(PSS1.AwardNumber, factor);
            ProcessPerformanceEvents.Load().PerformanceBanking(PSS1.AwardNumber, factor);
            ProcessPerformanceEvents.Load().VestWithReleaseBanking(PSS1.AwardNumber);

            // Verify that possible to exersice shares
            grantPage.Load();
            var expected = PSS1.SharesGranted * ((decimal)factor / 100);
            Assert.AreEqual((int)expected, grantPage.VestedReleasedAsInt);
        }

        [Priority(1)]
        [TestCase(50, 20128)]
        [TestCase(100, 20130)]
        [TestCase(200, 20132)]
        public void Pss_OwnDate(int factor, int tc)
        {
            ProcessPerformanceEvents.Load().PerformanceBanking(PSS2.AwardNumber, factor);
            // Verify no exers shares
            var grantPage = new GrantDetailsProfile(Driver, output, "PSSB", PSS2.Id.ToString(), SecuredPage);
            grantPage.Load();
            Assert.AreEqual("0", grantPage.VestedReleased);
            ProcessPerformanceEvents.Load().PerformanceBanking(PSS2.AwardNumber, factor);
            ProcessPerformanceEvents.Load().PerformanceBanking(PSS2.AwardNumber, factor);
            ProcessPerformanceEvents.Load().PerformanceBanking(PSS2.AwardNumber, factor);
            ProcessPerformanceEvents.Load().VestWithReleaseBanking(PSS2.AwardNumber);

            // Verify that possible to exersice shares
            grantPage.Load();
            var valueExpected = PSS1.SharesGranted * ((decimal)factor / 100);
            Assert.AreEqual((int)valueExpected, grantPage.VestedReleasedAsInt);
        }
    }
}
