using Datadog.Trace.Annotations;
using System;
using System.Web.Mvc;
using System.Web.Optimization;

namespace EM.UI.MVC.Areas.Navigation
{
    public class NavigationAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Navigation";
            }
        }

        [Trace]
        public override void RegisterArea(AreaRegistrationContext context)
        {
            RegisterBundles(BundleTable.Bundles);
            RegisterRoutes(context);
        }

        [Trace]
        private void RegisterRoutes(AreaRegistrationContext context)
        {

        }

        [Trace]
        private void RegisterBundles(BundleCollection bundles)
        {
            if (bundles == null) { throw new ArgumentNullException(nameof(bundles)); }

            // Scripts needed for this Area
            bundles.Add(new ScriptBundle("~/bundles/js/Navigation/")
                .Include("~/Areas/Navigation/Angular/em.nav.module.js")
                .IncludeDirectory("~/Areas/Navigation/Angular", "*.js", true));



            // CSS needed for this area
            bundles.Add(new StyleBundle("~/Navigation/css")
                .IncludeDirectory("~/Areas/Navigation/Content/", "*.css", true));

        }
    }
}