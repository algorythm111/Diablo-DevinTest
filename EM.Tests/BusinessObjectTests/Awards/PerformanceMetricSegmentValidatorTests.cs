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
    public class PerformanceMetricSegmentValidatorTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidationMinPerfLowFactorTest()
        {
            var met = new PerformanceMetricSegment
            {
                PercentOfCycleSegmentShares = 80,
                MinimumPerformanceFactor = -1,
                MaximumPerformanceFactor = 150,
                MetricName = "foo"
            };

            var validator = new PerformanceMetricSegmentValidator();
            var result = validator.Validate(met);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("'Minimum Performance Factor' must be greater than or equal to '0'.", result.Errors[0].ErrorMessage);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidationMinPerfToMaxFactorTest()
        {
            var met = new PerformanceMetricSegment
            {
                PercentOfCycleSegmentShares = 80,
                MinimumPerformanceFactor = 200,
                MaximumPerformanceFactor = 50,
                MetricName = "foo"
            };

            var validator = new PerformanceMetricSegmentValidator();
            var result = validator.Validate(met);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("Minimum performance factor cannot exceed maximum performance factor", result.Errors[0].ErrorMessage);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void ValidationMaxPerfLowFactorTest()
        {
            var met = new PerformanceMetricSegment
            {
                PercentOfCycleSegmentShares = 80,
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 0,
                MetricName = "foo"
            };

            var validator = new PerformanceMetricSegmentValidator();
            var result = validator.Validate(met);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("'Maximum Performance Factor' must be greater than '0'.", result.Errors[0].ErrorMessage);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidationMaxPerfHighFactorTest()
        {
            var met = new PerformanceMetricSegment
            {
                PercentOfCycleSegmentShares = 80,
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 9999999,
                MetricName = "foo"
            };

            var validator = new PerformanceMetricSegmentValidator();
            var result = validator.Validate(met);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("'Maximum Performance Factor' must be less than or equal to '9999'.", result.Errors[0].ErrorMessage);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidationMetricNameTest()
        {
            var met = new PerformanceMetricSegment
            {
                PercentOfCycleSegmentShares = 80,
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 150
            };

            var validator = new PerformanceMetricSegmentValidator();
            var result = validator.Validate(met);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("A Metric Name is required when percent of cycle segment shares is greater than 0.", result.Errors[0].ErrorMessage);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidationPercentOfCycleSegmentSharesLowTest()
        {
            var met = new PerformanceMetricSegment
            {
                PercentOfCycleSegmentShares = -1,
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 150,
                MetricName = "foo"
            };

            var validator = new PerformanceMetricSegmentValidator();
            var result = validator.Validate(met);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("'Percent Of Cycle Segment Shares' must be greater than or equal to '0'.", result.Errors[0].ErrorMessage);

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ValidationPercentOfCycleSegmentSharesHighTest()
        {
            var met = new PerformanceMetricSegment
            {
                PercentOfCycleSegmentShares = 101,
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 150,
                MetricName = "foo"
            };

            var validator = new PerformanceMetricSegmentValidator();
            var result = validator.Validate(met);
            Assert.False(result.IsValid);
            Assert.Equal(1, result.Errors.Count);
            Assert.Equal("'Percent Of Cycle Segment Shares' must be less than or equal to '100'.", result.Errors[0].ErrorMessage);

        }
    }
}
