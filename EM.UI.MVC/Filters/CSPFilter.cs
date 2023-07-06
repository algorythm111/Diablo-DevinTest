using EM.UI.MVC.Helpers;
using NewRelic.Api.Agent;
using Serilog;
using System.Web.Mvc;

namespace EM.UI.MVC.Filters
{
    public class CSPFilter : ActionFilterAttribute
    {
        private readonly ILogger _logger;

        public CSPFilter(ILogger logger)
        {
            _logger = logger.ForContext<CSPFilter>();
        }

        [Transaction]
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var ctx = filterContext.HttpContext;
            var csp = CSPHelper.GetCSP();
            if (!string.IsNullOrEmpty(csp))
            {
                _logger.Information("[CSPFilter] Add Content Security Policy");
                if(string.IsNullOrEmpty(ctx.Response.Headers["Content-Security-Policy"]))
                    ctx.Response.Headers.Add("Content-Security-Policy", csp);
            }

            var cspReportOnly = CSPHelper.GetCSPRO();
            if (!string.IsNullOrEmpty(cspReportOnly))
            {
                _logger.Information("[CSPFilter] Add Content Security Policy Report Only");
                if (string.IsNullOrEmpty(ctx.Response.Headers["Content-Security-Policy-Report-Only"]))
                    ctx.Response.Headers.Add("Content-Security-Policy-Report-Only", cspReportOnly);
            }

            base.OnActionExecuted(filterContext);
        }

    }
}