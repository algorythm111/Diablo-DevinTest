using EM.UI.MVC.Helpers;
using NewRelic.Api.Agent;
using Serilog;
using System.Web.Mvc;
namespace EM.UI.MVC.Filters
{
    public class CSPFilter : ActionFilterAttribute
    {
        private readonly string CSP = "default-src 'self';";
        //private readonly string CSP = "default-src 'self';base-uri 'self';connect-src 'self' https://*.acsbapp.com https://bam.nr-data.net https://app.pendo.io;" +
        //    "form-action 'self' https://uschat1.contivio.com https://help.insightsoftware.com;font-src 'self' https://cdnjs.cloudflare.com https://fonts.gstatic.com https://maxcdn.bootstrapcdn.com data:;" +
        //    "img-src 'self' https://sdr.totango.com https://bam.nr-data.net https://app.pendo.io https://*.googleapis.com data:;" +
        //    "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com;" +
        //    "style-src-elem 'self' 'unsafe-inline' https://*.googleapis.com https://uschat1.contivio.com https://cdnjs.cloudflare.com https://fonts.googleapis.com https://cdn.pendo.io https://maxcdn.bootstrapcdn.com;" +
        //    "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://bam.nr-data.net https://js-agent.newrelic.com;" +
        //    "script-src-elem 'self' 'unsafe-inline' 'unsafe-eval' https://tracker.totango.com https://uschat1.contivio.com https://cdn.pendo.io https://app.pendo.io https://acsbap.com https://acsbapp.com https://js-agent.newrelic.com https://bam.nr-data.net https://madcappulse.certent.com https://cdnjs.cloudflare.com https://*.googleapis.com https://*.acsbapp.com;" +
        //    "worker-src 'self';";
        private readonly string TDA_CSP = "default-src 'self';base-uri 'self';connect-src 'self' https://*.acsbapp.com https://bam.nr-data.net https://app.pendo.io;" +
            "form-action 'self' https://uschat1.contivio.com https://help.insightsoftware.com;font-src 'self' https://cdnjs.cloudflare.com https://fonts.gstatic.com https://maxcdn.bootstrapcdn.com https://media.tdameritrade.com data:;" +
            "img-src 'self' https://sdr.totango.com https://bam.nr-data.net https://app.pendo.io http://images.tdai.tdameritrade.com https://www.tdameritrade.com https://*.googleapis.com data:;" +
            "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com;" +
            "style-src-elem 'self' 'unsafe-inline' https://*.googleapis.com https://uschat1.contivio.com https://cdnjs.cloudflare.com https://fonts.googleapis.com https://cdn.pendo.io https://maxcdn.bootstrapcdn.com;" +
            "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://bam.nr-data.net https://js-agent.newrelic.com;" +
            "script-src-elem 'self' 'unsafe-inline' 'unsafe-eval' https://tracker.totango.com https://uschat1.contivio.com https://cdn.pendo.io https://app.pendo.io https://acsbap.com https://acsbapp.com https://js-agent.newrelic.com https://bam.nr-data.net https://madcappulse.certent.com https://cdnjs.cloudflare.com https://*.googleapis.com https://*.acsbapp.com;" +
            "worker-src 'self';";
        private readonly string REPORT_URI = "report-uri /em/api/csp/CSPErrorReport;";
        private readonly ILogger _logger;

        public CSPFilter(ILogger logger)
        {
            _logger = logger.ForContext<CSPFilter>();
        }
        [Transaction]
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var ctx = filterContext.HttpContext;
            if (BrandingHelper.IsTdaBrand())
            {
                _logger.Information("[CSPFilter] Add TDA Content Security Policy");
                ctx.Response.Headers.Add("Content-Security-Policy-Report-Only", $"{TDA_CSP}{REPORT_URI}");
                //ctx.Response.Headers.Add("Content-Security-Policy", TDA_CSP);
            }
            else
            {
                _logger.Information("[CSPFilter] Add Content Security Policy");
                ctx.Response.Headers.Add("Content-Security-Policy-Report-Only", $"{CSP}{REPORT_URI}");
               // ctx.Response.Headers.Add("Content-Security-Policy", CSP);
            }

            base.OnActionExecuted(filterContext);
        }

    }
}