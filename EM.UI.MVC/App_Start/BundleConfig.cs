using Datadog.Trace.Annotations;
using EM.UI.MVC.Helpers;
using Serilog;
using System.Web.Optimization;

namespace EM.UI.MVC
{
    public class BundleConfig
    {
        private static readonly ILogger Log = Serilog.Log.Logger.ForContext<BundleConfig>();

        [Trace]
        public static void RegisterBundles(BundleCollection bundles, string companyName)
        {
            Log.Information("Registering bundles for {CompanyName} brand...", companyName);

            bundles.IgnoreList.Ignore("*.spec.js");

            bundles.Add(new Bundle("~/bundles/AngularApp")
                .Include(
                    $"~/Content/Angular/dist/{companyName}/runtime*",
                    $"~/Content/Angular/dist/{companyName}/polyfills*",
                    $"~/Content/Angular/dist/{companyName}/scripts*",
                    $"~/Content/Angular/dist/{companyName}/vendor*",
                    $"~/Content/Angular/dist/{companyName}/main*"));

            bundles.Add(new StyleBundle("~/Content/AngularApp")
                .Include($"~/Content/Angular/dist/{companyName}/styles*"));

            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                "~/Scripts/jquery-{version}.js",
                "~/Scripts/jquery.unobtrusive-ajax.js")
            );

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                 "~/Scripts/jquery.validate*")
            );

            bundles.Add(new Bundle("~/bundles/angular")
                .Include("~/Content/node_modules/jquery/dist/jquery.js")
                .Include("~/Content/node_modules/angular/angular.js")
            );

            bundles.Add(new ScriptBundle("~/bundles/angularLibrariesCommon")
                .Include("~/Content/node_modules/angular-resource/angular-resource.js")
                .Include("~/Content/node_modules/moment/moment.js") // Moment.js is a legacy project, now in maintenance mode. In most cases, you should choose a different library.
                .Include("~/Content/node_modules/angular-cookies/angular-cookies.js")
                .Include("~/Content/node_modules/ngStorage/ngStorage.js")
                .Include("~/Content/node_modules/angular-animate/angular-animate.js")
                .Include("~/Content/node_modules/@uirouter/angularjs/release/angular-ui-router.js")
                .Include("~/Content/node_modules/angular-ui-bootstrap/dist/ui-bootstrap-tpls.js")
                .Include("~/Content/node_modules/angular-treasure-overlay-spinner/src/treasure-overlay-spinner.js")
            );

            bundles.Add(new ScriptBundle("~/bundles/angularLibraries")
                .IncludeDirectory("~/Areas/Globals", "*.js")
                .Include("~/Content/node_modules/angular-aria/angular-aria.js")
                .Include("~/Content/node_modules/ui-grid-draggable-rows/js/draggable-rows.js")
                .Include("~/Content/node_modules/angular-auto-validate/dist/jcs-auto-validate.js")
                .Include("~/Content/node_modules/angular-ui-sortable/src/sortable.js")
                .Include("~/Content/node_modules/angular-confirm/angular-confirm.js")
                .Include("~/Content/node_modules/underscore/underscore.js")
                .Include("~/Content/node_modules/angular-input-masks/releases/angular-input-masks-standalone.js")
                .Include("~/Content/node_modules/jquery-ui/dist/jquery-ui.js")
                .Include("~/Content/node_modules/jquery-ui-sortable-animation/jquery.ui.sortable-animation.js")
                .Include("~/Content/node_modules/angular-sanitize/angular-sanitize.js")
                .Include(
                    /* ui-grid - Loose modules by feature */
                    "~/Content/node_modules/angular-ui-grid/ui-grid.cellnav.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.core.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.edit.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.expandable.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.exporter.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.infinite-scroll.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.move-columns.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.resize-columns.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.selection.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.auto-resize.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.empty-base-layer.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.grouping.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.importer.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.pagination.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.pinning.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.row-edit.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.saveState.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.tree-base.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.tree-view.js",
                    "~/Content/node_modules/angular-ui-grid/ui-grid.validate.js"
                )
                .Include("~/Content/node_modules/angular-nvd3/dist/angular-nvd3.js")
                .Include("~/Content/node_modules/ng-csv/build/ng-csv.js")
                .Include("~/Content/node_modules/d3/d3.js")
                .Include("~/Content/node_modules/nvd3/build/nv.d3.js")
                .Include("~/Content/node_modules/angular-messages/angular-messages.js")
                .Include("~/Content/node_modules/checklist-model/checklist-model.js")
                .Include("~/Content/node_modules/d3-mitch-tree/dist/js/d3-mitch-tree.js")
                .Include("~/Content/node_modules/bluebird/js/browser/bluebird.js")
            );

            // Phone validation lib is big! Keeping it in its own bundle and render on the required pages only.
            bundles.Add(new Bundle("~/bundles/phone")
                .Include("~/Content/node_modules/jquery-migrate/dist/jquery-migrate.js")
                .Include("~/Content/node_modules/intl-tel-input/lib/libphonenumber/build/utils.js")
                .Include("~/Content/node_modules/intl-tel-input/build/js/intlTelInput.js")
            );

            // xlsx lib is big! Keeping it in its own bundle and render on the required pages only.
            bundles.Add(new Bundle("~/bundles/xlsx")
                .Include("~/Content/node_modules/@e965/xlsx/dist/xlsx.full.min.js")
            );

            bundles.Add(new ScriptBundle("~/bundles/appCommon")
               .Include("~/Scripts/Angular/modules/userprofile/userprofile.module.js")
               .IncludeDirectory("~/Scripts/Angular/modules/userprofile", "*.js")
               .Include("~/Scripts/Angular/modules/tokenmgmt/tokenmgmt.module.js")
               .IncludeDirectory("~/Scripts/Angular/modules/tokenmgmt", "*.js")
               .Include("~/Scripts/Angular/modules/gateway/gateway.module.js")
               .IncludeDirectory("~/Scripts/Angular/modules/gateway", "*.js")
               .Include("~/Scripts/Angular/modules/account/account.module.js")
               .IncludeDirectory("~/Scripts/Angular/modules/account", "*.js")
               .Include("~/Scripts/Angular/modules/util/util.module.js")
               .IncludeDirectory("~/Scripts/Angular/modules/util", "*.js")
               .Include("~/Scripts/Angular/modules/pendo/pendo.module.js")
           );

            bundles.Add(new ScriptBundle("~/bundles/app")
                .IncludeDirectory("~/Scripts/Angular/decorators", "*.js", true)
                .Include("~/Scripts/Angular/modules/tour/tour.module.js")
                .IncludeDirectory("~/Scripts/Angular/modules/tour", "*.js")
                .Include("~/Scripts/Angular/modules/uicomponents/uic.module.js")
                .IncludeDirectory("~/Scripts/Angular/modules/uicomponents", "*.js")
                .IncludeDirectory("~/Scripts/Angular/modules/uicomponents/formatted-numbers", "*.js")
                .IncludeDirectory("~/Scripts/Angular/modules/multiselect", "*.js")
                .Include("~/Scripts/Angular/modules/header/nav.module.js")
                .IncludeDirectory("~/Scripts/Angular/modules/header", "*.js")
                .Include("~/Scripts/userProfile.js")
                .Include("~/Scripts/currentContext.js")
            );

            bundles.Add(new Bundle("~/bundles/js/csh")
                .Include("~/Scripts/csh.js") // MadCap v13.0.6142.28919 produces minify errors.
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

            bundles.Add(new Bundle("~/bundles/js/tinymce")
                .Include("~/Content/node_modules/tinymce/tinymce.min.js")
                .Include("~/Content/node_modules/tinymce/themes/silver/theme.min.js")
                .Include("~/Content/node_modules/tinymce/icons/default/icons.min.js")
                .Include("~/Content/node_modules/tinymce/models/dom/model.min.js")
                .Include("~/Content/node_modules/tinymce/plugins/code/plugin.min.js")
                .Include("~/Content/node_modules/tinymce/plugins/fullscreen/plugin.min.js")
                .Include("~/Content/node_modules/tinymce/plugins/autoresize/plugin.min.js")
                .Include("~/Content/node_modules/tinymce/plugins/image/plugin.min.js")
                .Include("~/Content/node_modules/tinymce/plugins/link/plugin.min.js")
                .Include("~/Content/node_modules/tinymce/plugins/advlist/plugin.min.js")
                .Include("~/Content/node_modules/tinymce/plugins/lists/plugin.min.js")
                .Include("~/Content/node_modules/tinymce/plugins/charmap/plugin.min.js")
                .Include("~/Content/node_modules/tinymce/plugins/searchreplace/plugin.min.js")
                .Include("~/Content/node_modules/tinymce/plugins/visualblocks/plugin.min.js")
                .Include("~/Content/node_modules/tinymce/plugins/table/plugin.min.js")
            );

            // Syncfusion Essential JS 2 library. File order does matter because of dependencies.
            // Using Bundle class because ScriptBundle produces minify errors.
            bundles.Add(new Bundle("~/bundles/js/ej2-common")
                .Include("~/Content/node_modules/@syncfusion/ej2-icons/dist/global/ej2-icons.min.js") // no dependencies
                .Include("~/Content/node_modules/@syncfusion/ej2-base/dist/global/ej2-base.min.js") // deps: ej2-icons
                .Include("~/Content/node_modules/@syncfusion/ej2-data/dist/global/ej2-data.min.js") // deps: ej2-base
                .Include("~/Content/node_modules/@syncfusion/ej2-file-utils/dist/global/ej2-file-utils.min.js") // no dependencies
                .Include("~/Content/node_modules/@syncfusion/ej2-compression/dist/global/ej2-compression.min.js") // deps: ej2-file-utils
                .Include("~/Content/node_modules/@syncfusion/ej2-buttons/dist/global/ej2-buttons.min.js") // deps: ej2-base
                .Include("~/Content/node_modules/@syncfusion/ej2-popups/dist/global/ej2-popups.min.js") // deps: ej2-base, ej2-buttons
                .Include("~/Content/node_modules/@syncfusion/ej2-splitbuttons/dist/global/ej2-splitbuttons.min.js") // deps: ej2-base, ej2-popups
                .Include("~/Content/node_modules/@syncfusion/ej2-inputs/dist/global/ej2-inputs.min.js") // deps: ej2-base, ej2-buttons, ej2-popups, ej2-splitbuttons
                .Include("~/Content/node_modules/@syncfusion/ej2-lists/dist/global/ej2-lists.min.js") // deps: ej2-base, ej2-buttons, ej2-data, ej2-popups
                .Include("~/Content/node_modules/@syncfusion/ej2-navigations/dist/global/ej2-navigations.min.js") // deps: ej2-base, ej2-buttons, ej2-data, ej2-inputs, ej2-lists, ej2-popups
                .Include("~/Content/node_modules/@syncfusion/ej2-notifications/dist/global/ej2-notifications.min.js") // deps: ej2-base, ej2-buttons, ej2-popups
                .Include("~/Content/node_modules/@syncfusion/ej2-dropdowns/dist/global/ej2-dropdowns.min.js") // deps: ej2-base, ej2-data, ej2-inputs, ej2-lists, ej2-navigations, ej2-notifications, ej2-popups
                .Include("~/Content/node_modules/@syncfusion/ej2-calendars/dist/global/ej2-calendars.min.js") // deps: ej2-base, ej2-buttons, ej2-inputs, ej2-lists, ej2-popups
            );

            bundles.Add(new Bundle("~/bundles/js/ej2-documenteditor")
                .Include("~/Content/node_modules/@syncfusion/ej2-svg-base/dist/global/ej2-svg-base.min.js") // deps: ej2-base
                .Include("~/Content/node_modules/@syncfusion/ej2-pdf-export/dist/global/ej2-pdf-export.min.js") // ej2-compression
                .Include("~/Content/node_modules/@syncfusion/ej2-excel-export/dist/global/ej2-excel-export.min.js") // deps: ej2-base, ej2-compression
                .Include("~/Content/node_modules/@syncfusion/ej2-charts/dist/global/ej2-charts.min.js") // deps: ej2-base, ej2-calendars, ej2-data, ej2-excel-export, ej2-navigations, ej2-pdf-export, ej2-svg-base
                .Include("~/Content/node_modules/@syncfusion/ej2-office-chart/dist/global/ej2-office-chart.min.js") // deps: ej2-charts
                .Include("~/Content/node_modules/@syncfusion/ej2-documenteditor/dist/global/ej2-documenteditor.min.js")); // deps: ej2-base, ej2-buttons, ej2-calendars, ej2-compression, ej2-dropdowns, ej2-file-utils, ej2-inputs, ej2-navigations, ej2-office-chart, ej2-popups, ej2-splitbuttons

            bundles.Add(new Bundle("~/bundles/js/ej2-filemanager")
                .Include("~/Content/node_modules/@syncfusion/ej2-layouts/dist/global/ej2-layouts.min.js") // deps: ej2-base
                .Include("~/Content/node_modules/@syncfusion/ej2-grids/dist/global/ej2-grids.min.js") // deps: ej2-base, ej2-buttons, ej2-calendars, ej2-compression, ej2-data, ej2-dropdowns, ej2-excel-export, ej2-file-utils, ej2-inputs, ej2-lists, ej2-navigations, ej2-notifications, ej2-pdf-export, ej2-popups, ej2-splitbuttons
                .Include("~/Content/node_modules/@syncfusion/ej2-filemanager/dist/global/ej2-filemanager.min.js")); // deps: ej2-base, ej2-data, ej2-grids, ej2-lists, ej2-inputs, ej2-popups, ej2-buttons, ej2-layouts, ej2-navigations, ej2-splitbuttons

            // Custom branded themes for Syncfusion Essential EJ 2 library.
            // Proper brand bundle will be rendered based on application configuration, see method CustomHtmlHelper.RenderSyncfusionStyles().
            // Using Bundle class because StyleBundle produces minify errors.
            // Minified file certent.min.css, baml.min.css, etc, is used automatically when EnableOptimizations = true.
            bundles.Add(new Bundle("~/Content/css/ej2").IncludeDirectory("~/Content/Styles/ej2", "certent.css"));
            bundles.Add(new Bundle("~/Content/css/baml/ej2").IncludeDirectory("~/Content/Styles/ej2", "baml.css"));
            bundles.Add(new Bundle("~/Content/css/nextgen/ej2").IncludeDirectory("~/Content/Styles/ej2", "nextgen.css"));

            bundles.Add(new ScriptBundle("~/bundles/js/Hotkeys/")
                .Include("~/Scripts/jquery.shortcut.2.01.B.js")
                .Include("~/Scripts/hotkeys.js")
            );

            bundles.Add(new ScriptBundle("~/bundles/js/navearch/")
                .Include("~/Scripts/jquery-ui-1.11.4.min.js")
                .Include("~/Scripts/navsearch.js")
            );

            // TODO not used? remove?
            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/site.css",
                      "~/Content/Styles/primary.min.css")
            );

            bundles.Add(new StyleBundle("~/Content/newPrimaryCss")
                .Include("~/Content/newprimary.min.css")
                .Include("~/Content/font-awesome.css")
                .Include("~/Content/Styles/stickyfooter.css")
            );

            // Using Bundle class because StyleBundle produces minify errors.
            // Minified file primary.min.css is used automatically when EnableOptimizations = true.
            bundles.Add(new Bundle("~/Content/primaryCss")
                .Include("~/Content/primary.css")
                .IncludeBrandingStyles()
            );

            bundles.Add(new StyleBundle("~/Content/legacyCss")
                .Include("~/Content/LegacyStyles/treasure-overlay-spinner-legacy.css")
                .Include("~/Content/legacy.css")
                .Include("~/Content/assets/easi/css/legacy.css")
                .Include("~/Content/assets/easi/css/navsearch.css")
                .Include("~/Content/font-awesome.css")
                .Include("~/Content/LegacyStyles/stickyfooter.css")
            );

            // TODO not used? remove?
            bundles.Add(new ScriptBundle("~/bundles/angularMenu")
                .Include("~/Areas/AdminHeader/Angular/AdminHeader.module.js")
                .IncludeDirectory("~/Areas/AdminHeader/Angular", "*.js")
            );

            BundleTable.EnableOptimizations = true;
#if DEBUG
            // force minification even in debug mode
            BundleTable.EnableOptimizations = false;
#endif
            Log.Information("{Count} bundles registered. Optimizations = {EnableOptimizations}",
                bundles.Count, BundleTable.EnableOptimizations);
        }
    }
}