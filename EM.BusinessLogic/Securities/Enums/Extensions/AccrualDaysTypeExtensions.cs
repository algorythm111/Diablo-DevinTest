using System;
using System.Collections.Generic;
using System.Linq;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Securities.Enums.Extensions
{
    /// <summary>
    /// Extension methods on the <see cref="AccrualDaysType"/> enumeration.
    /// </summary>
    public static class AccrualDaysTypeExtensions
    {
        private static readonly Dictionary<AccrualDaysType, string> _accrualDaysMappings =
            new Dictionary<AccrualDaysType, string>
            {
                {AccrualDaysType.ThreeSixty, "360"},
                {AccrualDaysType.ThreeSixtyFive, "365"},
                {AccrualDaysType.Unknown, null}
            };

        /// <summary>
        /// Converts the specified string to a <see cref="AccrualDaysType"/> value.
        /// </summary>
        /// <param name="value">A <see cref="string"/> to convert.</param>
        /// <returns>One of the <see cref="AccrualDaysType"/> values representing the specified
        /// <paramref name="value"/>.</returns>
        [Transaction]
        public static AccrualDaysType ToAccrualDaysType(this string value)
        {
            if (string.IsNullOrWhiteSpace(value)) {
                return AccrualDaysType.Unknown;
            }

            if (_accrualDaysMappings.Values.Any(v => v.Equals(value, StringComparison.InvariantCultureIgnoreCase))) {
                return _accrualDaysMappings
                    .First(kvp => kvp.Value.Equals(value, StringComparison.InvariantCultureIgnoreCase))
                    .Key;
            }

            return AccrualDaysType.Unknown;
        }

        /// <summary>
        /// Converts the specified accrual days type enumeration value to its number of days-in-a-year equivalent.
        /// </summary>
        /// <param name="value">One of the <see cref="AccrualDaysType"/> enumeration values to convert.</param>
        /// <returns>A <see cref="int"/> value that represents the number of days in a year for the associated
        /// <see cref="AccrualDaysType"/> enumeration value specified by <paramref name="value"/>.</returns>
        /// <exception cref="ArgumentException">The specified <paramref name="value"/> is equal to
        /// <see cref="AccrualDaysType.Unknown"/> which can't be converted.</exception>
        [Transaction]
        public static int ToDaysInYear(this AccrualDaysType value)
        {
            switch (value) {
                case AccrualDaysType.ThreeSixty:     return 360;
                case AccrualDaysType.ThreeSixtyFive: return 365;
                default: {
                    throw new ArgumentException("Unabled to get decimal value for accrual days " +
                                                $"type value of '{value.GetDescription()}'");
                }
            }
        }

        /// <summary>
        /// Converts the specified <see cref="AccrualDaysType"/> value to its string representation.
        /// </summary>
        /// <param name="value">One of the <see cref="AccrualDaysType"/> values to convert.</param>
        /// <returns>A <see cref="string"/> representing the specified <paramref name="value"/>.</returns>
        [Transaction]
        public static string ToDbString(this AccrualDaysType value)
        {
            return _accrualDaysMappings.ContainsKey(value)
                ? _accrualDaysMappings[value]
                : null;
        }
    }
}