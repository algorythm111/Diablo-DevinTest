using System.Web.Mvc;
using EM.UI.MVC.Filters;
using Datadog.Trace.Annotations;
using Serilog;

namespace EM.UI.MVC
{
    public class FilterConfig
    {
        [Trace]
        public static void RegisterGlobalFilters(GlobalFilterCollection filters, ILogger logger)
        {
            // use [AllowAnonymous] to bypass this.
            filters.Add(new TokenRequiredFilter(logger));

            // if your modelstate is invalid, you will get a HTTP 400.
            filters.Add(new ValidateModelFilter());

            // Adds Cors header to the response.
            filters.Add(new CorsFilter(logger));

            // log (but not handle) unhandled exceptions
            filters.Add(new ExceptionLoggingFilter(logger));
        }
    }
}