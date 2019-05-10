using System.Text.RegularExpressions;

namespace EM.Tests.Core.Extensions
{
    public static class StringExtensions
    {
        private static readonly Regex toSingleLineRegex = new Regex(@"\r?\n\s*", RegexOptions.Compiled);

        public static string ToSingleLine(this string input, string replacement = null)
        {
            return toSingleLineRegex.Replace(input, replacement);
        }
    }
}
