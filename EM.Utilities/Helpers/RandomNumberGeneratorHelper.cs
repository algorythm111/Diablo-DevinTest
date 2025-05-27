using Datadog.Trace.Annotations;
using System;
using System.Security.Cryptography;

namespace EM.Utilities.Helpers
{
    public static class RandomNumberGeneratorHelper
    {
        //
        // Summary:
        //     Returns a secure Random Integer
        //
        //
        // Parameters:
        //   minValue:
        //     The lower bound of the random number returned.
        //
        //   maxValue:
        //     The upper bound of the random number returned.  maxValue must be greater than minValue.
        [Trace]
        public static int GetSecureRandomInt(int minValue, int maxValue)
        {
            if (minValue >= maxValue)
                throw new ArgumentOutOfRangeException(nameof(minValue), "minValue must be less than maxValue");

            // Generate a random 4-byte integer
            byte[] randomBytes = new byte[4];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            // Convert to a positive integer
            int randomInt = BitConverter.ToInt32(randomBytes, 0) & int.MaxValue;

            // Scale the random number to the desired range
            long range = (long)maxValue - minValue; // Use long to avoid overflow
            return (int)((Math.Abs((long)randomInt) % range) + minValue);
        }

        //
        // Summary:
        //     Returns a random double value between 0.0 and 1.0, inclusive.
        //
        //
        [Trace]
        public static double GetSecureRandomDouble()
        {
            // Generate a random 4-byte integer
            byte[] randomBytes = new byte[4];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            // Convert the bytes to a positive 64-bit integer
            ulong randomInt = BitConverter.ToUInt64(randomBytes, 0) & ulong.MaxValue;

            // Scale the normalized value between [0,1]
            return  randomInt / (double)ulong.MaxValue;
        }
    }
}
