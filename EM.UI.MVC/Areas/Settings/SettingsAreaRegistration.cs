using Datadog.Trace.Annotations;
using System;
using System.Web.Mvc;
using System.Web.Optimization;

namespace EM.UI.MVC.Areas.Settings
{
    public class SettingsAreaRegistration : AreaRegistration
    {
        public override string AreaName => "Settings";

        [Trace]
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
            bundles.Add(new ScriptBundle("~/bundles/js/Settings/")

                .IncludeDirectory("~/Areas/Administration/Angular/DocumentManagement/Recipients", "*.js")

                .Include("~/Areas/Administration/Angular/Status/admin.status.module.js")
                .IncludeDirectory("~/Areas/Administration/Angular/Status", "*.js", true)

                .Include("~/Areas/Settings/Angular/Plans/settings.plans.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/Plans", "*.js", true)
                .Include("~/Areas/Settings/Angular/ESPP Plans/settings.esppplans.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/ESPP Plans", "*.js", true)

                .Include("~/Areas/Settings/Angular/ESPPSalaries/settings.esppsalaries.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/ESPPSalaries", "*.js", true)

                //.Include("~/Areas/Settings/Angular/ESPPVolatilityRate/settings.esppvolatilityrate.module.js")
                //.IncludeDirectory("~/Areas/Settings/Angular/ESPPVolatilityRate", "*.js", true)

                .Include("~/Areas/Settings/Angular/ESPPParticipantPortal/settings.esppparticipantportal.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/ESPPParticipantPortal", "*.js", true)

                .Include("~/Areas/Settings/Angular/ESPPLookups/settings.espplookups.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/ESPPLookups", "*.js", true)

                .Include("~/Areas/Settings/Angular/Utilities/settings.util.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/Utilities", "*.js", true)

                .Include("~/Areas/Settings/Angular/Accounting/settings.accounting.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/Accounting", "*.js", true)

                .Include("~/Areas/Settings/Angular/Securities/settings.securities.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/Securities", "*.js", true)

                .Include("~/Areas/Settings/Angular/DashboardEditor/settings.dashboardeditor.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/DashboardEditor", "*.js", true)

                .Include("~/Areas/Settings/Angular/Utilities/Lookups/Services/settings.utilities.lookups.services.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/Utilities/Lookups/Services", "*.js", true)

                .Include("~/Areas/Settings/Angular/Company/Contacts/settings.company.contacts.module.js")

                .Include("~/Areas/Settings/Angular/Company/settings.company.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/Company", "*.js", true)

                .Include("~/Areas/Settings/Angular/InvestorFirms/settings.investorfirms.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/InvestorFirms", "*.js", true)

                .Include("~/Areas/Settings/Angular/Restrictions/settings.restrictions.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/Restrictions", "*.js", true)

                .Include("~/Areas/Settings/Angular/BulkAccountingUpdate/settings.bulkaccounting.module.js")
                .IncludeDirectory("~/Areas/Settings/Angular/BulkAccountingUpdate", "*.js", true)

            );

            // CSS needed for this area
            bundles.Add(new StyleBundle("~/Settings/css")
                .IncludeDirectory("~/Areas/Settings/Content", "*.css", true));

        }
    }
}