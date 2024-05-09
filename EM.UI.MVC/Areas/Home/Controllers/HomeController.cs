using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using EM.DTO.Users;
using EM.LegacyBridge;
using EM.UI.MVC.Areas.Home.Models;
using EM.UI.MVC.Controllers;
using EM.UI.MVC.Enums;
using EM.UI.MVC.Helpers;
using EM.Utilities.Extensions;
using Serilog;
using EM.UI.MVC.Models.Common;
using Certent.EM.Logging;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Areas.Home.Controllers
{
    public class HomeController : BaseController
    {
        public HomeController()
            : base(Log.Logger.ForContext<HomeController>())
        { }

        [HttpGet]
        [Transaction(Web = true)]
        public async Task<ActionResult> Index(CancellationToken cancelToken)
        {
            var bearerCookie = HttpContext.RetrieveEncryptedCookie(CookieTypes.Access);
            string bearerToken = "";
            if (bearerCookie != null)
            {
                bearerToken = bearerCookie.ReadEncryptedCookieValue(CookieValues.AccessToken);
                UserCache.InvalidateUserSessionCache(bearerToken);
            }

            CancellationToken disconnectedToken = Response.ClientDisconnectedToken;
            var sourceToken = CancellationTokenSource.CreateLinkedTokenSource(cancelToken, disconnectedToken);
            if (sourceToken.IsCancellationRequested)
            {
                _logger.Debug("Cancellation requested, redirecting to login");
                return RedirectToAction("Login", "Account", new { Area = "" });
            }

            _logger.Debug("Loading index for home page");
            var api = new API(HttpContext.GetAPIPath(),HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
            var staleSessionTask = api.PostDataAsync<string>("account");
            var cssHelper = new CustomCSSHelper(api);
            var model = new HomePageViewModel();

            if (UserSession.SUID == null || UserSession.Role == null || string.IsNullOrEmpty(UserSession.SUID))
            {
                _logger.Debug("User session not found, redirecting to login");
                return RedirectToAction("Login", "Account", new { Area = "" });
            }

            // match up the access token SUID vs SUID cookie
            var suidCookie = LegacySession.ReadEncryptedSUIDCookie(Request);
            if (suidCookie != UserSession.SUID)
            {
                _logger.Debug("SUID mismatch, redirecting to login");
                return RedirectToAction("Login", "Account", new { Area = "" });
            }

            if (UserSession.Role == null || UserSession.Role.Id == 0)
            {
                _logger.Debug("User role not found, redirecting to LegacyProfileSetup");
                return RedirectToAction("LegacyProfileSetup", "Profile", new { Area = "SessionProfile" });
            }
            model.SUID = UserSession.SUID;

            // queue up our async tasks
            await staleSessionTask;
            var uiTask = api.GetDataAsync<UserSessionUIDetailDTO>("account/ui", cancelToken: sourceToken.Token).ConfigureAwait(false);
            var messagesTask = api.GetDataAsync<List<UserMessageDTO>>("account/usermessages", cancelToken: sourceToken.Token).ConfigureAwait(false);
            var cssTask = cssHelper.GetCustomCSSAsync(sourceToken.Token).ConfigureAwait(false);
            var homePageTextTask = api.GetDataAsync<string>("home", cancelToken: sourceToken.Token).ConfigureAwait(false);

            // 22 is the SOA role
            HttpStatusCode code;
            if (UserSession.Role.Id == 22)
            {
                _logger.Debug("User is SOA. Checking for plan/security validation");
                model.IsSOA = true;
                StringBuilder alertBuilder = new StringBuilder();

                // commenting out the following two validations as there is no reason for them to be when logging as SOA.
                //var secTask = api.GetDataAsync<string>("securities/validation", cancelToken: sourceToken.Token).ConfigureAwait(false);
                //var planTask = api.GetDataAsync<string>("plan/validation", cancelToken: sourceToken.Token).ConfigureAwait(false);

                //var securitiesAlert = await secTask;
                //var planAlert = await planTask;
                //if (securitiesAlert == null || planAlert == null) return RedirectToAction("Login", "Account", new { Area = "" });
                //if (securitiesAlert.StatusCode != HttpStatusCode.OK || planAlert.StatusCode != HttpStatusCode.OK) return RedirectToAction("Login", "Account", new { Area = "" });
                //if (securitiesAlert.Data == null || planAlert.Data == null) return RedirectToAction("Login", "Account", new { Area = "" });

                //if (securitiesAlert.Data.Length > 0) alertBuilder.Append(securitiesAlert.Data);
                //if (planAlert.Data.Length > 0) alertBuilder.Append(planAlert.Data);

                if (alertBuilder.Length != 0)
                {
                    model.AlertText = alertBuilder.ToString().Trim();
                }
                else
                {
                    _logger.Debug("Registering session var for acknowledging config errors for SOA");
                    // we are not in fact acknowledging an error, but instead setting a session var which is needed for the legacy site to work
                    api.CallMethod<bool>("account/validation/errorcompanyack", HttpMethod.Post, out code);
                }
            }
            
            if (UserSession.Role.Id == (int)RoleEnum.ESPP_Plan_Admin || UserSession.Role.Id == (int)RoleEnum.ESPP_ACCOUNTING_ADMIN)
            {
                StringBuilder alertBuilder = new StringBuilder();
                var esppAlert = await api.GetDataAsync<string>("espp/validation", cancelToken: sourceToken.Token).ConfigureAwait(false);
                if (esppAlert == null || esppAlert.Data == null)
                {
                    _logger.Debug("ESPP validation failed, redirecting to login");
                    return RedirectToAction("Login", "Account", new { Area = "" });
                }
                if (!string.IsNullOrEmpty(esppAlert.Data)) alertBuilder.Append(esppAlert.Data);

                if (alertBuilder.Length != 0)
                {
                    model.AlertText = alertBuilder.ToString().Trim();
                }
                else
                {
                    // we are not in fact acknowledging an error, but instead setting a session var which is needed for the legacy site to work
                    api.CallMethod<bool>("account/validation/erroresppack", HttpMethod.Post, out code);
                }
            }

            // TODO - when sys is decommissioned, re-enable token regeneration on the default page
            // regenerate a fresh set of tokens with updated timeouts
            //log.Debug("Refreshing token pairs with proper timeouts");
            //var refreshCookie = HttpContext.RetrieveEncryptedCookie(CookieTypes.Refresh);
            //string refreshToken = refreshCookie.ReadEncryptedCookieValue(CookieValues.RefreshToken);
            //bool success = RequestNewAccessToken(refreshToken);
            //if (!success)
            //{
            //    return RedirectToAction("Login", "Account", new {Area = ""});
            //}
            
            var ui = await uiTask;
            if (ui.StatusCode != HttpStatusCode.OK)
            {
                _logger.Debug("Unable to retrieve user profile, status code: {StatusCodeStr}, redirecting to login", ui.StatusCode.ToString());
                return RedirectToAction("Login", "Account", new { Area = "" });
            }

            if (ui.Data == null)
            {
                _logger.Debug("Unable to retrieve user profile, no data returned, redirecting to login");
                return RedirectToAction("Login", "Account", new { Area = "" });
            }

            if (Request.UrlReferrer != null)
            {
                // handle SSO requests from sys project, if present
                if (Request.UrlReferrer.AbsoluteUri.ToLower().Contains("acs.aspx"))
                {
                    var redirector = new LegacyRedirectHelper(HttpContext.GetAPIPath(), HttpContext.GetBearerToken());
                    var redirect = redirector.DetermineRedirect(ui.Data.IsEmployeeOnly,ui.Data.UseLegacyParticipantPortal, Request, ui.Data.SessionID, ui.Data.IsSSOEnabled, ui.Data.HasMultipleRoles);
                    _logger.Debug("Legacy SSO login, redirecting");
                    return redirect;
                }
            }

            if (ui.Data.IsUXFlagSet)
            {
                //log to ems_web_site_log
                var request = new List<KeyValuePair<string, string>>()
                {
                    new KeyValuePair<string, string>("Url", HttpContext.Request.Url.ToString()),
                    new KeyValuePair<string, string>("UserAgent", HttpContext.Request.UserAgent)
                };
                var logLogin = await api.PostDataAsync<SaveResult>("account/log", postValues: request, cancelToken: sourceToken.Token).ConfigureAwait(false);
                
                _logger.Debug("Redirecting to Dashboard");
                return RedirectToRoute(new { action = "Index", area = string.Empty, controller = "Angular" });
            }

            // if we have RETURNURL in SessionVars, redirect to Socious
            string host;
            string redirectUrl;
            if (!string.IsNullOrEmpty(ui.Data.SociousReturnURL))
            {
                _logger.WithPii().Debug("Redirecting to Socious after reading this sessionvar: {sociousReturnURL}", ui.Data.SociousReturnURL);
                
                host = Request.Url.DnsSafeHost;
                string payload = ui.Data.SociousReturnURL;
                redirectUrl = @"https://" + host + "/sys/sso/community/acs.aspx?p=" + payload;
                _logger.Debug("Redirecting to Socious SSO");
                return new RedirectResult(redirectUrl, false);
                //var communityResponse = await api.PostDataAsync<CommunityResponseDTO>("account/sso/community", cancelToken: sourceToken.Token);
                //if (!string.IsNullOrEmpty(communityResponse.Data.ReturnURL)) return new RedirectResult(communityResponse.Data.ReturnURL, false);
            }

            // redirect to legacy

            host = Request.Url.DnsSafeHost;
            var protocol = Request.Url.Scheme;
            redirectUrl = Request.Url.Scheme + "://" + host + "/sys/default.aspx?suid=" + UserSession.SUID;
            _logger.Debug("Redirecting to Legacy");
            return new RedirectResult(redirectUrl, false);

        }

        private string CommunityEncryption(string clearText)
        {
            var aesAlgorithm = getAesAlgorithm();
            ICryptoTransform encryptor = aesAlgorithm.CreateEncryptor();
            byte[] clearTextBytes = System.Text.Encoding.Default.GetBytes(clearText);
            byte[] encryptedBytes = encryptor.TransformFinalBlock(clearTextBytes, 0, clearTextBytes.Count());
            return Convert.ToBase64String(encryptedBytes).Replace("+", "%2B").Replace('/', '_');
        }

        private Aes getAesAlgorithm()
        {
            byte[] initvector = System.Text.Encoding.Default.GetBytes("1234567890123456");
            byte[] key = System.Text.Encoding.Default.GetBytes("e*#2$+~K7_322rsJ3=0sQ~l2");

            Aes aesAlgorithm = Aes.Create();
            if (aesAlgorithm != null)
            {
                aesAlgorithm.Key = key;
                aesAlgorithm.IV = initvector;
                aesAlgorithm.Padding = PaddingMode.PKCS7;
                aesAlgorithm.Mode = CipherMode.CBC;
                return aesAlgorithm;
            }

            return null;
        }
    }
}