using System;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.ExtensionTests
{
    public class ConversionTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ToUnixEpochTimeSecondsTest()
        {
            DateTime testTime = new DateTime(2015, 11, 5, 1, 30, 30, DateTimeKind.Utc);
            var epoch = testTime.ToUnixEpochTimeSeconds();

            Assert.Equal(1446687030, epoch);
        }


        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ToUnixEpochTimeMilliSecondsTest()
        {
            DateTime testTime = new DateTime(2015, 11, 5, 1, 30, 30, DateTimeKind.Utc);
            var epoch = testTime.ToUnixEpochTimeMilliSeconds();

            Assert.Equal(1446687030000, epoch);
        }
    }
}
