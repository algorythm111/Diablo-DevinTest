using System;
using System.Web.Mvc;
using System.Web.Optimization;

namespace EM.UI.MVC.Areas.Home
{
    public class HomeAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Home";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            RegisterRoutes(context);
            RegisterBundles(BundleTable.Bundles);
        }

        private void RegisterRoutes(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Home_default",
                "{controller}/{action}/{id}",
                new {action = "Index", controller = "Home", id = UrlParameter.Optional},
                new { controller = "Home"}
                );
        }

        private void RegisterBundles(BundleCollection bundles)
        {
            if (bundles == null) { throw new ArgumentNullException("bundles"); }

            // Scripts needed for this Area
            bundles.Add(new ScriptBundle("~/bundles/js/Home/")
                .Include("~/Areas/Home/Angular/home.module.js")
                .IncludeDirectory("~/Areas/Home/Angular", "*.js", true));

        }
    }
}