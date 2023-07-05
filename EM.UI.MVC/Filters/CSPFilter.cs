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
            var CSP = CSPHelper.GetCSP();

            if (!string.IsNullOrEmpty(CSP))
            {
                _logger.Information("[CSPFilter] Add Content Security Policy and Content Security Policy Report Only");
                ctx.Response.Headers.Add("Content-Security-Policy-Report-Only", CSPHelper.GetCSPRO());
                ctx.Response.Headers.Add("Content-Security-Policy", CSP);
            }

            base.OnActionExecuted(filterContext);
        }

    }
}