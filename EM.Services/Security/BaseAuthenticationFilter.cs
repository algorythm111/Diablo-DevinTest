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

            log.Debug("Retrieving user repository");
            var userRepo = actionContext.Request.GetDependencyScope().GetService(typeof(IUserRepository)) as IUserRepository;            

            log.Debug("Checking authentication state: {IsAuthenticated}", actionContext.RequestContext.Principal.Identity.IsAuthenticated);

            // set session information in SessionExtensions.
            log.Debug("Creating session values");
            var sessionVars = actionContext.CreateSessionValues();
            
            log.Information("SessionVars: {@SessionVars}", sessionVars.StripPii());
            using (log.CreateContext(cb => cb.WithPii()))
            {
                log.Information("SessionVars (with IP): {@SessionVars}", sessionVars);
            }
            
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
            log.Debug("Checking if timed out");
            bool isTimedOut = userRepo.IsSessionExpired(sessionVars.SUID);
            log.Debug("Timeout check = {IsTimedOut}", isTimedOut);
            if (isTimedOut)
            {
                log.Warning("User session has timed out");
                _responseReason = "Session timed out";
                return false;
            }

            // refresh our timestamp
            log.Debug("Refreshing session timestamp");
            userRepo.UpdateSessionTimestamp(sessionVars.SUID);

            log.Debug("Getting IP info");
            string originalIp = sessionVars.IPAddress;
            string originalClientIp = sessionVars.ClientIPAddress;
            string currentIp = actionContext.Request.GetClientIpAddress();

            // did the request originate from the same place that the bearer token was issued to?
            var validator = new IPValidator(userRepo);
            if (!validator.IPVerified(originalIp, originalClientIp, currentIp, sessionVars.CompanyID, sessionVars.RoleID))
            {
                log.Warning("Cross origin request for Bearer token detected");
                using (log.CreateContext(cb => cb.WithPii()))
                {
                    log.Warning("Invalid Token due to IP. Original IP = {OriginalIp}, Current IP = {CurrentIp}, OriginalClientIP {OriginalClientIp}", originalIp, currentIp, originalClientIp);
                }
                _responseReason = "Invalid Token due to IP";
                return false;
            }

            // should we skip the route check? Needed for base company/role routes.
            var skip = actionContext.ActionDescriptor.GetCustomAttributes<SkipURLCheckAttribute>().Any();
            if (skip)
            {
                log.Information("Skipping route access check for {AbsolutePath}", actionContext.Request.RequestUri.AbsolutePath);
                return base.IsAuthorized(actionContext);
            }

            log.Information("Checking route access to {AbsolutePath}", actionContext.Request.RequestUri.AbsolutePath);

            var skipReadOnlyCheckForMethods = actionContext.ActionDescriptor.GetCustomAttributes<SkipReadOnlyCheckAttribute>().Any();

            // use the webforms menu system to verify you have access to the route you're trying to hit
            var routeValidator = new RouteAccessValidator(userRepo);
            bool canAccessRoute = routeValidator.CanAccessURL(sessionVars.RoleID, actionContext.Request, skipReadOnlyCheckForMethods, sessionVars.SecurityLevel);
            log.Debug("Route access result = {CanAccessRoute} for {RequestUriAbsolutePath}", canAccessRoute, actionContext.Request.RequestUri.AbsolutePath);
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
                    log.Debug("Unable to read session vars from unauthorized handler",ex);
                }

                log.Warning("Authentication failure at {RequestUri} Controller: {ControllerName} Action: {ActionName}", actionContext.Request.RequestUri, controllerName, actionName);
                log.Warning("Authentication failure SessionVars: {@SessionVars}", sessionVars.StripPii());
                using (log.CreateContext(cb => cb.WithPii()))
                {
                    log.Warning("Authentication failure SessionVars (with IP): {@SessionVars}", sessionVars);
                }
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

        /// <summary>
        /// Checks to see if AllowAnonymous is present, at which point IsAuthorized is bypassed. This also sets DB Context.
        /// </summary>
        /// <param name="actionContext"></param>
        [Transaction]
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            // this checks to see if [AllowAnonymous] is present. If not, IsAuthorized is called.
            base.OnAuthorization(actionContext);
        }




    }
}