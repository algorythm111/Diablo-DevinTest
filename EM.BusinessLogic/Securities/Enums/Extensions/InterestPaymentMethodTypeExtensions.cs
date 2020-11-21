using System;
using System.Collections.Generic;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Securities.Enums.Extensions
{
    /// <summary>
    /// Extension methods on the <see cref="InterestPaymentMethodType"/> enumeration.
    /// </summary>
    public static class InterestPaymentMethodTypeExtensions
    {
        private static readonly Dictionary<InterestPaymentMethodType, string> _interestPaymentMethodMappings =
            new Dictionary<InterestPaymentMethodType, string>
            {
                {InterestPaymentMethodType.Accrued, "Accrued"},
                {InterestPaymentMethodType.PaidInCash, "Paid in Cash"},
                {InterestPaymentMethodType.Unknown, null}
            };

        /// <summary>
        /// Converts the specified <see cref="InterestPaymentMethodType"/> value to its string representation.
        /// </summary>
        /// <param name="value">One of the <see cref="InterestPaymentMethodType"/> values to convert.</param>
        /// <returns>A <see cref="string"/> representing the specified <paramref name="value"/>.</returns>
        [Transaction]
        public static string ToDbString(this InterestPaymentMethodType value)
        {
            return _interestPaymentMethodMappings.ContainsKey(value)
                ? _interestPaymentMethodMappings[value]
                : null;
        }

        /// <summary>
        /// Converts the specified string to a <see cref="InterestPaymentMethodType"/> value.
        /// </summary>
        /// <param name="value">A <see cref="string"/> to convert.</param>
        /// <returns>One of the <see cref="InterestPaymentMethodType"/> values representing the specified
        /// <paramref name="value"/>.</returns>
        [Transaction]
        public static InterestPaymentMethodType ToInterestPaymentMethodType(this string value)
        {
            if (string.IsNullOrWhiteSpace(value)) {
                return InterestPaymentMethodType.Unknown;
            }

            if (_interestPaymentMethodMappings.Any(kvp => kvp.Value.Equals(value, StringComparison.OrdinalIgnoreCase))) {
                return _interestPaymentMethodMappings
                    .First(kvp => kvp.Value.Equals(value, StringComparison.OrdinalIgnoreCase))
                    .Key;
            }

            return InterestPaymentMethodType.Unknown;
        }
    }
}