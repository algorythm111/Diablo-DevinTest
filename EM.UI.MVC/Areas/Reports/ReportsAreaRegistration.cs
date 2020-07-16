using EM.UI.MVC.Helpers;
using System;
using System.Configuration;
using System.Web.Mvc;
using System.Web.Optimization;

namespace EM.UI.MVC.Areas.Reports
{
    public class ReportsAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get { return "Reports"; }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            RegisterBundles(BundleTable.Bundles);
            RegisterRoutes(context);
        }

        private void RegisterRoutes(AreaRegistrationContext context)
        {

        }

        private void RegisterBundles(BundleCollection bundles)
        {
            if (bundles == null)
            {
                throw new ArgumentNullException(nameof(bundles));
            }

            // Scripts needed for this Area
            bundles.Add(new ScriptBundle("~/bundles/js/Reports/")
                .Include("~/Areas/Reports/Angular/reports.module.js")
                .Include("~/Areas/Reports/Angular/BatchReporting/reports.batch.module.js")
                .Include("~/Areas/Reports/Angular/ReportBuilder/reports.builder.module.js")
                //.Include("~/Areas/Reports/Angular/ReportBuilder/legacy/reports.builder.module.js")
                .Include("~/Areas/Reports/Angular/AuditLogs/reports.audit.module.js")
                //.Include("~/Areas/Reports/Content/csh.js")
                .IncludeDirectory("~/Areas/Reports/Angular", "*.js", true));

            // CSS needed for this area
            bundles.Add(new StyleBundle("~/Reports/css")
                .IncludeDirectory("~/Areas/Reports/Content/", "*.css", true));

            // Scripts needed for Customized reports
            bundles.Add(new ScriptBundle("~/bundles/js/Reports/JQWidgets/")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxcore.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxgrid.js")
                .IncludeDirectory("~/Areas/Reports/JQWidgets/scripts", "*.js", true)
                .Include("~/Areas/Reports/JQWidgets/jqxinitilization.js")
                .Include("~/Areas/Reports/JQWidgets/customjqx.js")
                .Include("~/Areas/Reports/JQWidgets/customjqx.cc.js")
                .Include("~/Areas/Reports/JQWidgets/gateway.js")
                );

            // CSS needed for Customized reports
            // Note that the bundle name (virtualPath) respects the non-standard path of images
            if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["CompanyName"]) &&
                "BAML".Equals(ConfigurationManager.AppSettings["CompanyName"], StringComparison.InvariantCultureIgnoreCase))
            {
                bundles.Add(new StyleBundle("~/Areas/Reports/JQWidgets/styles/css")
                .IncludeDirectory("~/Areas/Reports/JQWidgets/styles/", "*.css")
                .Include("~/Areas/Reports/JQWidgets/customCSS.css")
                .Include("~/Areas/Reports/JQWidgets/BAMLCSS.css")
                );
            }
            else if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["CompanyName"]) && 
                "tda".Equals(BrandingHelper.GetBrandClass(ConfigurationManager.AppSettings["CompanyName"]), StringComparison.InvariantCultureIgnoreCase) )
            {
                bundles.Add(new StyleBundle("~/Content/Styles/tda")
                  .Include("~/Content/Styles/tda.css")
                );
            }
            else
            {
                bundles.Add(new StyleBundle("~/Areas/Reports/JQWidgets/styles/css")
                .IncludeDirectory("~/Areas/Reports/JQWidgets/styles/", "*.css")
                .Include("~/Areas/Reports/JQWidgets/customCSS.css")
                );
            }
        }
    }
}