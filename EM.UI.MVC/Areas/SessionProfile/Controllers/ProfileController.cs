using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using EM.DTO;
using EM.DTO.Users;
using EM.LegacyBridge;
using EM.UI.MVC.Areas.SessionProfile.Models;
using EM.UI.MVC.Controllers;
using EM.UI.MVC.Enums;
using EM.UI.MVC.Helpers;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;
using Serilog;

namespace EM.UI.MVC.Areas.SessionProfile.Controllers
{
    [RouteArea("SessionProfile")]
    [RoutePrefix("Profile")]
    public class ProfileController : BaseController
    {
        public ProfileController()
            : base(Log.Logger.ForContext<ProfileController>())
        { }

        [Route("ProfileSetup")]
        [HttpGet]
        [Transaction(Web = true)]
        public async Task<ActionResult> LegacyProfileSetup(CancellationToken cancelToken)
        {
            CancellationToken disconnectedToken = Response.ClientDisconnectedToken;
            var sourceToken = CancellationTokenSource.CreateLinkedTokenSource(cancelToken, disconnectedToken);
            if (sourceToken.IsCancellationRequested) return RedirectToAction("Login", "Account", new { Area = "" });

            if (string.IsNullOrEmpty(UserSession.SUID))
            {
                return RedirectToAction("Login", "Account", new { Area = "" });
            }

            // match up the access token SUID vs SUID cookie
            var suidCookie = LegacySession.ReadEncryptedSUIDCookie(Request);
            if (suidCookie != UserSession.SUID) return RedirectToAction("Login", "Account", new { Area = "" });

            _logger.Debug("Loading session profile page");
            // invalidate any cached user sessions since we're changing something
            var bearerCookie = HttpContext.RetrieveEncryptedCookie(CookieTypes.Access);
            string bearerToken = "";
            if (bearerCookie != null)
            {
                bearerToken = bearerCookie.ReadEncryptedCookieValue(CookieValues.AccessToken);
                UserCache.InvalidateUserSessionCache(bearerToken);
            }


            try
            {
                var api = new API(HttpContext.GetAPIPath(), bearerToken, HttpContext.Request.Cookies);
                var staleSessionTask = api.PostDataAsync<string>("account", cancelToken: sourceToken.Token);

                var cssHelper = new CustomCSSHelper(api);
                var cssTask = cssHelper.GetCustomCSSAsync(sourceToken.Token).ConfigureAwait(false);

                // handle SSO requests from sys project, if present
                if (Request.UrlReferrer == null || Request.UrlReferrer.AbsoluteUri.ToLower().Contains("acs.aspx"))
                {
                    HttpStatusCode code;                    
                    var ui = api.GetData<MetaData<UserSessionUIDetailDTO>>("account/ui", null, out code);
                    if (code != HttpStatusCode.OK) return RedirectToAction("Login", "Account", new { Area = "" });
                    if (ui.Data.IsEmployeeOnly || ui.Data.IsSSOEnabled)
                    {
                        var redirector = new LegacyRedirectHelper(HttpContext.GetAPIPath(), HttpContext.GetBearerToken());
                        var redirect = redirector.DetermineRedirect(ui.Data.IsEmployeeOnly, ui.Data.UseLegacyParticipantPortal, Request, ui.Data.SessionID, ui.Data.IsSSOEnabled, ui.Data.HasMultipleRoles);
                        return redirect;
                    }

                }

                var model = new SessionProfileViewModel();
                model.CustomCSS = await cssTask ?? new List<string>();
                await staleSessionTask;
                _logger.Debug("Session profile page has loaded");
                return View("legacyProfileSetup", model);
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, "Invalid session on session profile");
                return RedirectToAction("Login", "Account", new { Area = "" });
            }
            
        }
    }
}