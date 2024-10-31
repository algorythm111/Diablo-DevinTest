using Datadog.Trace.Annotations;
using System.Web.Mvc;
using System.Web.Routing;

namespace EM.UI.MVC
{
    public class RouteConfig
    {
        [Trace]
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.IgnoreRoute("favicon.ico");
            routes.MapMvcAttributeRoutes();
            routes.RouteExistingFiles = true;
            routes.IgnoreRoute("help/{*pathInfo}");
            routes.IgnoreRoute("help_espp/{*pathInfo}");
            routes.IgnoreRoute("help_sec16/{*pathInfo}");

            routes.MapRoute(
                name: "Angular",
                url: "Dashboard/{*.}",
                defaults: new { controller = "Angular", action = "Index" }
            );
            
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
