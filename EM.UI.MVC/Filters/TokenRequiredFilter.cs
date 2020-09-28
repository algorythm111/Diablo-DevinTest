using System;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Certent.EM.Logging;
using EM.UI.MVC.Enums;
using EM.UI.MVC.Security;
using EM.Utilities.Extensions;
using Microsoft.Extensions.Hosting;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using Serilog;

namespace EM.UI.MVC.Filters
{
    public class TokenRequiredFilter : AuthorizeAttribute
    {
        private readonly ILogger _logger;

        public TokenRequiredFilter(ILogger logger)
        {
            _logger = logger.ForContext<TokenRequiredFilter>();
        }

        [Trace]
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            try
            {
                var cookie = httpContext.RetrieveEncryptedCookie(CookieTypes.Access);
                string accessToken = cookie.ReadEncryptedCookieValue(CookieValues.AccessToken);
                // either no token or it has expired!
                using (_logger.CreateContext(cb => cb.WithPii()))
                {
                    _logger.Information("Access Token is {accessToken}", accessToken);
                }

                if (string.IsNullOrEmpty(accessToken))
                {
                    _logger.Information("No Acess Token");
                    var refreshCookie = httpContext.RetrieveEncryptedCookie(CookieTypes.Refresh);
                    string refreshToken = refreshCookie.ReadEncryptedCookieValue(CookieValues.RefreshToken);
                    // if the refresh token is gone too, a login will be required
                    if (string.IsNullOrEmpty(refreshToken)) return false;

                    // we DO have a refresh token. Go get a fresh token set. This will be written to our response so we can use these later.
                    var generator = new TokenGenerator(httpContext, _logger);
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

                    var generator = new TokenGenerator(httpContext, _logger);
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
                _logger.Warning(ex, "Unable to read MVC auth info. Session might be gone.");
                return false;
            }


            // remember, we don't necessarily care if the token has been messed with as the API will validate it. 
            // this cookie is HTTP only and SSL only, so the odds of tampering are quite remote. Plus it's encrypted.
            // see the BaseController to see how token generation is done.
            return true;
        }

        [Trace]
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            try
            {
                _logger.Information("Unauthorized Request");
                string actionName = filterContext.RouteData.Values["action"].ToString();
                string controllerName = filterContext.RouteData.Values["controller"].ToString();

                var requestInfo = new
                {
                    RequestUrl = filterContext.HttpContext.Request.Url,
                    filterContext.HttpContext.Request.QueryString,
                    filterContext.HttpContext.Request.UserAgent,
                    HostName = filterContext.HttpContext.Request.UserHostName,
                    HostAddress = filterContext.HttpContext.Request.UserHostAddress
                };

                _logger.Debug("[TOKENREQUIREDFILTER] Missing token information. Incoming request info : {requestInfo}", requestInfo);
                _logger.Warning("Missing token information, redirecting to login. Controller: {controllerName} Action: {actionName}", controllerName, actionName);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Unauthorized request, redirecting to login");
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