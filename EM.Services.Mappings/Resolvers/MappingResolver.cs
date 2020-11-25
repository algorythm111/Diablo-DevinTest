using System;
using System.Web.Security.AntiXss;
using NewRelic.Api.Agent;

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
        [Transaction]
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