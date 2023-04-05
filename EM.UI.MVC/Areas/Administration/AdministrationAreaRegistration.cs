using NewRelic.Api.Agent;
using System;
using System.Web.Mvc;
using System.Web.Optimization;

namespace EM.UI.MVC.Areas.Administration
{
    public class AdministrationAreaRegistration : AreaRegistration
    {
        public override string AreaName => "Administration";

        [Transaction]
        public override void RegisterArea(AreaRegistrationContext context)
        {
            RegisterBundles(BundleTable.Bundles);
            RegisterRoutes(context);
        }

        [Trace]
        private void RegisterRoutes(AreaRegistrationContext context)
        {
            // Conventional routing is disabled in favor of attribute based routing
            //context.MapRoute(
            //    "Administration_default",
            //    "Administration/{controller}/{action}/{id}",
            //    new { action = "Index", id = UrlParameter.Optional }
            //);
        }

        [Trace]
        private void RegisterBundles(BundleCollection bundles)
        {
            if (bundles == null) { throw new ArgumentNullException(nameof(bundles)); }

            // Scripts needed for this Area
            bundles.Add(new ScriptBundle("~/bundles/js/Administration/")
                         .Include("~/Areas/Administration/Angular/Analytics/admin.analytics.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/Analytics", "*.js", true)
                        .Include("~/Areas/Administration/Angular/Grants/Services/admin.grants.services.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/Grants/Services", "*.js", true)
                         .Include("~/Areas/Administration/Angular/Grants/admin.grants.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/Grants", "*.js", true)
                         .Include("~/Areas/Administration/Angular/Communications/admin.comms.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/Communications", "*.js", true)
                         .Include("~/Areas/Administration/Angular/Transactions/admin.transactions.module.js")
                         .Include("~/Areas/Administration/Angular/Transactions/Services/admin.transactions.services.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/Transactions", "*.js", true)
                         .Include("~/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/ESPPOfferingPeriods", "*.js", true)
                         .Include("~/Areas/Administration/Angular/Status/admin.status.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/Status", "*.js", true)
                         .Include("~/Areas/Administration/Angular/Participants/Services/admin.part.services.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/Participants/Services", "*.js", true)
                         .Include("~/Areas/Administration/Angular/Participants/admin.part.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/Participants", "*.js", true)
                         .Include("~/Areas/Settings/Angular/Utilities/Lookups/Services/settings.utilities.lookups.services.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/Utilities/Lookups/Services", "*.js", true)
                         .Include("~/Areas/Settings/Angular/Company/Contacts/settings.company.contacts.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/Company/Contacts", "*.js", true)
                         .Include("~/Areas/Administration/Angular/DocumentManagement/DocumentEnvelopes/admin.documentManagement.documentEnvelopes.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/DocumentManagement/DocumentEnvelopes", "*.js", true)
                         .Include("~/Areas/Administration/Angular/DocumentManagement/DocumentPackages/admin.documentManagement.documentPackages.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/DocumentManagement/DocumentPackages", "*.js", true)
                         .Include("~/Areas/Administration/Angular/DocumentManagement/SelectorDirectives/admin.documentManagement.selectorDirectives.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/DocumentManagement/SelectorDirectives", "*.js", true)
                         .Include("~/Areas/Administration/Angular/DocumentManagement/ListDirectives/admin.documentManagement.listDirectives.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/DocumentManagement/ListDirectives", "*.js", true)
                         .Include("~/Areas/Administration/Angular/DocumentManagement/admin.documentManagement.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/DocumentManagement", "*.js", true)
                         .Include("~/Areas/Administration/Angular/ESPPDispositions/admin.esppDispositions.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/ESPPDispositions", "*.js", true)
                         .Include("~/Areas/Administration/Angular/ESPPTransactions/admin.esppTransactions.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/ESPPTransactions", "*.js", true)
                         .Include("~/Areas/Administration/Angular/ESPPEnrollments/admin.esppEnrollments.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/ESPPEnrollments", "*.js", true)
                         .Include("~/Areas/Administration/Angular/ESPPNotifications/admin.esppNotifications.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/ESPPNotifications", "*.js", true)
                         .Include("~/Areas/Administration/Angular/ESPPProviders/admin.esppProviders.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/ESPPProviders", "*.js", true)
                         .Include("~/Areas/Administration/Angular/FileManager/admin.fileManager.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/FileManager", "*.js", true));
            // CSS needed for this area
            bundles.Add(new StyleBundle("~/Administration/css")
                .IncludeDirectory("~/Areas/Administration/Content/", "*.css", true));


            //File Manager JS
            bundles.Add(new ScriptBundle("~/bundles/js/syncfusion").Include(
                "~/Content/node_modules/@syncfusion/ej2-base/dist/global/ej2-base.min.js",
                "~/Content/node_modules/@syncfusion/ej2-layouts/dist/global/ej2-layouts.min.js",
                "~/Content/node_modules/@syncfusion/ej2-buttons/dist/global/ej2-buttons.min.js",
                "~/Content/node_modules/@syncfusion/ej2-popups/dist/global/ej2-popups.min.js",
                "~/Content/node_modules/@syncfusion/ej2-data/dist/global/ej2-data.min.js",
                "~/Content/node_modules/@syncfusion/ej2-inputs/dist/global/ej2-inputs.min.js",
                "~/Content/node_modules/@syncfusion/ej2-lists/dist/global/ej2-lists.min.js",
                "~/Content/node_modules/@syncfusion/ej2-dropdowns/dist/global/ej2-dropdowns.min.js",
                "~/Content/node_modules/@syncfusion/ej2-splitbuttons/dist/global/ej2-splitbuttons.min.js",
                "~/Content/node_modules/@syncfusion/ej2-navigations/dist/global/ej2-navigations.min.js",
                "~/Content/node_modules/@syncfusion/ej2-grids/dist/global/ej2-grids.min.js",
                "~/Content/node_modules/@syncfusion/ej2-filemanager/dist/global/ej2-filemanager.min.js"));

            //File Manager CSS
            bundles.Add(new StyleBundle("~/Content/css/syncfusion").Include(
                "~/Content/node_modules/@syncfusion/ej2-base/styles/material.css",
                "~/Content/node_modules/@syncfusion/ej2-inputs/styles/material.css",
                "~/Content/node_modules/@syncfusion/ej2-popups/styles/material.css",
                "~/Content/node_modules/@syncfusion/ej2-buttons/styles/material.css",
                "~/Content/node_modules/@syncfusion/ej2-splitbuttons/styles/material.css",
                "~/Content/node_modules/@syncfusion/ej2-layouts/styles/material.css",
                "~/Content/node_modules/@syncfusion/ej2-navigations/styles/material.css",
                "~/Content/node_modules/@syncfusion/ej2-grids/styles/material.css",
                "~/Content/node_modules/@syncfusion/ej2-filemanager/styles/material.css"
                ));

        }
    }
}