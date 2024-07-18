using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Owin;
using NewRelic.Api.Agent;

namespace EM.Utilities.Extensions
{
    /// <summary>
    /// Helpers for HTTP-esque objects
    /// </summary>
    public static class HttpRequestMessageExtensions
    {
        private const string HttpContextPropertyKey = "MS_HttpContext";
        private const string OwinContextPropertyKey = "MS_OwinContext";
        private const string HttpContextBaseEnvironmentKey = "System.Web.HttpContextBase";

        /// <summary>
        /// Get the client IP address from the request (if an X-Forwarded-For header is present, it will be used)
        /// </summary>
        [Transaction]
        public static string GetClientIpAddress(this HttpRequestMessage request)
        {
            return request.GetHttpContextBase()?.Request.GetClientIpAddress();
        }
        
        /// <summary>
        /// Get the client IP address from the request (if an X-Forwarded-For header is present, it will be used)
        /// </summary>
        [Transaction]
        public static string GetClientIpAddress(this IOwinRequest request)
        {
            return request.GetHttpContextBase()?.Request.GetClientIpAddress();
        }
        
        /// <summary>
        /// Get the client IP address from the request (if an X-Forwarded-For header is present, it will be used)
        /// </summary>
        [Transaction]
        public static string GetClientIpAddress(this HttpRequestBase request)
        {
            var forwardedForHeader = request.Headers.Get("X-Forwarded-For");
            if (!string.IsNullOrWhiteSpace(forwardedForHeader))
            {
                var forwardedForAddress = forwardedForHeader
                    .Split(',')
                    .FirstOrDefault() // The first address is the client's IP address; the rest are proxy addresses
                    ?.Trim();
                
                if (!string.IsNullOrWhiteSpace(forwardedForAddress))
                {
                    return RemovePortFromIpAddress(forwardedForAddress);
                }
            }

            return request.UserHostAddress;
        }

        private static HttpContextBase GetHttpContextBase(this HttpRequestMessage request)
        {
            // Web-hosting. Needs reference to System.Web.dll
            if (request.Properties.TryGetValue(HttpContextPropertyKey, out var httpContextValue))
            {
                if (httpContextValue is HttpContextBase httpContext)
                {
                    return httpContext;
                }
            }

            // Self-hosting using Owin. Needs reference to Microsoft.Owin.dll. 
            if (request.Properties.TryGetValue(OwinContextPropertyKey, out var owinContextValue))
            {
                if (owinContextValue is IOwinContext owinContext)
                {
                    return owinContext.Request.GetHttpContextBase();
                }
            }

            return null;
        }

        private static HttpContextBase GetHttpContextBase(this IOwinRequest request)
        {
            if (request.Environment.TryGetValue(HttpContextBaseEnvironmentKey, out var contextValue))
            {
                return contextValue as HttpContextBase;
            }

            return null;
        }
        
        /// <summary>
        /// Returns the IP address without the port number
        /// </summary>
        /// <example>
        /// 127.0.0.1 -> 127.0.0.1<br/>
        /// 127.0.0.1:5000 -> 127.0.0.1<br/>
        /// ::1 -> ::1<br/>
        /// [::1] -> ::1<br/>
        /// [::1]:5000 -> ::1<br/>
        /// </example>
        public static string RemovePortFromIpAddress(this string ip)
        {
            var regex = new Regex(@"^(\[[\w\d%.:]+\]|[\d.]+)(:\d+)?$", RegexOptions.Compiled);
            var match = regex.Match(ip.Trim());
            return match.Success ? match.Groups[1].Value.Trim('[', ']') : ip;
        }
    }
}