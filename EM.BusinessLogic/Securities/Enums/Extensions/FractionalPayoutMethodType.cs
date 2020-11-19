using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Securities.Enums.Extensions
{
    /// <summary>
    /// Defines extension methods for the <see cref="FractionalPayoutMethodType"/> enumeration.
    /// </summary>
    public static class FractionalPayoutMethodTypeExtensions
    {
        /// <summary>
        /// Converts the specified <see cref="FractionalPayoutMethodType"/> value to its string representation.
        /// </summary>
        /// <param name="value">One of the <see cref="FractionalPayoutMethodType"/> values to convert.</param>
        /// <returns>A <see cref="string"/> representing the specified <paramref name="value"/>.</returns>
        [Transaction]
        public static string ToDbString(this FractionalPayoutMethodType value)
        {
            return value.GetDescription();
        }

        /// <summary>
        /// Converts the specified string to a <see cref="FractionalPayoutMethodType"/> value.
        /// </summary>
        /// <param name="value">A <see cref="string"/> to convert.</param>
        /// <returns>One of the <see cref="FractionalPayoutMethodType"/> values representing the specified
        /// <paramref name="value"/>.</returns>
        [Transaction]
        public static FractionalPayoutMethodType ToFractionalPayoutMethodType(this string value)
        {
            return value.GetValueFromDescription<FractionalPayoutMethodType>();
        }
    }
}