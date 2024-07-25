using Certent.EM.Logging;
using EM.UI.MVC.Enums;
using EM.UI.MVC.Exceptions;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using EM.LegacyBridge;
using EM.UI.MVC.Helpers;

namespace EM.UI.MVC.Security
{
    public class TokenGenerator
    {
        private readonly HttpContextBase _httpContext;
        private readonly ILogger _logger;

        public TokenGenerator(HttpContextBase httpContext, ILogger logger)
        {
            _httpContext = httpContext;
            _logger = logger.ForContext<TokenGenerator>();
        }

        [Transaction]
        public IList<HttpCookie> RequestNewAccessToken(string userName, string password, string community = "")
        {
            var cookieContainer = new CookieContainer();
            var handler = new HttpClientHandler { CookieContainer = cookieContainer };
            
            string baseUrl = _httpContext.GetAPIPath();

            var httpClient = HttpClientFactory.Create(handler);
            httpClient.BaseAddress = new Uri(baseUrl);
            
            httpClient.DefaultRequestHeaders.Accept.Clear();

            string clientIp = _httpContext.Request.GetClientIpAddress();

            var parameters = new StringBuilder();
            parameters.Append("username=");
            parameters.Append(userName);
            parameters.Append("&password=");
            parameters.Append(HttpUtility.UrlEncode(password));
            parameters.Append("&grant_type=password");
            parameters.Append("&client_ip=");
            parameters.Append(clientIp);
            if (!string.IsNullOrEmpty(community))
            {
                parameters.Append("&community=");
                parameters.Append(community);
            }


            
            var postContent = new StringContent(parameters.ToString());
            var response = httpClient.PostAsync("token", postContent).Result;

            if (response.StatusCode != HttpStatusCode.OK)
            {
                _logger.Error("Error requesting token. Status code = {StatusCodeStr}", response.StatusCode.ToString());
                throw TokenRequestExceptionFactory.GetException(response, _logger);
            }

            IList<HttpCookie> returnedCookies = new List<HttpCookie>();
            try
            {
                var responseString = response.Content.ReadAsStringAsync().Result;
                var returnValues = JsonConvert.DeserializeObject<Dictionary<string, string>>(responseString);

                // there should be a cookie that came back with SUID. If so, we got a good response.
                var suidCookie = cookieContainer.GetCookies(new Uri(baseUrl))[LegacySession.GetEncryptedSUIDCookieName()];

                _logger.Debug("Received SUID cookie {CookieName}", suidCookie?.Name);
                
                var accessToken = returnValues["access_token"] ?? "";
                var expiresIn = returnValues["expires_in"] ?? "2700";
                var refreshToken = returnValues["refresh_token"] ?? "";

                returnedCookies = GenerateCookies(accessToken, refreshToken, expiresIn, suidCookie);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Unable to process cookies from API response");
            }


            return returnedCookies;
        }

        [Transaction]
        public IList<HttpCookie> RequestNewAccessToken(string refreshToken)
        {
            var cookieContainer = new CookieContainer();
            var handler = new HttpClientHandler { CookieContainer = cookieContainer };

            string baseUrl = _httpContext.GetAPIPath();

            var httpClient = HttpClientFactory.Create(handler);
            httpClient.BaseAddress = new Uri(baseUrl);
            
            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var parameters = new StringBuilder();
            parameters.Append("refresh_token=");
            parameters.Append(refreshToken);
            parameters.Append("&grant_type=refresh_token");
            var postContent = new StringContent(parameters.ToString());
            var response = httpClient.PostAsync("token", postContent).Result;

            if (response.StatusCode != HttpStatusCode.OK)
            {
                string reason = response.ReasonPhrase;
                string msg = response.Content.ReadAsStringAsync().Result;
                using (_logger.CreateContext(cb => cb.WithResponse(msg, "string")))
                {
                    _logger.Error("Bad refresh token. Reason = {reason} Content = {msg}", reason, msg);
                }
                return new List<HttpCookie>();
            }

            // there should be a cookie that came back with SUID. If so, we got a good response.
            var suidCookie = cookieContainer.GetCookies(new Uri(baseUrl))[0];

            var responseString = response.Content.ReadAsStringAsync().Result;
            var returnValues = JsonConvert.DeserializeObject<Dictionary<string, string>>(responseString);

            var newAccessToken = returnValues["access_token"] ?? "";
            var expiresIn = returnValues["expires_in"] ?? "2700";
            var newRefreshToken = returnValues["refresh_token"] ?? "";

            var cookies = GenerateCookies(newAccessToken, newRefreshToken, expiresIn, suidCookie);
            return cookies;
        }

        [Trace]
        private IList<HttpCookie> GenerateCookies(string accessToken, string refreshToken, string expires, Cookie suidCookie)
        {
            //string domain = suidCookie.Domain;
            DateTime tokenExpiration = DateTime.Now.AddSeconds(expires.ToInt());
            
            _logger.Debug("Token expires at {TokenExpiration}", tokenExpiration);

            // create SUID cookie
            var secCookie = new HttpCookie(suidCookie.Name, suidCookie.Value);
            secCookie.HttpOnly = true;
            //secCookie.Expires = tokenExpiration;
            secCookie.Secure = true;
#if DEBUG
            secCookie.Secure = false;
#endif

            // create Bearer token
            var authCookie = new HttpCookie(CookieTypes.Access);
            authCookie.Values.Add(CookieValues.AccessToken, accessToken);
            authCookie.Values.Add(CookieValues.Expires, tokenExpiration.ToString(CultureInfo.InvariantCulture));
            authCookie.HttpOnly = true;
            //authCookie.Expires = tokenExpiration.AddSeconds(ConfigurationManager.AppSettings["RefreshTokenBuffer"].ToInt() * -1);
            authCookie.Secure = true;
#if DEBUG
            authCookie.Secure = false;
#endif

            // the refresh token is kept alive longer so we can actually refresh when the authCookie vanishes after the shorter expiration
            var refreshCookie = new HttpCookie(CookieTypes.Refresh);
            refreshCookie.Values.Add(CookieValues.RefreshToken, refreshToken);
            refreshCookie.Values.Add(CookieValues.Expires, tokenExpiration.AddDays(1).ToString(CultureInfo.InvariantCulture));
            refreshCookie.HttpOnly = false;
            //refreshCookie.Expires = tokenExpiration; // when this it hit, the cookie is GONE
            refreshCookie.Secure = true;
#if DEBUG
            refreshCookie.Secure = false;
#endif

            var cookies = new List<HttpCookie>();
            cookies.Add(secCookie);
            cookies.Add(authCookie);
            cookies.Add(refreshCookie);

            _logger.Debug("Generated cookies: {CookieNames}", string.Join("; ", cookies.Select(c => c.Name)));

            return cookies;
        }

        public static string GetAntiForgeryToken(HttpContextBase request)
        {
            var bearerToken = request.GetBearerToken();
            if (!string.IsNullOrEmpty(bearerToken))
            {
                var api = new API(request.GetAPIPath(), bearerToken, request.Request.Cookies);
                var res = api.GetData<string>("account/antiForgeryToken", null, out var code);
                if (code == HttpStatusCode.OK)
                    return res;
            }
            return string.Empty;
        }
    }
}