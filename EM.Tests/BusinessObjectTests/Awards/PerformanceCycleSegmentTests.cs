using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Validation;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Awards
{
    public class PerformanceCycleSegmentTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidationSum100Test()
        {
            var seg = new PerformanceCycleSegment()
            {
                CycleNumber = 1,
                Time = 5,
                Unit = "D",
                PercentSharesGranted = 55,
            };
            var met1 = new PerformanceMetricSegment
            {
                PercentOfCycleSegmentShares =  80,
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 150,
                MetricName = "foo"
            };
            seg.PerformanceMetricSegments.Add(met1);

            var validator = new PerformanceCycleSegmentValidator();
            var result = validator.Validate(seg);

            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("Metric cycle segment percentages must tally to 100", result.Errors[0].ErrorMessage);

        }
    }
}
