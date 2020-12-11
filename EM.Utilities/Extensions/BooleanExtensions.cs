using NewRelic.Api.Agent;

namespace EM.Utilities.Extensions
{
    /// <summary>
    /// Extension methods on the <see cref="bool"/> native type.
    /// </summary>
    public static class BooleanExtensions
    {
        /// <summary>
        /// Converts the specified boolean value to an Oracle-compatible flag character representation.
        /// </summary>
        /// <param name="value">A <see cref="bool"/> value to convert.</param>
        /// <returns><c>y</c> if <c>true</c>; otherwise <c>n</c>.</returns>
        [Transaction]
        public static string ToDbString(this bool value)
        {
            return value ? "y" : "n";
        }

        /// <summary>
        /// Converts the specified nullable boolean value to an Oracle-compatible flag character representation.
        /// </summary>
        /// <param name="value">A <see cref="bool?"/> value to convert.</param>
        /// <returns><c>Y</c> if <c>true</c>; <c>N</c> if <c>false</c>; otherwise <c>null</c>.</returns>
        [Transaction]
        public static string ToDbString(this bool? value)
        {
            return value.HasValue ? (value.Value ? "Y" : "N") : null;
        }
    }
}