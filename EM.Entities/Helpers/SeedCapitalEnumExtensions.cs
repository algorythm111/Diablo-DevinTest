using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Utilities.Extensions;

namespace EM.Entities.Helpers
{
    /// <summary>
    /// Defines extension methods for enumerations used by the <see cref="SeedCapital"/> and related classes.
    /// </summary>
    public static class SeedCapitalEnumExtensions
    {
        #region fields

        private static readonly Dictionary<AccrualDaysType, string> _accrualDaysMappings =
            new Dictionary<AccrualDaysType, string>
            {
                {AccrualDaysType.ThreeSixty, "360"},
                {AccrualDaysType.ThreeSixtyFive, "365"},
                {AccrualDaysType.Unknown, null}
            };

        private static readonly Dictionary<FractionalPayoutMethodType, string> _fractionalPayoutMethodMappings =
            new Dictionary<FractionalPayoutMethodType, string>
            {
                {FractionalPayoutMethodType.CashPayout, "Cash Payout"},
                {FractionalPayoutMethodType.Unknown, null}
            };

        private static readonly Dictionary<InterestCalculationFrequencyType, string>
            _interestCalculationFrequencyMappings =
                new Dictionary<InterestCalculationFrequencyType, string>
                {
                    {InterestCalculationFrequencyType.Annually, "Annually"},
                    {InterestCalculationFrequencyType.Monthly, "Monthly"},
                    {InterestCalculationFrequencyType.Quarterly, "Quarterly"},
                    {InterestCalculationFrequencyType.SemiAnnually, "Semi-Annually"},
                    {InterestCalculationFrequencyType.Unknown, null}
                };

        private static readonly Dictionary<InterestPaymentMethodType, string> _interestPaymentMethodMappings =
            new Dictionary<InterestPaymentMethodType, string>
            {
                {InterestPaymentMethodType.Accrued, "Accrued"},
                {InterestPaymentMethodType.PaidInCash, "Paid in Cash"},
                {InterestPaymentMethodType.Unknown, null}
            };

        private static readonly Lazy<SecurityEnumTranslator> _securityTypeTranslator =
            new Lazy<SecurityEnumTranslator>(() => new SecurityEnumTranslator());

        #endregion

        #region public methods

        /// <summary>
        /// Converts the specified string to a <see cref="AccrualDaysType"/> value.
        /// </summary>
        /// <param name="value">A <see cref="string"/> to convert.</param>
        /// <returns>One of the <see cref="AccrualDaysType"/> values representing the specified
        /// <paramref name="value"/>.</returns>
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
        /// Converts the specified string to a boolean value.
        /// </summary>
        /// <param name="value">A <see cref="string"/> to be converted.</param>
        /// <returns><c>true</c> or <c>false</c> depending on the <paramref name="value"/> specified.</returns>
        /// <exception cref="ArgumentException"><paramref name="value"/> is <c>null</c> or an empty <see cref="string"/>.
        /// <para>or</para>
        /// <paramref name="value"/> could otherwise not be converted to a <see cref="bool"/> value.</exception>
        /// <remarks>Will convert a single character string of 'y' to <c>true</c> and 'n' to <c>false</c>.
        /// Otherwise, this method uses the <see cref="bool.TryParse"/> method.</remarks>
        public static bool ToBoolean(this string value)
        {
            if (string.IsNullOrWhiteSpace(value)) {
                throw new ArgumentException("Unable to convert a null or empty string to a boolean value",
                    nameof(value));
            }

            if (value.Trim().Equals("y", StringComparison.InvariantCultureIgnoreCase)) {
                return true;
            }

            if (value.Trim().Equals("n", StringComparison.InvariantCultureIgnoreCase)) {
                return false;
            }

            bool result;
            if (bool.TryParse(value, out result)) {
                return result;
            }

            throw new ArgumentException($"Unable to convert '{value}' to a boolean value",
                nameof(value));
        }

        /// <summary>
        /// Converts the specified accrual days type enumeration value to its number of days-in-a-year equivalent.
        /// </summary>
        /// <param name="value">One of the <see cref="AccrualDaysType"/> enumeration values to convert.</param>
        /// <returns>A <see cref="int"/> value that represents the number of days in a year for the associated
        /// <see cref="AccrualDaysType"/> enumeration value specified by <paramref name="value"/>.</returns>
        /// <exception cref="ArgumentException">The specified <paramref name="value"/> is equal to
        /// <see cref="AccrualDaysType.Unknown"/> which can't be converted.</exception>
        public static int ToDaysInYear(this AccrualDaysType value)
        {
            // ReSharper disable once SwitchStatementMissingSomeCases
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
        /// Converts the specified boolean value to an Oracle-compatible flag character representation.
        /// </summary>
        /// <param name="value">A <see cref="bool"/> value to convert.</param>
        /// <returns><c>y</c> if <c>true</c>; otherwise <c>n</c>.</returns>
        public static string ToDbString(this bool value)
        {
            return value ? "y" : "n";
        }

        /// <summary>
        /// Converts the specified <see cref="AccrualDaysType"/> value to its string representation.
        /// </summary>
        /// <param name="value">One of the <see cref="AccrualDaysType"/> values to convert.</param>
        /// <returns>A <see cref="string"/> representing the specified <paramref name="value"/>.</returns>
        public static string ToDbString(this AccrualDaysType value)
        {
            return _accrualDaysMappings.ContainsKey(value)
                ? _accrualDaysMappings[value]
                : null;
        }

        /// <summary>
        /// Converts the specified <see cref="FractionalPayoutMethodType"/> value to its string representation.
        /// </summary>
        /// <param name="value">One of the <see cref="FractionalPayoutMethodType"/> values to convert.</param>
        /// <returns>A <see cref="string"/> representing the specified <paramref name="value"/>.</returns>
        public static string ToDbString(this FractionalPayoutMethodType value)
        {
            return _fractionalPayoutMethodMappings.ContainsKey(value)
                ? _fractionalPayoutMethodMappings[value]
                : null;
        }

        /// <summary>
        /// Converts the specified <see cref="InterestCalculationFrequencyType"/> value to its string representation.
        /// </summary>
        /// <param name="value">One of the <see cref="InterestCalculationFrequencyType"/> values to convert.</param>
        /// <returns>A <see cref="string"/> representing the specified <paramref name="value"/>.</returns>
        public static string ToDbString(this InterestCalculationFrequencyType value)
        {
            return _interestCalculationFrequencyMappings.ContainsKey(value)
                ? _interestCalculationFrequencyMappings[value]
                : null;
        }

        /// <summary>
        /// Converts the specified <see cref="InterestPaymentMethodType"/> value to its string representation.
        /// </summary>
        /// <param name="value">One of the <see cref="InterestPaymentMethodType"/> values to convert.</param>
        /// <returns>A <see cref="string"/> representing the specified <paramref name="value"/>.</returns>
        public static string ToDbString(this InterestPaymentMethodType value)
        {
            return _interestPaymentMethodMappings.ContainsKey(value)
                ? _interestPaymentMethodMappings[value]
                : null;
        }

        /// <summary>
        /// Converts the specified string to a <see cref="FractionalPayoutMethodType"/> value.
        /// </summary>
        /// <param name="value">A <see cref="string"/> to convert.</param>
        /// <returns>One of the <see cref="FractionalPayoutMethodType"/> values representing the specified
        /// <paramref name="value"/>.</returns>
        public static FractionalPayoutMethodType ToFractionalPayoutMethodType(this string value)
        {
            if (string.IsNullOrWhiteSpace(value)) {
                return FractionalPayoutMethodType.Unknown;
            }

            if (_fractionalPayoutMethodMappings.Values.Any(v => v.Equals(value,
                                                               StringComparison.InvariantCultureIgnoreCase))) {
                return _fractionalPayoutMethodMappings
                    .First(kvp => kvp.Value.Equals(value, StringComparison.InvariantCultureIgnoreCase))
                    .Key;
            }

            return FractionalPayoutMethodType.Unknown;
        }

        /// <summary>
        /// Converts the specified string to a <see cref="InterestCalculationFrequencyType"/> value.
        /// </summary>
        /// <param name="value">A <see cref="string"/> to convert.</param>
        /// <returns>One of the <see cref="InterestCalculationFrequencyType"/> values representing the
        /// specified <paramref name="value"/>.</returns>
        public static InterestCalculationFrequencyType ToInterestCalculationFrequencyType(this string value)
        {
            if (string.IsNullOrWhiteSpace(value)) {
                return InterestCalculationFrequencyType.Unknown;
            }

            if (_interestCalculationFrequencyMappings.Values.Any(
                v => v.Equals(value, StringComparison.InvariantCultureIgnoreCase))) {
                return _interestCalculationFrequencyMappings
                    .First(kvp => kvp.Value.Equals(value, StringComparison.InvariantCultureIgnoreCase))
                    .Key;
            }

            return InterestCalculationFrequencyType.Unknown;
        }

        /// <summary>
        /// Converts the specified string to a <see cref="InterestPaymentMethodType"/> value.
        /// </summary>
        /// <param name="value">A <see cref="string"/> to convert.</param>
        /// <returns>One of the <see cref="InterestPaymentMethodType"/> values representing the specified
        /// <paramref name="value"/>.</returns>
        public static InterestPaymentMethodType ToInterestPaymentMethodType(this string value)
        {
            if (string.IsNullOrWhiteSpace(value)) {
                return InterestPaymentMethodType.Unknown;
            }

            if (_interestPaymentMethodMappings.Any(kvp => kvp.Value.Equals(value, StringComparison.InvariantCultureIgnoreCase))) {
                return _interestPaymentMethodMappings
                    .First(kvp => kvp.Value.Equals(value, StringComparison.InvariantCultureIgnoreCase))
                    .Key;
            }

            return InterestPaymentMethodType.Unknown;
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
        public static int ToMonthsPerPeriod(this InterestCalculationFrequencyType value)
        {
            // ReSharper disable once SwitchStatementMissingSomeCases
            switch (value) {
                case InterestCalculationFrequencyType.Annually: return 12;
                case InterestCalculationFrequencyType.Monthly: return 1;
                case InterestCalculationFrequencyType.Quarterly: return 3;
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
        public static int ToPeriodsPerYear(this InterestCalculationFrequencyType value)
        {
            // ReSharper disable once SwitchStatementMissingSomeCases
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

        /// <summary>
        /// Converts the specified string to it's associated <see cref="SecurityType"/> value if applicable.
        /// </summary>
        /// <param name="value">A <see cref="string"/> to convert.</param>
        /// <returns>One of the <see cref="SecurityType"/> values representing the specified
        /// <paramref name="value"/>.</returns>
        public static SecurityType ToSecurityType(this string value)
        {
            return _securityTypeTranslator.Value.TranslateSecurityType(value);
        }

        /// <summary>
        /// Converts the specified <see cref="SecurityType"/> value to its associated database primary
        /// key value.
        /// </summary>
        /// <param name="value">One of the <see cref="SecurityType"/> values to get the unique identifier
        /// for.</param>
        /// <returns>An <see cref="int"/> value representing the unique identifier of the
        /// specified <paramref name="value"/>.</returns>
        public static int ToSecurityTypeId(this SecurityType value)
        {
            return _securityTypeTranslator.Value.TranslateSecurityType(value);
        }

        #endregion
    }
}