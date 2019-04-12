using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security.AntiXss;

namespace EM.Services.Helpers
{
    /// <summary>
    /// 
    /// </summary>
    public static class MappingResolver
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="unsanitizedString"></param>
        /// <returns></returns>
        public static string SanitizeInput(string unsanitizedString)
        {
            if (!string.IsNullOrEmpty(unsanitizedString))
            {
                return AntiXssEncoder.HtmlEncode(unsanitizedString, true);
            }
            return String.Empty; 
        }
    }
}