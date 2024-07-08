using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using Certent.EM.Logging;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Users;
using EM.Services.Attributes;
using EM.Services.Helpers;
using EM.Services.Providers;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Security
{
    /// <summary>
    /// Custom logic to handle authentication and route authorization. This is for making sure you are who you
    /// say you are, and not if you are allowed to do something. 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class BaseAuthenticationFilter : AuthorizeAttribute
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<BaseAuthenticationFilter>();
        private string _responseReason = "";

        /// <summary>
        /// Checks to make sure the user is authenticated and the token is from the same IP it was issued to.
        /// We also check the route against the legacy menu tables to see if they have access.
        /// </summary>
        /// <param name="actionContext"></param>
        /// <returns></returns>
        [Trace]
        protected override bool IsAuthorized(HttpActionContext actionContext)
        {
            //return base.IsAuthorized(actionContext);

            log.Verbose("Retrieving user repository");
            var userRepo = actionContext.Request.GetDependencyScope().GetService(typeof(IUserRepository)) as IUserRepository;            

            log.Verbose("Checking authentication state: {IsAuthenticated}", actionContext.RequestContext.Principal.Identity.IsAuthenticated);

            // set session information in SessionExtensions.
            var sessionVars = actionContext.CreateSessionValues();
            
            log.ForContext("SessionVars", sessionVars.StripPii(), true).Information("Loaded session values for user {UserId}, role {RoleId}, company {CompanyId}", sessionVars.UserID, sessionVars.RoleID, sessionVars.CompanyID);
            log.WithPii().Information("SessionVars (with IP): {@SessionVars}", sessionVars);
            
            if (string.IsNullOrEmpty(sessionVars.SUID))
            {
                _responseReason = "Missing session";
                log.Information(_responseReason);
                return false;
            }

            //get session provider instance
            var sessionProvider = actionContext.Request.GetDependencyScope().GetService(typeof(ISessionProvider)) as ISessionProvider;
            //set the seesion vars
            sessionProvider?.SetSession(sessionVars);


            // have we timed out?
            log.Verbose("Checking if timed out");
            bool isTimedOut = userRepo.IsSessionExpired(sessionVars.SUID);
            if (isTimedOut)
            {
                log.Warning("User session has timed out");
                _responseReason = "Session timed out";
                return false;
            }

            // refresh our timestamp
            log.Verbose("Refreshing session timestamp");
            userRepo.UpdateSessionTimestamp(sessionVars.SUID);

            log.Debug("User is not timed out, session timestamp refreshed, getting IP info");
            string originalIp = sessionVars.IPAddress;
            string originalClientIp = sessionVars.ClientIPAddress;
            string currentIp = actionContext.Request.GetClientIpAddress();

            // did the request originate from the same place that the bearer token was issued to?
            var validator = new IPValidator(userRepo);
            if (!validator.IPVerified(originalIp, originalClientIp, currentIp, sessionVars.CompanyID, sessionVars.RoleID))
            {
                log.Warning("Cross origin request for Bearer token detected");
                log.WithPii().Warning("Invalid Token due to IP. Original IP = {OriginalIp}, Current IP = {CurrentIp}, OriginalClientIP = {OriginalClientIp}", originalIp, currentIp, originalClientIp);
                _responseReason = "Invalid Token due to IP";
                return false;
            }
            
            log.WithPii().Debug("IP verified. Original IP = {OriginalIp}, Current IP = {CurrentIp}, OriginalClientIP = {OriginalClientIp}", originalIp, currentIp, originalClientIp);

            // should we skip the route check? Needed for base company/role routes.
            if (SkipURLCheck(actionContext))
            {
                log.Information("Skipping route access check for {AbsolutePath}", actionContext.Request.RequestUri.AbsolutePath);
                return base.IsAuthorized(actionContext);
            }

            log.Debug("Checking route access to {AbsolutePath}", actionContext.Request.RequestUri.AbsolutePath);

            var skipReadOnlyCheck = SkipReadOnlyCheck(actionContext);

            // use the webforms menu system to verify you have access to the route you're trying to hit
            var routeValidator = new RouteAccessValidator(userRepo);
            bool canAccessRoute = routeValidator.CanAccessURL(sessionVars.RoleID, actionContext.Request, skipReadOnlyCheck, sessionVars.SecurityLevel);
            log.Information("Route access {RouteAccessResult:l} to {AbsolutePath} for role {RoleId}", canAccessRoute ? "granted" : "denied", actionContext.Request.RequestUri.AbsolutePath, sessionVars.RoleID);
            if (!canAccessRoute)
            {
                _responseReason = "Not authorized: " + actionContext.Request.RequestUri.AbsolutePath;
                return false;
            }

            return base.IsAuthorized(actionContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="actionContext"></param>
        [Trace]
        protected override void HandleUnauthorizedRequest(HttpActionContext actionContext)
        {
            try
            {
                string actionName = actionContext.ActionDescriptor.ActionName ?? "";
                string controllerName = actionContext.ControllerContext.ControllerDescriptor.ControllerName ?? "";
                SessionValues sessionVars = null;
                try
                {
                    sessionVars = actionContext.CreateSessionValues();
                }
                catch (Exception ex)
                {
                    log.Debug(ex, "Unable to read session vars from unauthorized handler");
                }

                log.ForContext("SessionVars", sessionVars?.StripPii(), true)
                    .Warning("Authentication failure at {RequestUri} Controller: {ControllerName} Action: {ActionName}", actionContext.Request.RequestUri, controllerName, actionName);
                log.WithPii().Warning("Authentication failure SessionVars (with IP): {@SessionVars}", sessionVars);
            }
            catch (Exception ex)
            {
                log.Warning(ex, "Authentication failure at {RequestUri}", actionContext.Request.RequestUri);
            }
            
            
            // this handles what happens when the request is not authorized. Sending a 403 Forbidden.
            actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Forbidden);
            if (!string.IsNullOrEmpty(_responseReason))
            {
                // if we have specified a reason for this forbidden-ness, send it now.
                actionContext.Response.ReasonPhrase = _responseReason;
            }
        }

        private static bool SkipURLCheck(HttpActionContext actionContext)
        {
            return actionContext.ActionDescriptor.GetCustomAttributes<SkipURLCheckAttribute>().Any()
                || actionContext.ControllerContext.ControllerDescriptor.GetCustomAttributes<SkipURLCheckAttribute>().Any();
        }

        private static bool SkipReadOnlyCheck(HttpActionContext actionContext)
        {
            return actionContext.ActionDescriptor.GetCustomAttributes<SkipReadOnlyCheckAttribute>().Any()
                || actionContext.ControllerContext.ControllerDescriptor.GetCustomAttributes<SkipReadOnlyCheckAttribute>().Any();
        }
    }
}