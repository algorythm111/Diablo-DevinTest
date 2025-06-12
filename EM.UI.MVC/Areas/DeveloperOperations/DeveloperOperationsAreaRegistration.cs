using Datadog.Trace.Annotations;
using System;
using System.Web.Mvc;
using System.Web.Optimization;

namespace EM.UI.MVC.Areas.DeveloperOperations
{
    public class DeveloperOperationsAreaRegistration : AreaRegistration 
    {
        public override string AreaName => "DeveloperOperations";

        [Trace]
        public override void RegisterArea(AreaRegistrationContext context)
        {
            RegisterBundles(BundleTable.Bundles);
            RegisterRoutes(context);
           // RegisterBundles(BundleTable.Bundles);
        }

        [Trace]
        private void RegisterRoutes(AreaRegistrationContext context)
        {

        }

        [Trace]
        private void RegisterBundles(BundleCollection bundles)
        {
            if (bundles == null) { throw new ArgumentNullException(nameof(bundles)); }

            //Scripts needed for this Area
            bundles.Add(new ScriptBundle("~/bundles/js/DeveloperOperations")
                         .Include("~/Areas/DeveloperOperations/Angular/PerformanceMonitor/developerOperations.module.js")
                .IncludeDirectory("~/Areas/DeveloperOperations/Angular/PerformanceMonitor", "*.js", true)
                        .Include("~/Areas/DeveloperOperations/Angular/AuditTable/devops.audittable.module.js")
                .IncludeDirectory("~/Areas/DeveloperOperations/Angular/AuditTable", "*.js", true)
                        .Include("~/Areas/DeveloperOperations/Angular/ApplicationLogs/devops.applicationLogs.module.js")
                .IncludeDirectory("~/Areas/DeveloperOperations/Angular/ApplicationLogs", "*.js", true)
                        .Include("~/Areas/DeveloperOperations/Angular/CompanyInformation/devops.companyinformation.module.js")
                .IncludeDirectory("~/Areas/DeveloperOperations/Angular/CompanyInformation", "*.js", true)
                        .Include("~/Areas/DeveloperOperations/Angular/SchemaProperties/devops.schemaproperties.module.js")
                .IncludeDirectory("~/Areas/DeveloperOperations/Angular/SchemaProperties", "*.js", true)
                        .Include("~/Areas/DeveloperOperations/Angular/TFSDashboard/devops.tfsdashboard.module.js")
                .IncludeDirectory("~/Areas/DeveloperOperations/Angular/TFSDashboard", "*.js", true)
                        .Include("~/Areas/DeveloperOperations/Angular/Tools/developerOperations.tools.module.js")
                .IncludeDirectory("~/Areas/DeveloperOperations/Angular/Tools", "*.js",true));




            // CSS needed for this area
            bundles.Add(new StyleBundle("~/DeveloperOperations/css")
                .IncludeDirectory("~/Areas/DeveloperOperations/Content/", "*.css", true));
        }
    }
}