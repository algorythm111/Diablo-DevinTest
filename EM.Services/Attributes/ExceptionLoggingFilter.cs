using System;
using System.Reflection;
using System.Web.Http.Filters;
using EM.BusinessLogic.Users;
using EM.Entities;
using EM.Entities.Repositories;
using EM.Services.Helpers;
using NewRelic.Api.Agent;

namespace EM.Services.Attributes
{
    /// <summary>
    /// Used to write a log for any unhandled exceptions in API controllers
    /// This is not intended to handle the exception, just log it.
    /// </summary>
    public class ExceptionLoggingFilter : ExceptionFilterAttribute
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<ExceptionLoggingFilter>();

        /// <summary>
        /// Automatic exception logging
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        [Transaction]
        public override void OnException(HttpActionExecutedContext actionExecutedContext)
        {
            // ignore cancellation errors as these fire when a browser moves on without waiting for a response
            if (actionExecutedContext.Exception.Message != "The operation was canceled.")
            {
                string action = actionExecutedContext.ActionContext.ActionDescriptor.ActionName;
                log.Error(actionExecutedContext.Exception, "Unhandled exception detected in WebAPI action: {action}", action);
                // write to the Oracle workflow table for email generation
                try
                {
                    var sessionVars = actionExecutedContext.Request.LoadSessionValues() ?? new SessionValues();
                    using (var repo = new WorkflowRepository(new OracleContext()))
                    {
                        repo.WriteExceptionToWorkflow(actionExecutedContext.Exception, sessionVars, actionExecutedContext.Request.RequestUri);
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex, "Cannot write exception to Workflow table");
                }

                base.OnException(actionExecutedContext);
            }
        }
    }
}