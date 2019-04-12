using System;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using EM.UI.MVC.Enums;
using EM.UI.MVC.Security;
using EM.Utilities.Extensions;
using log4net;

namespace EM.UI.MVC.Filters
{
    public class TokenRequiredFilter : AuthorizeAttribute
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            try
            {
                var cookie = httpContext.RetrieveEncryptedCookie(CookieTypes.Access);
                string accessToken = cookie.ReadEncryptedCookieValue(CookieValues.AccessToken);
                // either no token or it has expired!
                log.Info("Access Token is " + accessToken);
                if (string.IsNullOrEmpty(accessToken))
                {
                    log.Info("No Acess Token");
                    var refreshCookie = httpContext.RetrieveEncryptedCookie(CookieTypes.Refresh);
                    string refreshToken = refreshCookie.ReadEncryptedCookieValue(CookieValues.RefreshToken);
                    // if the refresh token is gone too, a login will be required
                    if (string.IsNullOrEmpty(refreshToken)) return false;

                    // we DO have a refresh token. Go get a fresh token set. This will be written to our response so we can use these later.
                    var generator = new TokenGenerator(httpContext);
                    var cookies = generator.RequestNewAccessToken(refreshToken);

                    foreach (var newCookie in cookies)
                    {
                        httpContext.Response.Cookies.Add(newCookie);
                    }
                    if (cookies.Count == 0) return false;

                    return true;
                }

                var accessExpires = cookie.ReadEncryptedCookieValue(CookieValues.Expires).ToDateTime();
                if (accessExpires < DateTime.Now)
                {
                    var refreshCookie = httpContext.RetrieveEncryptedCookie(CookieTypes.Refresh);
                    string refreshToken = refreshCookie.ReadEncryptedCookieValue(CookieValues.RefreshToken);

                    var generator = new TokenGenerator(httpContext);
                    var cookies = generator.RequestNewAccessToken(refreshToken);

                    foreach (var newCookie in cookies)
                    {
                        httpContext.Response.Cookies.Add(newCookie);
                    }
                    if (cookies.Count == 0) return false;

                    return true;
                }

            }
            catch (Exception ex)
            {
                log.Warn("Unable to read MVC auth info. Session might be gone.",ex);
                return false;
            }


            // remember, we don't necessarily care if the token has been messed with as the API will validate it. 
            // this cookie is HTTP only and SSL only, so the odds of tampering are quite remote. Plus it's encrypted.
            // see the BaseController to see how token generation is done.
            return true;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            try
            {
                log.Info("Unauthorized Request");
                string actionName = filterContext.RouteData.Values["action"].ToString();
                string controllerName = filterContext.RouteData.Values["controller"].ToString();
                log.Warn("Missing token information, redirecting to login. Controller: " + controllerName + " Action: " + actionName);

            }
            catch (Exception ex)
            {
                log.Error("Unauthorized request, redirecting to login",ex);
            }

            filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new
            {
                controller = "Account",
                action = "Login",
                area = ""
            }));
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            // if [AllowAnonymous] is present the AuthorizeCore will be bypassed.
            base.OnAuthorization(filterContext);
        }
    }
}