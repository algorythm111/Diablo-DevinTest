using System;
using System.Linq;
using System.Net;

namespace EM.Tests.UI.Model.Components
{
    public static class CookieCollectionExtensions
    {
        public static OpenQA.Selenium.Cookie[] ToWebDriverCookies(this CookieCollection cookieCollection)
        {
            return cookieCollection.Cast<Cookie>().Select(ToWebDriverCookie).ToArray();
        }

        private static OpenQA.Selenium.Cookie ToWebDriverCookie(Cookie cookie)
        {
            DateTime? expiry = null;
            if (cookie.Expires > DateTime.MinValue)
            {
                expiry = cookie.Expires;
            }
            return new OpenQA.Selenium.Cookie(cookie.Name, cookie.Value, cookie.Path, expiry);
        }
    }
}
