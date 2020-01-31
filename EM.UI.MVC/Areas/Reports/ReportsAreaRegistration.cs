using System;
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
                .Include("~/Areas/Reports/Angular/AuditLogs/reports.audit.module.js")
                //.Include("~/Areas/Reports/Content/csh.js")
                .IncludeDirectory("~/Areas/Reports/Angular", "*.js", true));

            // CSS needed for this area
            bundles.Add(new StyleBundle("~/Reports/css")
                .IncludeDirectory("~/Areas/Reports/Content/", "*.css", true));
        }
    }
}