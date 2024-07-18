using System.Threading.Tasks;
using System.Web;
using EM.Utilities.Extensions;
using Microsoft.Owin.Security.OAuth;

namespace EM.Services.Providers
{
    /// <inheritdoc cref="OAuthBearerAuthenticationProvider"/>
    public class BearerAuthenticationProvider : OAuthBearerAuthenticationProvider
    {
        /// <inheritdoc cref="OAuthBearerAuthenticationProvider"/>
        public override Task RequestToken(OAuthRequestTokenContext context)
        {
            // If the Authorization header is present, the Token property will be set before this method is called.
            // In that case, we use the token from the header and ignore the cookie.
            if (string.IsNullOrEmpty(context.Token))
            {
                var accessCookieValue = context.OwinContext.Request.Cookies["Access"];

                if (accessCookieValue != null)
                {
                    var cookie = new HttpCookie("Access", accessCookieValue);
                    var token = cookie.ReadEncryptedCookieValue("AccessToken");

                    // If there is an Access cookie that contains an AccessToken, use it for authentication.
                    // Otherwise, the Token property will remain null and the request will be rejected.
                    if (!string.IsNullOrEmpty(token))
                    {
                        context.Token = token;
                    }
                }
            }

            return base.RequestToken(context);
        }
    }
}