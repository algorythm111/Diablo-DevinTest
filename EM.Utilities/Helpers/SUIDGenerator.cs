using System;
using Datadog.Trace.Annotations;

namespace EM.Utilities.Helpers
{
    public static class SUIDGenerator
    {
        [Trace]
        public static string GenerateSuid()
        {
            byte[] b = null;
            string s = string.Empty;
            int x = 0;
            b = Guid.NewGuid().ToByteArray();
            for (x = 0; x <= b.GetLength(0) - 1; x++)
            {
                s = s + ((b[x]).ToString("X").Length < 2 ? "0" + (b[x]).ToString("X") : (b[x]).ToString("X"));
            }
            return s;
        }
    }
}
