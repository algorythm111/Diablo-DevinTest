using System.Web.Mvc;
using System.Web.Optimization;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Areas.Edit
{
    public class EditAreaRegistration : AreaRegistration
    {
        public override string AreaName => "Edit";

        [Trace]
        public override void RegisterArea(AreaRegistrationContext context)
        {
            RegisterBundles(BundleTable.Bundles);
        }

        [Trace]
        private void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/js/EditDocument")
                .IncludeDirectory("~/Scripts/EditDocument", "*.js", true));

            bundles.Add(new StyleBundle("~/Edit/css")
                .IncludeDirectory("~/Areas/Edit/Content/", "*.css", true));
        }
    }
}