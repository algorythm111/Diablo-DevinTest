using System.Web.Http.Filters;
using Certent.EM.Logging;
using EM.BusinessLogic.Users;
using EM.Services.Helpers;
using Datadog.Trace.Annotations;

namespace EM.Services.Attributes
{
    /// <summary>
    /// Used to write a log for any unhandled exceptions in API controllers
    /// This is not intended to handle the exception, just log it.
    /// </summary>
    public class ExceptionLoggingFilter : ExceptionFilterAttribute
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<ExceptionLoggingFilter>();

        /// <summary>
        /// Automatic exception logging
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        [Trace]
        public override void OnException(HttpActionExecutedContext actionExecutedContext)
        {
            // ignore cancellation errors as these fire when a browser moves on without waiting for a response
            if (actionExecutedContext.Exception.Message == "The operation was canceled.") return;
            var action = actionExecutedContext.ActionContext.ActionDescriptor.ActionName;
            var sessionVars = actionExecutedContext.Request.LoadSessionValues() ?? new SessionValues();
            var companyId = sessionVars.CompanyID;
            var roleId = sessionVars.RoleID;
            var userId = sessionVars.UserID;
            var uri = actionExecutedContext.Request.RequestUri;
            using (Log.CreateContext(contextBuilder =>
                       contextBuilder.WithProperty("IsUnhandledException", true)
                           .WithProperty("companyId", companyId).WithProperty("roleId", roleId)
                           .WithProperty("userId", userId)
                           .WithProperty("url", uri == null ? string.Empty : uri.AbsolutePath)))
            {
                Log.Error(actionExecutedContext.Exception,
                    "Unhandled exception detected in WebAPI action: {action}", action);
            }
            base.OnException(actionExecutedContext);
        }
    }
}