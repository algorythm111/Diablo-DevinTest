using System;
using System.Web.Http.Filters;
using Datadog.Trace.Annotations;

namespace EM.Services.Security
{
    /// <summary>
    /// Used to add extra HTTP headers to all responses
    /// </summary>
    public class SecurityResponseHeadersFilter : ActionFilterAttribute
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<SecurityResponseHeadersFilter>();

        /// <summary>
        /// Tacks on a response header to all outgoing HTTP responses
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        [Trace]
        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        {
            try
            {
                if (actionExecutedContext.Response != null)
                {
                    if (actionExecutedContext.Response.Headers.Contains("Cache-Control"))
                    {
                        actionExecutedContext.Response.Headers.CacheControl.NoCache = true;
                    }
                    else
                    {
                        actionExecutedContext.Response.Headers.Add("Cache-Control", "no-cache");
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error writing to HTTP response stream");
            }

            base.OnActionExecuted(actionExecutedContext);
        }
    }
}