using System;
using EM.BusinessLogic.Securities.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    /// <summary>
    /// Methods related to converting <see cref="DividendsPaidUponType"/> enumeration values.
    /// </summary>
    public static class DividendsPaidUponTypeEnumTranslator
    {
        /// <summary>
        /// Converts the specified <see cref="DividendsPaidUponType"/> enum value to a string suitable for
        /// writing to an underlying data store.
        /// </summary>
        /// <param name="value">One of the <see cref="DividendsPaidUponType"/> values representing the value
        /// to convert.</param>
        /// <param name="pascalCase">Optional <see cref="bool"/> value that specifies whether or not to use
        /// pascal casing (<c>false</c>) or all lower case (<c>true</c>). Default is <c>false</c>.</param>
        /// <returns>A <see cref="string"/> representing the <paramref name="value"/> that can be used to write
        /// to the underlying data store.</returns>
        [Transaction]
        public static string ToDbString(this DividendsPaidUponType value, bool pascalCase = false)
        {
            return pascalCase ? value.GetDescription() : value.GetDescription().ToLower();
        }

        /// <summary>
        /// Converts the specified string to its associated <see cref="DividendsPaidUponType"/> value.
        /// </summary>
        /// <param name="value">A <see cref="string"/> representing the value to convert.</param>
        /// <returns>A <see cref="DividendsPaidUponType"/> value associated with the <paramref name="value"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException"><paramref name="value"/> could not be converted to one of the
        /// <see cref="DividendsPaidUponType"/> enumeration values.</exception>
        [Transaction]
        public static DividendsPaidUponType ToDividendsPaidUponType(this string value)
        {
            if (value == null) {
                throw new ArgumentNullException(nameof(value), 
                    "Cannot translate a null or empty string to a DividendsPaidUponType value");
            }

            switch (value.ToLower().Trim()) {
                case "both": return DividendsPaidUponType.Both;
                case "conversion": return DividendsPaidUponType.Conversion;
                case "liquidation": return DividendsPaidUponType.Liquidation;
                case "neither": return DividendsPaidUponType.Neither;
                default: {
                    throw new ArgumentException($"Cannot convert '{value}' to a DividendsPaidUponType enum value",
                        nameof(value));
                }
            }
        }
    }
}