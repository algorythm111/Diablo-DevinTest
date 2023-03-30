using NewRelic.Api.Agent;
using System.Web.Optimization;

namespace EM.UI.MVC
{
    public class BundleConfig
    {
        [Transaction]
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.IgnoreList.Ignore("*.spec.js");

            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
            "~/Scripts/jquery-{version}.js",
            "~/Scripts/jquery.unobtrusive-ajax.js")
            );

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                "~/Content/node_modules/bootstrap/dist/js/bootstrap.js",
                "~/Scripts/respond.js"));

            bundles.Add(new ScriptBundle("~/bundles/angular")
                .Include("~/Content/node_modules/jquery/dist/jquery.js")
                .Include("~/Content/node_modules/angular/angular.js")
                );

            bundles.Add(new ScriptBundle("~/bundles/angularLibraries")
                .Include("~/Content/node_modules/angular-resource/angular-resource.js")
                .Include("~/Content/bower_components/jquery-ui/jquery-ui.js")
                .Include("~/Content/node_modules/jquery-ui-sortable-animation/jquery.ui.sortable-animation.js")
                .Include("~/Content/node_modules/moment/moment.js") // Moment.js is a legacy project, now in maintenance mode. In most cases, you should choose a different library.
                .Include("~/Content/node_modules/angular-cookies/angular-cookies.js")
                .Include("~/Content/node_modules/angular-aria/angular-aria.js")
                .Include("~/Content/node_modules/angular-sanitize/angular-sanitize.js")
                .Include("~/Content/node_modules/ngStorage/ngStorage.js")
                .Include("~/Content/node_modules/angular-animate/angular-animate.js")
                .Include("~/Content/node_modules/@uirouter/angularjs/release/angular-ui-router.js")
                .Include("~/Content/bower_components/angular-bootstrap/ui-bootstrap-tpls.js")
                .Include("~/Content/node_modules/angular-touch/angular-touch.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.core.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.core.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.auto-resize.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.cellnav.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.edit.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.empty-base-layer.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.expandable.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.exporter.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.grouping.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.importer.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.infinite-scroll.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.move-columns.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.pagination.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.pinning.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.resize-columns.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.row-edit.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.saveState.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.selection.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.tree-base.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.tree-view.js")
                .Include("~/Content/bower_components/angular-ui-grid/ui-grid.validate.js")
                .Include("~/Content/bower_components/angular-auto-validate/dist/jcs-auto-validate.js")
                .Include("~/Content/node_modules/angular-local-storage/dist/angular-local-storage.js")
                .Include("~/Content/node_modules/angular-ui-sortable/src/sortable.js")
                .Include("~/Content/node_modules/angular-nvd3/dist/angular-nvd3.js")
                .Include("~/Content/node_modules/angular-confirm/angular-confirm.js")
                .Include("~/Content/node_modules/ng-csv/build/ng-csv.js")
                .Include("~/Content/node_modules/d3/d3.js")
                .Include("~/Content/node_modules/nvd3/build/nv.d3.js")
                .Include("~/Content/node_modules/angular-datepicker/dist/angular-datepicker.min.js")
                .Include("~/Content/node_modules/angular-messages/angular-messages.js")
                .Include("~/Content/node_modules/angular-material/angular-material.js")
                .Include("~/Content/bower_components/angular-material-time-picker/dist/md-time-picker.js")
                .Include("~/Content/node_modules/angular-treasure-overlay-spinner/src/treasure-overlay-spinner.js")
                .Include("~/Content/node_modules/underscore/underscore-min.js")
                .Include("~/Content/node_modules/checklist-model/checklist-model.js")
                .Include("~/Scripts/d3-mitch-tree.min.js")
                .Include("~/Content/node_modules/bluebird/js/browser/bluebird.js")
                .Include("~/Content/node_modules/angular-input-masks/releases/angular-input-masks-standalone.min.js")
                .IncludeDirectory("~/Areas/Globals", "*.js")
            );

            // Phone validation lib is big! Keeping it in its own bundle and render on the required pages only.
            bundles.Add(new Bundle("~/bundles/phone")
                .Include("~/Content/node_modules/jquery-migrate/dist/jquery-migrate.js")
                .Include("~/Content/node_modules/intl-tel-input/lib/libphonenumber/build/utils.js")
                .Include("~/Content/node_modules/intl-tel-input/build/js/intlTelInput.js")
            );

            bundles.Add(new ScriptBundle("~/bundles/app")
                .IncludeDirectory("~/Scripts/Angular/decorators", "*.js", true)
                .Include("~/Scripts/Angular/modules/userprofile/userprofile.module.js")
                .IncludeDirectory("~/Scripts/Angular/modules/userprofile", "*.js")
                .Include("~/Scripts/Angular/modules/tour/tour.module.js")
                .IncludeDirectory("~/Scripts/Angular/modules/tour", "*.js")
                .Include("~/Scripts/Angular/modules/uicomponents/uic.module.js")
                .IncludeDirectory("~/Scripts/Angular/modules/uicomponents", "*.js", true)
                .Include("~/Scripts/Angular/modules/tokenmgmt/tokenmgmt.module.js")
                .IncludeDirectory("~/Scripts/Angular/modules/tokenmgmt", "*.js")
                .Include("~/Scripts/Angular/modules/gateway/gateway.module.js")
                .IncludeDirectory("~/Scripts/Angular/modules/gateway", "*.js")
                .Include("~/Scripts/Angular/modules/account/account.module.js")
                .IncludeDirectory("~/Scripts/Angular/modules/account", "*.js")
                .Include("~/Scripts/Angular/modules/util/util.module.js")
                .IncludeDirectory("~/Scripts/Angular/modules/util", "*.js")
                .IncludeDirectory("~/Scripts/Angular/modules/multiselect", "*.js")
                .Include("~/Scripts/Angular/modules/header/nav.module.js")
                .IncludeDirectory("~/Scripts/Angular/modules/header", "*.js")
                .Include("~/Scripts/userProfile.js")
                .Include("~/Scripts/currentContext.js")
                .Include("~/Scripts/csh.js")
                .Include("~/Scripts/Angular/modules/pendo/pendo.module.js")
                );

            bundles.Add(new ScriptBundle("~/bundles/js/contivio")
                .Include("~/Scripts/contivio.js")
            );

            // Polyfill for IE to allow AH tree view 
            bundles.Add(new ScriptBundle("~/bundles/js/auditHistory")
                .Include("~/Content/node_modules/@babel/polyfill/dist/polyfill.min.js")
            );

            bundles.Add(new ScriptBundle("~/bundles/js/pendo")
                .Include("~/Scripts/pendo.io.js")
                .Include("~/Scripts/Angular/modules/pendo/pendo.svc.js")
                );

            bundles.Add(new ScriptBundle("~/bundles/js/totango")
                .Include("~/Scripts/totango.js")
                );

            bundles.Add(new ScriptBundle("~/bundles/js/tinymce")
              .Include("~/Content/node_modules/tinymce/tinymce.js")
              .Include("~/Content/node_modules/tinymce/themes/silver/theme.js")
              .Include("~/Content/node_modules/tinymce/icons/default/icons.js")
              .Include("~/Content/node_modules/tinymce/plugins/code/plugin.js")
              .Include("~/Content/node_modules/tinymce/plugins/fullscreen/plugin.js")
              .Include("~/Content/node_modules/tinymce/plugins/autoresize/plugin.js")
              .Include("~/Content/node_modules/tinymce/plugins/fullpage/plugin.js")
              .Include("~/Content/node_modules/tinymce/plugins/hr/plugin.js")
              .Include("~/Content/node_modules/tinymce/plugins/image/plugin.js")
              .Include("~/Content/node_modules/tinymce/plugins/imagetools/plugin.js")
              .Include("~/Content/node_modules/tinymce/plugins/link/plugin.js")
              .Include("~/Content/node_modules/tinymce/plugins/advlist/plugin.js")
              .Include("~/Content/node_modules/tinymce/plugins/lists/plugin.js")
              .Include("~/Content/node_modules/tinymce/plugins/charmap/plugin.js")
              .Include("~/Content/node_modules/tinymce/plugins/print/plugin.js")
              .Include("~/Content/node_modules/tinymce/plugins/searchreplace/plugin.js")
              .Include("~/Content/node_modules/tinymce/plugins/visualblocks/plugin.js")
              .Include("~/Content/node_modules/tinymce/plugins/table/plugin.js")
              .Include("~/Content/node_modules/tinymce/plugins/paste/plugin.js")
              );

            bundles.Add(new ScriptBundle("~/bundles/js/Hotkeys/")
                .Include("~/Scripts/jquery.shortcut.2.01.B.js")
                .Include("~/Scripts/hotkeys.js"));

            bundles.Add(new ScriptBundle("~/bundles/js/navearch/")
                .Include("~/Scripts/jquery-ui-1.11.4.min.js")
                .Include("~/Scripts/navsearch.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/site.css",
                      "~/Content/Styles/primary.min.css"));

            bundles.Add(new StyleBundle("~/Content/newPrimaryCss")
                .Include("~/Content/newprimary.min.css")
                .Include("~/Content/Styles/treasure-overlay-spinner.css")
                .Include("~/Content/font-awesome.css")
                .Include("~/Content/Styles/stickyfooter.css")
                );

            bundles.Add(new StyleBundle("~/Content/primaryCss")
                .Include("~/Content/primary.css")
                .Include("~/Content/Styles/treasure-overlay-spinner.css")
                .Include("~/Content/Styles/stickyfooter.css")
                .Include("~/Content/node_modules/nvd3/build/nv.d3.min.css")
                .Include("~/Content/node_modules/angular-datepicker/dist/angular-datepicker.min.css")
                .Include("~/Content/bower_components/angular-material-time-picker/dist/md-time-picker.css")
                .Include("~/Content/Styles/Areas/Reports/Audit/d3-mitch-tree-theme-default.min.css")
                );

            bundles.Add(new StyleBundle("~/Content/legacyCss")
                .Include("~/Content/LegacyStyles/treasure-overlay-spinner-legacy.css")
                .Include("~/Content/legacy.min.css")
                .Include("~/Content/assets/easi/css/legacy.css")
                .Include("~/Content/assets/easi/css/navsearch.css")
                .Include("~/Content/font-awesome.css")
                .Include("~/Content/LegacyStyles/stickyfooter.css")
                );

            bundles.Add(new ScriptBundle("~/bundles/angularMenu")
                .Include("~/Areas/AdminHeader/Angular/AdminHeader.module.js")
                .IncludeDirectory("~/Areas/AdminHeader/Angular", "*.js"));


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


            BundleTable.EnableOptimizations = true;
#if DEBUG
            // force minification even in debug mode
            BundleTable.EnableOptimizations = false;
#endif

        }
    }
}