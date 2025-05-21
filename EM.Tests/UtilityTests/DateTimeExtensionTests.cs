using System;
using System.Globalization;
using EM.Utilities.Extensions;
using Moq;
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

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ConvertToTimeZone_ValidTimeZone_ShouldConvertSuccessfully()
        {
            // Arrange
            var dateTime = new DateTime(2025, 5, 13, 12, 0, 0, DateTimeKind.Utc); // 12:00 PM UTC
            var sourceTimeZoneId = "UTC";
            var destinationTimeZoneId = "Eastern Standard Time";

            // Act
            var result = dateTime.ConvertToTimeZone(sourceTimeZoneId, destinationTimeZoneId);

            // Assert
            Assert.Equal(new DateTime(2025, 5, 13, 8, 0, 0), result); // 8:00 AM EST
        }        

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ConvertToTimeZone_InvalidTimeZone_ShouldThrowException()
        {
            // Arrange
            var dateTime = DateTime.UtcNow;
            var sourceTimeZoneId = "UTC";
            var invalidTimeZoneId = "Invalid/TimeZone";

            // Act & Assert
            Assert.Throws<TimeZoneNotFoundException>(() => dateTime.ConvertToTimeZone(sourceTimeZoneId, invalidTimeZoneId));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ConvertToTimeZone_NullOrEmptyTimeZone_ShouldThrowArgumentNullException()
        {
            // Arrange
            var dateTime = DateTime.UtcNow;
            var sourceTimeZoneId = "UTC";

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => dateTime.ConvertToTimeZone(null, "Eastern Standard Time"));
            Assert.Throws<ArgumentNullException>(() => dateTime.ConvertToTimeZone(string.Empty, "Eastern Standard Time"));
            Assert.Throws<ArgumentNullException>(() => dateTime.ConvertToTimeZone(sourceTimeZoneId, null));
            Assert.Throws<ArgumentNullException>(() => dateTime.ConvertToTimeZone(sourceTimeZoneId, string.Empty));
        }      



    }
}
