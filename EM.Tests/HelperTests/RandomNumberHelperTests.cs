using EM.Utilities.Helpers;
using System;
using Xunit;

namespace EM.Tests.HelperTests
{
    public class RandomNumberHelperTests : BaseTest
    {
        [Fact]
        public void GetSecureRandomIntTest()
        {
            int minValue = 1;
            int maxValue = 10;
            int randomValue = RandomNumberGeneratorHelper.GetSecureRandomInt(minValue, maxValue);
            Assert.InRange(randomValue, minValue, maxValue - 1);
            
            minValue = 10;
            maxValue = 5;
            Assert.Throws<ArgumentOutOfRangeException>(() => RandomNumberGeneratorHelper.GetSecureRandomInt(minValue, maxValue));
        }

        [Fact]
        public void GetSecureRandomDoubleTest()
        {
            double randomValue = RandomNumberGeneratorHelper.GetSecureRandomDouble();
            Assert.InRange(randomValue, 0.0, 1.0);
        }
    }
}
