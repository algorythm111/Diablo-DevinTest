using System;
using System.Collections.Generic;
using System.Linq;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Securities.Enums.Extensions
{
    /// <summary>
    /// Extension methods on the <see cref="InterestCalculationFrequencyType"/> enumeration.
    /// </summary>
    public static class InterestCalculationFrequencyTypeExtensions
    {
        private static readonly IDictionary<InterestCalculationFrequencyType, string>
            _interestCalculationFrequencyMappings =
                new Dictionary<InterestCalculationFrequencyType, string>
                {
                    {InterestCalculationFrequencyType.Annually, "Annually"},
                    {InterestCalculationFrequencyType.Monthly, "Monthly"},
                    {InterestCalculationFrequencyType.Quarterly, "Quarterly"},
                    {InterestCalculationFrequencyType.SemiAnnually, "Semi-Annually"},
                    {InterestCalculationFrequencyType.Unknown, null}
                };

        /// <summary>
        /// Converts the specified <see cref="InterestCalculationFrequencyType"/> value to its string representation.
        /// </summary>
        /// <param name="value">One of the <see cref="InterestCalculationFrequencyType"/> values to convert.</param>
        /// <returns>A <see cref="string"/> representing the specified <paramref name="value"/>.</returns>
        [Transaction]
        public static string ToDbString(this InterestCalculationFrequencyType value)
        {
            return _interestCalculationFrequencyMappings.ContainsKey(value)
                ? _interestCalculationFrequencyMappings[value]
                : null;
        }

        /// <summary>
        /// Converts the specified string to a <see cref="InterestCalculationFrequencyType"/> value.
        /// </summary>
        /// <param name="value">A <see cref="string"/> to convert.</param>
        /// <returns>One of the <see cref="InterestCalculationFrequencyType"/> values representing the
        /// specified <paramref name="value"/>.</returns>
        [Transaction]
        public static InterestCalculationFrequencyType ToInterestCalculationFrequencyType(this string value)
        {
            if (string.IsNullOrWhiteSpace(value)) {
                return InterestCalculationFrequencyType.Unknown;
            }

            if (_interestCalculationFrequencyMappings.Values.Any(
                v => v.Equals(value, StringComparison.OrdinalIgnoreCase))) {
                return _interestCalculationFrequencyMappings
                    .First(kvp => kvp.Value.Equals(value, StringComparison.OrdinalIgnoreCase)).Key;
            }

            return InterestCalculationFrequencyType.Unknown;
        }

        /// <summary>
        /// Converts the specified interest calculation frequencey enumeration value to its associated
        /// number of 'months-per-period' value.
        /// </summary>
        /// <param name="value">One of the <see cref="InterestCalculationFrequencyType"/> values to convert.</param>
        /// <returns>An <see cref="int"/> value representing the number of months in the specified
        /// <paramref name="value"/>.</returns>
        /// <exception cref="ArgumentException"><paramref name="value"/> is equal to
        /// <see cref="InterestCalculationFrequencyType.Unknown"/> which can't be converted.</exception>
        [Transaction]
        public static int ToMonthsPerPeriod(this InterestCalculationFrequencyType value)
        {
            switch (value) {
                case InterestCalculationFrequencyType.Annually:     return 12;
                case InterestCalculationFrequencyType.Monthly:      return 1;
                case InterestCalculationFrequencyType.Quarterly:    return 3;
                case InterestCalculationFrequencyType.SemiAnnually: return 6;
                default: {
                    throw new ArgumentException("Unable to get months per period for interest " +
                                                $"calculation frequency '{value}'", nameof(value));
                }
            }
        }

        /// <summary>
        /// Converts the specified interest calculation frequency enumeration value to its associated
        /// 'periods-per-year' value.
        /// </summary>
        /// <param name="value">One of the <see cref="InterestCalculationFrequencyType"/> values to convert.</param>
        /// <returns>An <see cref="int"/> value representing the number of compounding periods per year for the
        /// specified <paramref name="value"/>.</returns>
        /// <exception cref="ArgumentException">The specified <paramref name="value"/> is equal to
        /// <see cref="InterestCalculationFrequencyType.Unknown"/> which can't be converted.</exception>
        [Transaction]
        public static int ToPeriodsPerYear(this InterestCalculationFrequencyType value)
        {
            switch (value) {
                case InterestCalculationFrequencyType.Annually:     return 1;
                case InterestCalculationFrequencyType.Monthly:      return 12;
                case InterestCalculationFrequencyType.Quarterly:    return 4;
                case InterestCalculationFrequencyType.SemiAnnually: return 2;
                default: {
                    throw new ArgumentException("Unable to get decimal value for interest " +
                                                $"calculation frequency '{value.GetDescription()}",
                        nameof(value));
                }
            }
        }
    }
}