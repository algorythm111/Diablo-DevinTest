using Datadog.Trace.Annotations;
using System;
using System.Web.Mvc;
using System.Web.Optimization;

namespace EM.UI.MVC.Areas.AdminHeader
{
    public class AdminHeaderAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "AdminHeader";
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
                "AdminHeader_default",
                "AdminHeader/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }

        [Trace]
        private void RegisterBundles(BundleCollection bundles)
        {
            if (bundles == null) { throw new ArgumentNullException("bundles"); }

        }
    }
}