using NewRelic.Api.Agent;
using System.Web.Mvc;
using System.Web.Routing;

namespace EM.UI.MVC
{
    public class RouteConfig
    {
        [Transaction]
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.IgnoreRoute("favicon.ico");
            routes.MapMvcAttributeRoutes();
            routes.RouteExistingFiles = true;
            routes.IgnoreRoute("help/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
