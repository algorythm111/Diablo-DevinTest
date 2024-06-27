using System;
using System.IO;
using NewRelic.Api.Agent;

namespace EM.Utilities.Helpers
{
    public static class PathHelper
    {
        [Transaction]
        public static string SanitizeFileName(string name)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));

            return string.Concat(name.Split(Path.GetInvalidFileNameChars()));
        }
    }
}
