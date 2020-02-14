using System;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using EM.Entities.Helpers;
using Xunit;

namespace EM.Tests.HelperTests
{
    public class ReflectionHelperTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetPropertyValueTest()
        {
            var award = new AwardAndOption()
            {
                AwardNumber = "1080N",
                EquityHolder = new EquityHolder()
                {
                    LastName = "Smith"
                }
            };

            // flat property
            var propertyValue = ReflectionHelper.GetPropertyValue(award, "AwardNumber");
            Assert.NotNull(propertyValue);
            Assert.Equal("1080N", propertyValue);

            // nested property
            propertyValue = ReflectionHelper.GetPropertyValue(award, "EquityHolder.LastName");
            Assert.NotNull(propertyValue);
            Assert.Equal("Smith", propertyValue);

            // bad property (blank)
            Assert.Throws<ArgumentException>(() => ReflectionHelper.GetPropertyValue(award, null));

            // bad property (whitespace)
            Assert.Throws<ArgumentException>(() => ReflectionHelper.GetPropertyValue(award, "  "));

            // bad property (not a valid property (flat))
            Assert.Throws<ArgumentException>(() => ReflectionHelper.GetPropertyValue(award, "NonExistentProperty"));

            // bad property (not a valid property (nested))
            Assert.Throws<ArgumentException>(() => ReflectionHelper.GetPropertyValue(award, "EquityHolder.NonExistentProperty"));
        }
    }
}