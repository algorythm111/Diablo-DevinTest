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

            bundles.Add(new ScriptBundle("~/bundles/js/Reports/JQWidgets/")
                .Include("~/Areas/Reports/JQWidgets/scripts/jquery-{version}.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jquery.dform-{version}.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxcore.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxdata.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxbuttons.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxscrollbar.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxmenu.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxpanel.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxcheckbox.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxlistbox.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxdropdownlist.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxradiobutton.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxeditor.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxgrid.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxgrid.columnsresize.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxgrid.columnsreorder.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxgrid.sort.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxgrid.pager.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxgrid.selection.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxgrid.edit.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxgrid.filter.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxgrid.storage.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxcolorpicker.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxwindow.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxdropdownbutton.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxvalidator.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxinput.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxtextarea.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxgrid.aggregates.js")
                .Include("~/Areas/Reports/JQWidgets/jqxinitilization.js")
                .Include("~/Areas/Reports/JQWidgets/customjqx.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxgrid.grouping.js")
                .Include("~/Areas/Reports/JQWidgets/gateway.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/bootstrap.js")
                .Include("~/Areas/Reports/JQWidgets/scripts/jqxsortable.js")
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