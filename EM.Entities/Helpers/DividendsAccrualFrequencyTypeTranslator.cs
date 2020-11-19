using System;
using EM.BusinessLogic.Securities.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public static class DividendsAccrualFrequencyTypeTranslator
    {
        /// <summary>
        /// Converts the specified <see cref="DividendsAccrualFrequencyType"/> enum value to a string
        /// suitable for writing to an underlying data store.
        /// </summary>
        /// <param name="value">One of the <see cref="DividendsAccrualFrequencyType"/> values representing
        /// the value to convert.</param>
        /// <param name="pascalCase">Optional <see cref="bool"/> value that specifies whether or not to use
        /// pascal casing (<c>false</c>) or all lower case (<c>true</c>). Default is <c>false</c>.</param>
        /// <returns>A <see cref="string"/> representing the <paramref name="value"/> that can be used to write
        /// to the underlying data store.</returns>
        [Transaction]
        public static string ToDbString(this DividendsAccrualFrequencyType value, bool pascalCase = false)
        {
            return pascalCase ? value.GetDescription() : value.GetDescription().ToLower();
        }

        /// <summary>
        /// Converts the specified string to its associated <see cref="DividendsAccrualFrequencyType"/> value.
        /// </summary>
        /// <param name="value">A <see cref="string"/> representing the value to convert.</param>
        /// <returns>A <see cref="DividendsAccrualFrequencyType"/> value associated with the <paramref name="value"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException"><paramref name="value"/> could not be converted to one of the
        /// <see cref="DividendsAccrualFrequencyType"/> enumeration values.</exception>
        [Transaction]
        public static DividendsAccrualFrequencyType ToDividendsAccrualFrequencyType(this string value)
        {
            if (value == null) {
                throw new ArgumentNullException(nameof(value), 
                    "Cannot translate a null or empty string to a DividendsAccrualFrequencyType value");
            }

            switch (value.ToLower().Trim()) {
                case "annually":     return DividendsAccrualFrequencyType.Annually;
                case "daily":        return DividendsAccrualFrequencyType.Daily;
                case "monthly":      return DividendsAccrualFrequencyType.Monthly;
                case "na":           return DividendsAccrualFrequencyType.NA;
                case "quarterly":    return DividendsAccrualFrequencyType.Quarterly;
                case "semiannually": return DividendsAccrualFrequencyType.SemiAnnually;
                default: {
                    throw new ArgumentException($"Cannot convert '{value}' to a DividendsAccrualFrequencyType enum value",
                        nameof(value));
                }
            }
        }
    }
}