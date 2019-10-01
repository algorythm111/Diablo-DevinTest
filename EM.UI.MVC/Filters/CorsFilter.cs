
using System.Configuration;
using System.Linq;
using System.Web.Mvc;

namespace EM.UI.MVC.Filters
{
    public class CorsFilter: ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var allowedHosts = ConfigurationManager.AppSettings.Get("ALLOWED_HOSTS");
            if (!string.IsNullOrEmpty(allowedHosts))
            {
                if (filterContext.HttpContext.Request.UrlReferrer != null)
                {
                    var referUri = filterContext.HttpContext.Request.UrlReferrer.AbsoluteUri.ToLower().TrimEnd('/');
                    var allowedHostsList = allowedHosts.Split(';');
                    if (allowedHostsList.Any(x => x == referUri))
                    {
                        filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", referUri);
                        filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Headers", "*");
                        filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Method", "*");
                        filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
                    }
                }
            }
            base.OnActionExecuted(filterContext);
        }
    }
}