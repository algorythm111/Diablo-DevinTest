using NewRelic.Api.Agent;

namespace EM.Utilities.Extensions
{
    public static class NumericExtensions
    {
        /// <summary>
        /// If less than zero, returns zero.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [Transaction]
        public static decimal ClampToZero(this decimal value)
        {
            decimal output = value;
            if (output < 0) output = 0;
            return output;
        }

        /// <summary>
        /// If less than zero, returns zero.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [Transaction]
        public static int ClampToZero(this int value)
        {
            int output = value;
            if (output < 0) output = 0;
            return output;
        }

        /// <summary>
        /// Compare doubles with a precision (epsilon)
        /// </summary>
        /// <param name="value1"></param>
        /// <param name="value2"></param>
        /// <param name="epsilon"></param>
        /// <returns></returns>
        [Transaction]
        public static bool CompareDouble(this double value1, double value2, double epsilon = 0.0001d)
        {
            return System.Math.Abs(value2 - value1) < epsilon;
        }
    }
}
