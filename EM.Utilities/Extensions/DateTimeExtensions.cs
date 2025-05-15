using System;
using System.Collections.Generic;
using System.Linq;
using Datadog.Trace.Annotations;

namespace EM.Utilities.Extensions
{
    public static class DateTimeExtensions
    {
        /// <summary>
        /// Start of the week date when given a date and start of the week day
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="startOfWeek"></param>
        /// <returns></returns>
        [Trace]
        public static DateTime StartOfWeek(this DateTime dt, DayOfWeek startOfWeek)
        {
            int diff = dt.DayOfWeek - startOfWeek;
            if (diff < 0)
            {
                diff += 7;
            }
            return dt.AddDays(-1 * diff).Date;
        }

        /// <summary>
        /// End of the week date when given a date and end of the week day
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="endOfWeek"></param>
        /// <returns></returns>
        [Trace]
        public static DateTime EndOfWeek(this DateTime dt, DayOfWeek endOfWeek)
        {
            int diff = endOfWeek - dt.DayOfWeek;
            return dt.AddDays(diff).Date;
        }

        /// <summary>
        /// Get Date Range between Two dates
        /// </summary>
        /// <param name="self"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        [Trace]
        public static IEnumerable<DateTime> GetDateRangeTo(this DateTime self, DateTime toDate)
        {
            var range = Enumerable.Range(0, new TimeSpan(toDate.Ticks - self.Ticks).Days);

            return from p in range
                   select self.Date.AddDays(p);
        }

        /// <summary>
        /// Compute dateTime difference in whole months
        /// </summary>
        /// <param name="dt1"></param>
        /// <param name="dt2"></param>
        /// <returns>An integer representing the difference between 2 dates in terms of months</returns>
        [Trace]
        public static int GetMonthDiff(this DateTime dt1, DateTime dt2)
        {
            var l = dt1 < dt2 ? dt1 : dt2;
            var r = dt1 >= dt2 ? dt1 : dt2;
            return (l.Day == r.Day ? 0 : l.Day > r.Day ? 0 : 1)
                   + (l.Month == r.Month ? 0 : r.Month - l.Month)
                   + (l.Year == r.Year ? 0 : (r.Year - l.Year) * 12);
        }

        /// <summary>
        /// Compute dateTime difference in fractional years
        /// </summary>
        /// <param name="dt1"></param>
        /// <param name="dt2"></param>
        /// <returns>A decimal representing the difference between 2 dates in terms of years</returns>
        [Trace]
        public static decimal GetYearDiff(this DateTime dt1, DateTime dt2)
        {
            var startDate = dt1 < dt2 ? dt1 : dt2;
            var endDate = dt1 >= dt2 ? dt1 : dt2;

            // Consensus between Roger, Dani, Tracy & Ruth is that this calculation should always be  (date2 - date1 + 1) / 365  rounded to 4 decimal places
            decimal days = (endDate.Subtract(startDate).Days + 1).ToDecimal();
            return Math.Round(days / 365, 4);
        }

        /// <summary>
        /// Converts a DateTime to the specified time zone.
        /// </summary>
        /// <param name="dateTime">The DateTime to convert.</param>
        /// <param name="timeZoneId">The target time zone ID (e.g., "Eastern Standard Time").</param>
        /// <returns>The DateTime converted to the specified time zone.</returns>
        [Trace]
        public static DateTime ConvertToTimeZone(this DateTime dateTime, string sourceTimeZoneId, string destinationTimeZoneId)
        {
            if (string.IsNullOrWhiteSpace(sourceTimeZoneId))
                throw new ArgumentNullException(nameof(sourceTimeZoneId));

            if (string.IsNullOrWhiteSpace(destinationTimeZoneId))
                throw new ArgumentNullException(nameof(destinationTimeZoneId));

            var sourceZone = TimeZoneInfo.FindSystemTimeZoneById(sourceTimeZoneId);
            var destinationZone = TimeZoneInfo.FindSystemTimeZoneById(destinationTimeZoneId);

            // If Unspecified, treat it as being in the source time zone (not local!)
            DateTimeOffset sourceTime;
            if (dateTime.Kind == DateTimeKind.Unspecified)
            {
                sourceTime = new DateTimeOffset(dateTime, sourceZone.GetUtcOffset(dateTime));
            }
            else
            {
                sourceTime = new DateTimeOffset(dateTime.ToUniversalTime(), TimeSpan.Zero);
            }

            var convertedTime = TimeZoneInfo.ConvertTime(sourceTime, destinationZone);
            return convertedTime.DateTime;

        }
    }
}