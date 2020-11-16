using System.Web;
using EM.UI.MVC.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Helpers
{
    public static class HttpContextExtensions
    {
        [Transaction]
        public static string GetBearerToken(this HttpContextBase httpContext)
        {
            var cookie = httpContext.RetrieveEncryptedCookie(CookieTypes.Access);
            if (cookie != null)
            {
                var token = cookie.ReadEncryptedCookieValue(CookieValues.AccessToken) ?? "";
                return token;
            }
            return "";
        }
    }
}