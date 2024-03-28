using System;
using System.Net;
using System.Web.Mvc;
using EM.DTO;
using EM.DTO.Users;
using EM.UI.MVC.Enums;
using EM.UI.MVC.Helpers;
using EM.UI.MVC.Security;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;
using Serilog;

namespace EM.UI.MVC.Controllers
{
    public abstract class BaseController : Controller
    {
        protected readonly ILogger _logger;

        public BaseController(ILogger logger = null)
        {
            _logger = logger ?? Log.Logger.ForContext<BaseController>();
        }

        private UserSessionDTO _session;
        public UserSessionDTO UserSession
        {
            get
            {
                if (_session != null) return _session;
                try
                {
                    // get from the cache first
                    var bearerCookie = HttpContext.RetrieveEncryptedCookie(CookieTypes.Access);
                    string bearerToken = "";
                    if (bearerCookie != null)
                    {
                        bearerToken = bearerCookie.ReadEncryptedCookieValue(CookieValues.AccessToken);
                        _session = UserCache.GetUserSession(bearerToken);
                        if (_session != null) return _session;
                    }

                    try
                    {
                        HttpStatusCode code;
                        var api = new API(HttpContext.GetAPIPath(),HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
                        var sessionResponse = api.GetData<MetaData<UserSessionDTO>>("account",null, out code);
                        if (code != HttpStatusCode.OK) return new UserSessionDTO();
                        var session = sessionResponse.Data;
                        _logger.Debug("Retrieving user session data");
                        if (session != null)
                        {
                            _session = session;
                            if (!string.IsNullOrEmpty(bearerToken)) UserCache.CacheUserSession(bearerToken, session);
                            return _session;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.Warning(ex, "Unable to retrieve session");
                    }
                    
                    // default if we can't pull a session
                    return new UserSessionDTO();
                }
                catch (Exception ex)
                {
                    _logger.Warning(ex, "Unable to retreive user session from MVC side.");
                    throw;
                } 

            }
        }


        /// <summary>
        /// Given a valid username & password, this will generate a fresh Bearer & Refresh token and store it in your cookies. 
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        [Transaction]
        public bool RequestNewAccessToken(string userName, string password)
        {
            Response.ClearCookies(Request);
            var generator = new TokenGenerator(Request.RequestContext.HttpContext, _logger);
            var cookies = generator.RequestNewAccessToken(userName, password);

            if (cookies.Count == 0) return false;

            foreach (var cookie in cookies)
            {
                HttpContext.Response.Cookies.Add(cookie);
            }

            return true;
        }

        /// <summary>
        /// Given a valid username & password, this will generate a fresh Bearer & Refresh token and store it in your cookies. 
        /// This also handles community related URL's
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <param name="community"></param>
        /// <returns></returns>
        [Transaction]
        public bool RequestNewAccessToken(string userName, string password, string community)
        {
            Response.ClearCookies(Request);
            var generator = new TokenGenerator(Request.RequestContext.HttpContext, _logger);
            var cookies = generator.RequestNewAccessToken(userName, password, community);

            if (cookies.Count == 0) return false;

            foreach (var cookie in cookies)
            {
                HttpContext.Response.Cookies.Add(cookie);
            }

            return true;
        }

        /// <summary>
        /// Given a valid refresh token, this will generate a fresh Bearer & Refresh token and store it in your cookies.
        /// </summary>
        /// <param name="refreshToken">Valid refresh token</param>
        /// <returns></returns>
        [Transaction]
        public bool RequestNewAccessToken(string refreshToken)
        {
            Response.ClearCookies(Request);
            var generator = new TokenGenerator(Request.RequestContext.HttpContext, _logger);
            var cookies = generator.RequestNewAccessToken(refreshToken);

            if (cookies.Count == 0) return false;

            foreach (var cookie in cookies)
            {
                HttpContext.Response.Cookies.Add(cookie);    
            }

            return true;
        }
    }
}