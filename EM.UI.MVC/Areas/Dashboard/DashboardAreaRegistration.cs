using NewRelic.Api.Agent;
using System;
using System.Web.Mvc;
using System.Web.Optimization;

namespace EM.UI.MVC.Areas.Dashboard
{
    public class DashboardAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Dashboard";
            }
        }

        [Transaction]
        public override void RegisterArea(AreaRegistrationContext context) 
        {
            RegisterRoutes(context);
            RegisterBundles(BundleTable.Bundles);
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
            bundles.Add(new ScriptBundle("~/bundles/js/Dashboard/")
                .Include("~/Areas/Dashboard/Angular/dashboard.module.js")
                .IncludeDirectory("~/Areas/Dashboard/Angular", "*.js", true));


            // CSS needed for this area
            bundles.Add(new StyleBundle("~/Dashboard/css")
                .IncludeDirectory("~/Areas/Dashboard/Content/", "*.css", true));
        }
    }
}