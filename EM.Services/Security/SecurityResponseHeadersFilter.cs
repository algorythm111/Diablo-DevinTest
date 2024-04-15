using System;
using System.Reflection;
using System.Web.Http.Filters;
using NewRelic.Api.Agent;
using System.Configuration;

namespace EM.Services.Security
{
    /// <summary>
    /// Used to add extra HTTP headers to all responses
    /// </summary>
    public class SecurityResponseHeadersFilter : ActionFilterAttribute
    {
        private const string BAML_BRAND_CLASS = "baml";

        private const string BAML_CSP = "default-src 'self';" +
                                        "base-uri 'self';" +
                                        "connect-src 'self' https://bam.nr-data.net https://app.pendo.io https://*.acsbapp.com;" +
                                        "form-action 'self' https://uschat1.contivio.com https://help.insightsoftware.com;" +
                                        "font-src 'self' https://cdnjs.cloudflare.com https://fonts.gstatic.com https://maxcdn.bootstrapcdn.com data:;" +
                                        "img-src 'self' https://sdr.totango.com https://bam.nr-data.net https://app.pendo.io https://fonts.gstatic.com https://*.googleapis.com data:;" +
                                        "style-src 'self' 'unsafe-inline' https://maxcdn.bootstrapcdn.com https://*.googleapis.com;" +
                                        "style-src-elem 'self' 'unsafe-inline' https://uschat1.contivio.com https://cdnjs.cloudflare.com https://fonts.googleapis.com https://cdn.pendo.io https://maxcdn.bootstrapcdn.com https://*.googleapis.com;" +
                                        "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://cdn.pendo.io https://app.pendo.io https://tracker.totango.com https://bam.nr-data.net https://js-agent.newrelic.com https://*.googleapis.com;" +
                                        "script-src-elem 'self' 'unsafe-inline' 'unsafe-eval' https://js-agent.newrelic.com https://tracker.totango.com https://uschat1.contivio.com https://cdn.pendo.io https://app.pendo.io https://acsbap.com https://acsbapp.com https://js-agent.newrelic.com https://bam.nr-data.net https://madcappulse.certent.com https://cdnjs.cloudflare.com https://*.googleapis.com https://*.acsbapp.com;";
        private const string RO = "report-uri /em/api/csp/CSPErrorReport;";

        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<SecurityResponseHeadersFilter>();

        private static bool IsBamlBrand()
        {
            var companyName = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["CompanyName"]) ? ConfigurationManager.AppSettings["CompanyName"] : string.Empty;
            return companyName.ToLower() == BAML_BRAND_CLASS;
        }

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

                    if (IsBamlBrand())
                    {
                        actionExecutedContext.Response.Headers.Add("Content-Security-Policy", $"{BAML_CSP}");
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