using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using EM.DTO.Users;
using EM.UI.MVC.Attributes;
using EM.UI.MVC.Enums;
using EM.UI.MVC.Exceptions;
using EM.UI.MVC.Helpers;
using EM.UI.MVC.Models.Login;
using EM.UI.MVC.Models.Session;
using EM.Utilities.Extensions;
using Serilog;
using Newtonsoft.Json;
using Certent.EM.Logging;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Controllers
{
    public class AccountController : BaseController
    {
        public AccountController()
            : base(Log.Logger.ForContext<AccountController>())
        { }

        [AllowAnonymous]
        [HttpGet]
        [Trace]
        public async Task<ViewResult> Login(string community, CancellationToken mvcCancellationToken)
        {
            try
            {
                _logger.Verbose("Initializing login sequence");
                var cancellationToken = CancellationTokenSource.CreateLinkedTokenSource(mvcCancellationToken, Response.ClientDisconnectedToken).Token;
                cancellationToken.ThrowIfCancellationRequested();

                // nuke all cookies on login page. you will be forced to login.
                _logger.Debug("[LOGIN] Clearing cookies");
                Response.ClearCookies(Request);

                // invalidate any cached user sessions since we're changing something
                _logger.Debug("[LOGIN] Retrieving encrypted cookie");
                var bearerCookie = HttpContext.RetrieveEncryptedCookie(CookieTypes.Access);
                if (bearerCookie != null)
                {
                    _logger.Debug("[LOGIN] Cookie is not null. Getting bearer token");
                    var bearerToken = bearerCookie.ReadEncryptedCookieValue(CookieValues.AccessToken);
                    _logger.Debug("[LOGIN] Invalidating User Session Cache");
                    UserCache.InvalidateUserSessionCache(bearerToken);
                }

                _logger.Debug("[LOGIN] Getting version info");
                string beVersion = await DatabaseHelper.GetBackendVersionAsync(cancellationToken);
                if (string.IsNullOrEmpty(beVersion))
                {
                    _logger.Debug("[LOGIN] Backend Version empty. Redirecting to ServerError");
                    return View("ServerError");
                }

                string feVersion = ConfigurationManager.AppSettings["FRONT_END_VERSION_NUMBER"];
                LoginUserViewModel model = new LoginUserViewModel()
                {
                    VersionInfo = $"FE: {feVersion} -- BE: {beVersion}",
                };
                _logger.Debug("[LOGIN] Version Info: {VersionInfo}", model.VersionInfo);

                await CheckForInvalidDatabaseObjectsAsync(model, cancellationToken);

                // we need to see if we should use the "sys" look or the "new" look for the login sequence. 
                // after the login, the database will handle if the UX is turned on/off for a role/company
                _logger.Verbose("[LOGIN] Checking ShouldUseNewLook");
                bool useNewLook = await DatabaseHelper.IsNewLoginEnabledAsync(cancellationToken);

                _logger.Debug("[LOGIN] useNewLook is {useNewLook}", useNewLook);
                if (useNewLook)
                {
                    _logger.Debug("[LOGIN] returning SignIn view");
                    return View("SignIn", model);
                }

                _logger.Debug("Loading login page");

                var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
                var cssHelper = new CustomCSSHelper(api);
                _logger.Debug("[LOGIN] Getting customCSS");
                var cssTask = cssHelper.GetCustomCSSAsync(cancellationToken).ConfigureAwait(false);
                model.CustomCSS = await cssTask ?? new List<string>();

                if (!string.IsNullOrEmpty(community)) model.CommunityReturnURL = community;

                _logger.Debug("Login page has loaded");
                return View("legacyLogin", model);
            }
            catch (Exception ex) when (!(ex is OperationCanceledException))
            {
                _logger.Error(ex, "[LOGIN] Failed to return Login!");
                throw ex;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [MultipleButton(Name = "LoginSubmit", Argument = "Login")]
        [Trace]
        [AsyncTimeout(300000)] // Allow EM.Services to start
        public async Task<ActionResult> Login(LoginUserViewModel model, string returnUrl, CancellationToken mvcCancellationToken)
        {
            _logger.Debug("Starting POST of login attempt");
            var cancellationToken = CancellationTokenSource.CreateLinkedTokenSource(mvcCancellationToken, Response.ClientDisconnectedToken).Token;
            cancellationToken.ThrowIfCancellationRequested();

            // nuke cookies before logging in
            _logger.Debug("Clearing cookies");
            Response.ClearCookies(Request);
            var useNewLook = await DatabaseHelper.IsNewLoginEnabledAsync(cancellationToken);

            if (string.IsNullOrEmpty(model.UserName) || string.IsNullOrEmpty(model.Password))
            {
                model.ErrorMessage = "Username and password are required.";
                if (useNewLook)
                {
                    return View("SignIn", model);
                }
                return View("legacyLogin", model);
            }

            // invalidate any cached user sessions since we're changing something
            _logger.Debug("Reading existing cookies for old bearer token");
            var bearerCookie = HttpContext.RetrieveEncryptedCookie(CookieTypes.Access);
            string bearerToken = "";
            if (bearerCookie != null)
            {
                bearerToken = bearerCookie.ReadEncryptedCookieValue(CookieValues.AccessToken);
                UserCache.InvalidateUserSessionCache(bearerToken);
            }

            _logger.WithPii().Debug("Existing bearer token (if any) is {bearerToken}", bearerToken);

            _logger.Debug("Submitting login attempt");
            try
            {
                RequestNewAccessToken(model.UserName.Trim(), model.Password, model.CommunityReturnURL);
            }
            catch (TokenRequestException tre)
            {
                _logger.Debug(tre, "Login failed");
                if (tre.ExceptionType == TokenExceptionType.PasswordMustChange)
                {
                    var resetModel = new ChangePasswordViewModel();
                    resetModel.LoginId = model.UserName.Trim().ToUpper();
                    resetModel.CurrentPassword = model.Password;
                    resetModel.NotificationMessage = "The password has expired and must be changed.";
                    return View("ChangePassword", resetModel);
                }

                model.ErrorMessage = tre.Message;
                if (useNewLook)
                {
                    return View("SignIn", model);
                }
                return View("legacyLogin", model);
            }

            // load up our UI data
            _logger.Debug("Getting UI info after submitting login");
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
            var ui = await api.GetDataAsync<UserSessionUIDetailDTO>("account/ui", cancelToken: cancellationToken).ConfigureAwait(false);
            if (ui.Data == null) return RedirectToAction("Login", "Account", new { Area = "" });

            // are we sso?
            if (ui.Data.IsSSOEnabled)
            {
                _logger.Warning("SSO user attempted to login in the non-SSO way");
                model.ErrorMessage = "Please contact your equity compensation administrator for instructions regarding how to access this site.";
                if (useNewLook)
                {
                    return View("SignIn", model);
                }
                return View("legacyLogin", model);
            }

            // must our password change?
            if (ui.Data.PasswordMustChange)
            {
                _logger.Debug("User password must change for user {UserId}", UserSession.UserId);
                var resetModel = new ChangePasswordViewModel();
                resetModel.LoginId = UserSession.LoginId;
                resetModel.CurrentPassword = model.Password;
                resetModel.NotificationMessage = "The password has expired and must be changed.";
                return View("ChangePassword", resetModel);
            }

            // figure out where we're going
            var redirectHelper = new LegacyRedirectHelper(HttpContext.GetAPIPath(), HttpContext.GetBearerToken());
            var redirectLocation = redirectHelper.DetermineRedirect(ui.Data.IsEmployeeOnly, ui.Data.UseLegacyParticipantPortal, Request, ui.Data.SessionID, ui.Data.IsSSOEnabled, ui.Data.HasMultipleRoles, ui.Data.HasMultipleCompanies, ui.Data.IsUXFlagSet, ui.Data.HasInvestorViewRole, ui.Data.HasSection16Role, ui.Data.InvestorViewUrl, ui.Data.Section16PortalUrl);
            _logger.Debug("Login complete, redirecting...");
            return redirectLocation;
        }

        [HttpGet]
        [Trace]
        public async Task<ActionResult> Logout()
        {
            var result = string.Empty;
            try
            {
                _logger.Debug("Logout request received from user {UserId}", UserSession.UserId);
                if (string.IsNullOrEmpty(UserSession.SUID)) return RedirectToAction("Login", "Account", new { Area = "" });
                result = await LogoutResults();
                Response.ClearCookies(Request);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Unable to process logout.");
            }
            if (!string.IsNullOrEmpty(result) && result.Equals("regular logoff")) return RedirectToAction("Login", "Account", new { Area = "" });
            if (!string.IsNullOrEmpty(result)) return new RedirectResult(result);
            return View("LoggedOff");

        }

        [HttpPost]
        [AllowAnonymous]
        [MultipleButton(Name = "LoginSubmit", Argument = "Change")]
        [Trace]
        public ActionResult ChangePassword(LoginUserViewModel loginModel)
        {
            var model = new ChangePasswordViewModel();

            if (loginModel != null)
            {
                model.LoginId = loginModel.UserName;
                model.CurrentPassword = loginModel.Password;
            }

            return View("ChangePassword", model);
        }

        [HttpGet]
        [AllowAnonymous]
        [Trace]
        public ActionResult ChangePassword()
        {
            var model = new ChangePasswordViewModel();
            return View("ChangePassword", model);
        }

        [HttpGet]
        [AllowAnonymous]
        [Trace]
        public ActionResult ResetPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [Trace]
        public ActionResult ChangePasswordSubmit(ChangePasswordViewModel model)
        {

            if (model.LoginId == null || model.CurrentPassword == null || model.NewPassword == null ||
                model.NewPasswordConfirmation == null)
            {
                model.NotificationMessage = "Please complete all fields.";
                return View("ChangePassword", model);
            }

            HttpStatusCode code;
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
            var parameters = new List<KeyValuePair<string, string>>();
            parameters.Add(new KeyValuePair<string, string>("loginId", model.LoginId));
            parameters.Add(new KeyValuePair<string, string>("currentPassword", model.CurrentPassword ?? ""));
            parameters.Add(new KeyValuePair<string, string>("newPassword", model.NewPassword ?? ""));
            parameters.Add(new KeyValuePair<string, string>("newPasswordConfirmation", model.NewPasswordConfirmation ?? ""));
            string message = api.PutData<string>("account/password", parameters, null, out code);

            var newModel = new ChangePasswordViewModel();
            newModel.NotificationMessage = message;

            newModel.ShowReturnToLogin = message == "Password successfully changed";

            return View("ChangePassword", newModel);
        }

        [HttpPost]
        [AllowAnonymous]
        [MultipleButton(Name = "LoginSubmit", Argument = "Forgot")]
        [Trace]
        public async Task<ViewResult> ForgotPassword(LoginUserViewModel model)
        {
            LoginUserViewModel newModel = new LoginUserViewModel();

            var beVersion = await DatabaseHelper.GetBackendVersionAsync();

            // get front end version from web.config
            var feVersion = ConfigurationManager.AppSettings["FRONT_END_VERSION_NUMBER"];
            if (string.IsNullOrEmpty(feVersion)) feVersion = "";
            model.VersionInfo = $"FE: {feVersion} -- BE: {beVersion}";

            var useNewLook = await DatabaseHelper.IsNewLoginEnabledAsync();
            if (string.IsNullOrEmpty(model.UserName))
            {
                newModel.ErrorMessage = "Please enter your login ID";
                if (useNewLook)
                {
                    return View("SignIn", model);
                }
                return View("legacyLogin", newModel);
            }

            try
            {
                HttpStatusCode code;
                var parameters = new List<KeyValuePair<string, string>>();
                parameters.Add(new KeyValuePair<string, string>("", model.UserName));
                var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
                string message = api.CallMethod<string>("account/password", HttpMethod.Post, out code, parameters);
                newModel.ErrorMessage = message;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error during password forgot action");
                newModel.ErrorMessage =
                    "Unable to reset the password. Please contact your administrator for assistance.";
            }

            if (useNewLook)
            {
                return View("SignIn", newModel);
            }

            return View("legacyLogin", newModel);

        }

        [HttpGet]
        [Trace]
        public async Task<ViewResult> SignInProfile(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var model = new LoginUserViewModel();
            await CheckForInvalidDatabaseObjectsAsync(model, cancellationToken);
            return View("SignInProfile", model);
        }

        [HttpGet]
        [Trace]
        public async Task<ActionResult> SignInEmProfile(bool noRedirect = false)
        {
            _logger.Debug("Starting POST of login and selecting profile");
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
            var ui = await api.GetDataAsync<UserSessionUIDetailDTO>("account/ui").ConfigureAwait(false);

            _logger.WithPii().Information("account/ui data: {UserSessionUiDetail}", JsonConvert.SerializeObject(ui));

            if (ui.Data == null) return RedirectToAction("Login", "Account", new { Area = "" });
            // figure out where we're going
            var redirectHelper = new LegacyRedirectHelper(HttpContext.GetAPIPath(), HttpContext.GetBearerToken());
            var redirectLocation = redirectHelper.DetermineEmRedirect(ui.Data.IsEmployeeOnly, ui.Data.UseLegacyParticipantPortal, Request, ui.Data.SessionID, ui.Data.IsSSOEnabled, ui.Data.HasMultipleRoles, ui.Data.HasMultipleCompanies, ui.Data.IsUXFlagSet, ui.Data.HasInvestorViewRole, ui.Data.HasSection16Role, ui.Data.InvestorViewUrl, ui.Data.Section16PortalUrl);
            _logger.Warning("Redirecting to {@RedirectLocation}", redirectLocation);

            if (noRedirect && redirectLocation is RedirectResult redirect)
            {
                return new ContentResult
                {
                    Content = $"{HttpContext.Request.Url.GetLeftPart(UriPartial.Authority)}{redirect.Url}"
                };
            }

            return redirectLocation;
        }


        [HttpGet]
        [Trace]
        public async Task<ActionResult> SignInSection16Portal()
        {
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
            var ui = await api.GetDataAsync<UserSessionUIDetailDTO>("account/ui").ConfigureAwait(false);

            _logger.WithPii().Information("account/ui data: {UserSessionUiDetail}", JsonConvert.SerializeObject(ui));

            if (ui.Data == null) return RedirectToAction("Login", "Account", new { Area = "" });
            // figure out where we're going
            var redirectHelper = new LegacyRedirectHelper(HttpContext.GetAPIPath(), HttpContext.GetBearerToken());
            var redirectLocation = redirectHelper.RedirectWithBearerToken(Request, ui.Data.Section16PortalUrl);
            _logger.Information("Redirecting to {@RedirectLocation}", redirectLocation);
            return redirectLocation;
        }

        [HttpGet]
        [Trace]
        public async Task<ActionResult> SignInInvestorView()
        {
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
            var ui = await api.GetDataAsync<UserSessionUIDetailDTO>("account/ui").ConfigureAwait(false);

            _logger.WithPii().Information("account/ui data: {UserSessionUiDetail}", JsonConvert.SerializeObject(ui));

            if (ui.Data == null) return RedirectToAction("Login", "Account", new { Area = "" });
            // figure out where we're going
            var redirectHelper = new LegacyRedirectHelper(HttpContext.GetAPIPath(), HttpContext.GetBearerToken());
            var redirectLocation = redirectHelper.RedirectWithBearerToken(Request, ui.Data.InvestorViewUrl);
            _logger.Warning("Redirecting to {@RedirectLocation}", redirectLocation);
            return redirectLocation;
        }


        [HttpGet]
        [Trace]
        public ActionResult SessionTimeout()
        {
            var isSsoEnabled = UserSession.IsSsoEnabled;
            return View("SessionTimeout", new SessionTimeoutViewModel { IsSsoEnabled = isSsoEnabled });
        }


        [HttpGet]
        [Trace]
        public ActionResult LoggedOff()
        {
            return View("LoggedOff");
        }

        [Trace]
        private async Task<string> LogoutResults()
        {
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);

            var url = await api.PostDataAsync<string>("account/logout");
            if (url.StatusCode != HttpStatusCode.OK || url.Data == null) return string.Empty;
            return url.Data;
        }

        [Trace]
        private static async Task CheckForInvalidDatabaseObjectsAsync(LoginUserViewModel model, CancellationToken cancellationToken)
        {
            // If we're in non-production, check for invalid database objects.
            if (ConfigurationManager.AppSettings["ColorScheme"] == "non-prod")
            {
                if (await DatabaseHelper.CountInvalidDatabaseObjectsAsync(cancellationToken) != 0)
                {
                    model.ErrorMessage = "There are invalid database objects. Please contact your administrator.";
                }
            }
        }
    }
}