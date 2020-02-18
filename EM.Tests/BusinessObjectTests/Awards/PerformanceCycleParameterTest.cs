using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Entities.Repositories.Validation;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Awards
{
    public class PerformanceCycleParameterTest : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidatePerformanceCycleParameterPassTest()
        {
            // setup
            var perfcycle = new PerformanceCycleParameter();
            perfcycle.CycleScheduleName = "Validation Test";
            perfcycle.ScheduleNumber = 22;
            perfcycle.PerformanceAwardType = PerformanceAwardType.Banking;
            perfcycle.UseGrantDateForCycleStartFlag = "Y";
            perfcycle.StockOptionPlans.Add(72665, "RSA - Exp. at Vest");
            perfcycle.PerformanceCycleSegments.Add(new PerformanceCycleSegment()
            {
                CycleNumber = 1,
                PercentSharesGranted = 40,
                Unit = "Day(s)",
                Time = 30
            });
            perfcycle.PerformanceCycleSegments.Add(new PerformanceCycleSegment()
            {
                CycleNumber = 2,
                PercentSharesGranted = 60,
                Unit = "Quarter(s)",
                Time = 20
            });

            perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(new PerformanceMetricSegment()
            {
                MetricNumber = 1,
                MetricName = "TEST Metric 1",
                PercentOfCycleSegmentShares = 20,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 100
            });
            perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(new PerformanceMetricSegment()
            {
                MetricNumber = 2,
                MetricName = "TEST Metric 2",
                PercentOfCycleSegmentShares = 80,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 100
            });
            perfcycle.PerformanceCycleSegments[1].PerformanceMetricSegments.Add(new PerformanceMetricSegment()
            {
                MetricNumber = 1,
                MetricName = "TEST Metric 1",
                PercentOfCycleSegmentShares = 20,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 80
            });
            perfcycle.PerformanceCycleSegments[1].PerformanceMetricSegments.Add(new PerformanceMetricSegment()
            {
                MetricNumber = 2,
                MetricName = "TEST Metric 2",
                PercentOfCycleSegmentShares = 80,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 90
            });

            // test
            var validation = perfcycle.Validate(AwardValidationRepository, 106371);

            // assert
            Assert.Equal(true, validation.IsValid);
            Assert.Equal(0, validation.Errors.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ValidatePerformanceCycleParameterFailTest()
        {
            // setup
            var perfcycle = new PerformanceCycleParameter();
            perfcycle.CycleScheduleName = "ooopppp"; // triggers duplicate schedule name
            perfcycle.PerformanceAwardType = PerformanceAwardType.Multiplier;
            perfcycle.UseGrantDateForCycleStartFlag = "";
            perfcycle.StockOptionPlans.Add(72665, "RSA - Exp. at Vest");
            perfcycle.PerformanceCycleSegments.Add(new PerformanceCycleSegment()
            {
                CycleNumber = 0,
                PercentSharesGranted = 20,
                Unit = "",
                Time = 0
            });
            perfcycle.PerformanceCycleSegments.Add(new PerformanceCycleSegment()
            {
                CycleNumber = 0,
                PercentSharesGranted = 60,
                Unit = "",
                Time = 0
            });

            perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(new PerformanceMetricSegment()
            {
                MetricNumber = 0,
                MetricName = "",
                PercentOfCycleSegmentShares = 20,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 5
            });
            perfcycle.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(new PerformanceMetricSegment()
            {
                MetricNumber = 0,
                MetricName = "",
                PercentOfCycleSegmentShares = 10,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 5
            });
            perfcycle.PerformanceCycleSegments[1].PerformanceMetricSegments.Add(new PerformanceMetricSegment()
            {
                MetricNumber = 0,
                MetricName = "",
                PercentOfCycleSegmentShares = 20,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 999999
            });
            perfcycle.PerformanceCycleSegments[1].PerformanceMetricSegments.Add(new PerformanceMetricSegment()
            {
                MetricNumber = 0,
                MetricName = "",
                PercentOfCycleSegmentShares = 10,
                MinimumPerformanceFactor = -1,
                MaximumPerformanceFactor = 90
            });

            // test
            var validation = perfcycle.Validate(AwardValidationRepository, 106371);

            // assert
            Assert.Equal(false, validation.IsValid);
            Assert.True(validation.Errors.Count > 15); // at least 15 errors
        }
}
}
