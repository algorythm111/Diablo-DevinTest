using System;
using System.IO;
using System.Text;
using System.Threading;

namespace EM.Tests.Core
{
    /// <summary>
    /// Thread-safe pseudo-random number generator
    /// </summary>
    public static class StaticRandom
    {
        private static int seed = Environment.TickCount;
        private static readonly ThreadLocal<Random> random =
            new ThreadLocal<Random>(() => new Random(Interlocked.Increment(ref seed)));

        /// <summary>
        /// Returns a random integer that is within a specified range.
        /// </summary>
        /// <param name="minValue">The inclusive lower bound of the random number returned.</param>
        /// <param name="maxValue">The exclusive upper bound of the random number returned. maxValue must be greater than or equal to minValue.</param>
        /// <returns>A 32-bit signed integer greater than or equal to minValue and less than maxValue; that is, the range of return values includes minValue but not maxValue. If minValue equals maxValue, minValue is returned.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">minValue is greater than maxValue.</exception>
        public static int GetInt(int minValue, int maxValue)
        {
            return random.Value.Next(minValue, maxValue);
        }

        /// <summary>
        /// Random int converted to string. [minValue, maxValue)
        /// </summary>
        /// <param name="minValue">The inclusive lower bound of the random number returned.</param>
        /// <param name="maxValue">The exclusive upper bound of the random number returned. Must be >= minValue</param>
        /// <returns></returns>
        public static string GetIntAsString(int minValue, int maxValue)
        {
            return GetInt(minValue, maxValue).ToString();
        }

        /// <summary>
        /// Generates random double value
        /// </summary>
        /// <param name="minimum">Minimum value to generate</param>
        /// <param name="maximum">Maximum value to generate</param>
        /// <returns></returns>
        public static double GetDouble(double minimum, double maximum)
        {
            return random.Value.NextDouble() * (maximum - minimum) + minimum;
        }

        /// <summary>
        /// Generates random string
        /// </summary>
        /// <returns></returns>
        public static string GetString()
        {
            return Path.GetRandomFileName().Replace(".", "");
        }

        public static string GetCharacters(string characterSet, int len)
        {
            var result = new StringBuilder(len);
            for (var i = 0; i < len; ++i)
                result.Append(characterSet[random.Value.Next(characterSet.Length)]);
            return result.ToString();
        }

        public static string GetUppercaseLatinLetters(int len)
        {
            return GetCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZ", len);
        }

        public static string GetLowercaseLatinLetters(int len)
        {
            return GetCharacters("abcdefghijklmnopqrstuvwxyz", len);
        }

        public static string GetDigits(int len)
        {
            return GetCharacters("0123456789", len);
        }

        /// <summary>
        /// Generates random decimal value
        /// </summary>
        /// <param name="minimum">Minimum value to generate</param>
        /// <param name="maximum">Maximum value to generate</param>
        public static decimal GetDecimal(decimal minimum, decimal maximum, int? precision = null)
        {
            var value = (decimal)GetDouble((double)minimum, (double)maximum);
            if (precision == null)
                return value;
            else
                return Math.Truncate(value * (decimal)Math.Pow(10, precision.Value)) / (decimal)Math.Pow(10, precision.Value);
        }

        public static string GetAlphanumericString(int len)
        {
            return GetCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789", len);
        }
    }
}
