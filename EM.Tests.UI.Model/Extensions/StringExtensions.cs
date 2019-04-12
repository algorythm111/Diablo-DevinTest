using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Extensions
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
