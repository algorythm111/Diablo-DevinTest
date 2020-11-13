using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Utilities
{
    public static class ConstantProvider
    {
        /// <remarks>
        /// This pattern must support both c# regexes and persistence layer regexes.
        /// </remarks>
        public static string SimpleEmailRegexPattern = @"^[^.].{1,}@.{1,}[^.](:?\.\w{1,}){0,1}$";
        /// <remarks>
        /// This pattern must support both c# regexes and persistence layer regexes.
        /// </remarks>
        public static string SimplePhoneRegexPattern = @"^\d{10,14}$";
        /// <summary>
        /// This is the name for the "system" user
        /// </summary>
        public static string SystemUserName = "System";
    }
}
