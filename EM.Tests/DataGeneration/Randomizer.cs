using System;

namespace EM.Tests.DataGeneration
{
    public static class Randomizer
    {
        private static Random _random = new Random();

        public static string RandomString(int length)
        {
            return Guid.NewGuid().ToString().Replace("-", string.Empty).Substring(0, length);
        }

        public static int RandomInt(int min = 0, int max = 99999)
        {
            return _random.Next(min, max);
        }

    }
}
