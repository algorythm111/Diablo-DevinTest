using System;
using System.Globalization;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.UtilityTests
{
    public class DateTimeExtensionTests
    {

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetYearDiffTest()
        {
            // 1yr - start date before end date
            var expectedResult = (decimal)1.0027;
            var startDate = DateTime.Parse("7/25/2018", CultureInfo.InvariantCulture);
            var endDate = DateTime.Parse("7/25/2019", CultureInfo.InvariantCulture);
            Assert.Equal(expectedResult, endDate.GetYearDiff(startDate));

            // 1yr - start date after end date
            expectedResult = (decimal)1.0027;
            startDate = DateTime.Parse("7/25/2019", CultureInfo.InvariantCulture);
            endDate = DateTime.Parse("7/25/2018", CultureInfo.InvariantCulture);
            Assert.Equal(expectedResult, endDate.GetYearDiff(startDate));

            // 2yrs, 5mo, 6days - start date after end date
            expectedResult = (decimal)2.4411;
            startDate = DateTime.Parse("7/25/2018", CultureInfo.InvariantCulture);
            endDate = DateTime.Parse("12/31/2020", CultureInfo.InvariantCulture);
            Assert.Equal(expectedResult, endDate.GetYearDiff(startDate));

            // 2yrs, 6mo, 6days - start date after end date
            expectedResult = (decimal)2.5260;
            startDate = DateTime.Parse("7/25/2018", CultureInfo.InvariantCulture);
            endDate = DateTime.Parse("1/31/2021", CultureInfo.InvariantCulture);
            Assert.Equal(expectedResult, endDate.GetYearDiff(startDate));

        }

    }
}
