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

            bundles.Add(new ScriptBundle("~/bundles/js/Reports/Loader/")
                .Include("~/Areas/Reports/jQWidgets/scripts/jquery-{version}.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jquery.dform-{version}.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxcore.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxdata.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxbuttons.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxscrollbar.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxmenu.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxpanel.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxcheckbox.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxlistbox.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxdropdownlist.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxradiobutton.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxeditor.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxgrid.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxgrid.columnsresize.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxgrid.columnsreorder.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxgrid.sort.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxgrid.pager.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxgrid.selection.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxgrid.edit.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxgrid.filter.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxgrid.storage.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxcolorpicker.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxwindow.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxdropdownbutton.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxvalidator.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxinput.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxtextarea.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxgrid.aggregates.js")
                .Include("~/Areas/Reports/jQWidgets/jqxinitilization.js")
                .Include("~/Areas/Reports/jQWidgets/customjqx.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/jqxgrid.grouping.js")
                //.Include("~/Areas/Reports/jQWidgets/scripts/moment.min.js")
                .Include("~/Areas/Reports/jQWidgets/gateway.js")
                .Include("~/Areas/Reports/jQWidgets/scripts/bootstrap.js")
                );

            bundles.Add(new StyleBundle("~/Areas/Reports/JQWidgets/styles/css")
                .Include("~/Areas/Reports/JQWidgets/styles/bootstrap.css")
                .Include("~/Areas/Reports/JQWidgets/styles/jqx.base.css")
                .Include("~/Areas/Reports/JQWidgets/styles/jqx.light.css")
                .Include("~/Areas/Reports/JQWidgets/customCSS.css")
                );
        }
    }
}