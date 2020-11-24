using System;
using System.Reflection;
using System.Web.Http.Filters;
using log4net;
using NewRelic.Api.Agent;

namespace EM.Services.Security
{
    /// <summary>
    /// Used to add extra HTTP headers to all responses
    /// </summary>
    public class SecurityResponseHeadersFilter : ActionFilterAttribute
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Tacks on a response header to all outgoing HTTP responses
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        [Transaction]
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

                    if (!actionExecutedContext.Response.Headers.Contains("P3P"))
                    {
                        actionExecutedContext.Response.Headers.Add("P3P", "CP=\"Certent does not have a P3P policy.  Learn why here: http://www.certent.com/p3p.aspx\"");
                    }
                }

            }
            catch (Exception ex)
            {
                log.Error("Error writing to HTTP response stream",ex);
            }
            
            base.OnActionExecuted(actionExecutedContext);
        }
    }
}