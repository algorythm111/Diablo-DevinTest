using System.Web.Mvc;
using EM.UI.MVC.Filters;
using NewRelic.Api.Agent;
using Serilog;

namespace EM.UI.MVC
{
    public class FilterConfig
    {
        [Transaction]
        public static void RegisterGlobalFilters(GlobalFilterCollection filters, ILogger logger)
        {
            // use [AllowAnonymous] to bypass this.
            filters.Add(new TokenRequiredFilter(logger));

            // if your modelstate is invalid, you will get a HTTP 400.
            filters.Add(new ValidateModelFilter());

            // Adds Cors header to the response.
            filters.Add( new CorsFilter(logger) );
            
            // Adds CSP header to the response.
            filters.Add( new CSPFilter(logger) );

            // log (but not handle) unhandled exceptions
            filters.Add(new ExceptionLoggingFilter(logger));
        }
    }
}