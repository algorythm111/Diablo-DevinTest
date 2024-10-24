using Datadog.Trace.Annotations;
using System;
using System.Web.Mvc;
using System.Web.Optimization;

namespace EM.UI.MVC.Areas.StyleGuide
{
    public class StyleGuideAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "StyleGuide";
            }
        }

        [Trace]
        public override void RegisterArea(AreaRegistrationContext context) 
        {
            RegisterRoutes(context);
            RegisterBundles(BundleTable.Bundles);
        }

        [Trace]
        private void RegisterRoutes(AreaRegistrationContext context)
        {
            context.MapRoute(
                "StyleGuide_default",
                "StyleGuide/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }

        [Trace]
        private void RegisterBundles(BundleCollection bundles)
        {
            if (bundles == null) { throw new ArgumentNullException("bundles"); }

            // Scripts needed for this Area
            bundles.Add(new ScriptBundle("~/bundles/js/StyleGuide/")
                .Include("~/Areas/StyleGuide/Angular/StyleGuide.module.js")
                .IncludeDirectory("~/Areas/StyleGuide/Angular", "*.js", true));

        }
    }
}