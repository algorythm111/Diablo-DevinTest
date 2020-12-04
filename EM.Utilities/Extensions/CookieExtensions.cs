using System;
using System.Web;
using NewRelic.Api.Agent;

namespace EM.Utilities.Extensions
{
    public static class CookieExtensions
    {
        /// <summary>
        /// Decrypts a value that resides within a particular cookie based on the given value key.
        /// </summary>
        /// <param name="cookie"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        [Transaction]
        public static string ReadEncryptedCookieValue(this HttpCookie cookie, string key)
        {
            if (cookie == null) return "";
            if (cookie.Values[key] != null)
            {
                return cookie.Values[key];    
            }
            return "";
        }

        /// <summary>
        /// Tries to retrieve a cookie and returns it if the key exists. Otherwise, null.
        /// </summary>
        /// <param name="context"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        [Transaction]
        public static HttpCookie RetrieveEncryptedCookie(this HttpContextBase context, string key)
        {
            var cookie = context.Request.Cookies.Get(key);
            return cookie;
        }

        [Transaction]public static void ClearCookies(this HttpResponseBase response, HttpRequestBase request)
        {
            // you can't just a remove a cookie as it's held client side. Instead, we update the expiration date
            // to force the client side browser to kill them for us.
            if (request.Cookies != null)
            {
                foreach (var cookieKey in request.Cookies.AllKeys)
                {
                    if (cookieKey.ToLower().Contains("requestverificationtoken")) continue;
                    if (cookieKey.ToLower().Contains("bni_persistence")) continue;
                    var deadCookie = new HttpCookie(cookieKey);
                    deadCookie.Expires = DateTime.Now.AddDays(-1);
                    response.Cookies.Add(deadCookie);
                }
            }
        }
    }
}
