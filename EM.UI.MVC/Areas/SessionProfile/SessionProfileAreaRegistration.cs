using Datadog.Trace.Annotations;
using System;
using System.Web.Mvc;
using System.Web.Optimization;

namespace EM.UI.MVC.Areas.SessionProfile
{
    public class SessionProfileAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "SessionProfile";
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
            if (context == null) { throw new ArgumentNullException("context"); }
        }

        /// <summary>
        /// Minify stuff specific to this bundle here!
        /// </summary>
        /// <param name="bundles"></param>
        [Trace]
        private void RegisterBundles(BundleCollection bundles)
        {
            if (bundles == null) { throw new ArgumentNullException("bundles"); }

            // Scripts needed for this Area
            bundles.Add(new ScriptBundle("~/bundles/js/SessionProfile/")
                .Include("~/Areas/AdminHeader/Angular/adminHeader.module.js")
                .IncludeDirectory("~/Areas/AdminHeader/Angular", "*.js", true)
                .Include("~/Areas/SessionProfile/Angular/sessionProfile.module.js")
                .IncludeDirectory("~/Areas/SessionProfile/Angular", "*.js", true)
                );

            // CSS needed for this area
            bundles.Add(new StyleBundle("~/SessionProfile/css")
                .IncludeDirectory("~/Areas/SessionProfile/Content/", "*.css", true));
        }

    }
}