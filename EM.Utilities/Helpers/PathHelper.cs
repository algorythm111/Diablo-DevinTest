using System;
using System.IO;
using Datadog.Trace.Annotations;

namespace EM.Utilities.Helpers
{
    public static class PathHelper
    {
        [Trace]
        public static string SanitizeFileName(string name)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));

            return string.Concat(name.Split(Path.GetInvalidFileNameChars()));
        }
    }
}
