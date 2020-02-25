using System.Web.Mvc;
using EM.UI.MVC.Filters;

namespace EM.UI.MVC
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            // use [AllowAnonymous] to bypass this.
            filters.Add(new TokenRequiredFilter());

            // if your modelstate is invalid, you will get a HTTP 400.
            filters.Add(new ValidateModelFilter());

            // Adds Cors header to the response.
            filters.Add( new CorsFilter() );
            filters.Add(new CookiesFilter());
            // log (but not handle) unhandled exceptions
            filters.Add(new ExceptionLoggingFilter());
        }
    }
}