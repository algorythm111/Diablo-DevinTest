using System;
using System.Web.Optimization;

namespace EM.UI.MVC.Helpers
{
    public static class BundleExtensions
    {
        public static Bundle IncludeBrandingStyles(this Bundle bundle)
        {
            if (bundle == null) throw new ArgumentNullException(nameof(bundle));

            switch (BrandingHelper.GetBrandClass())
            {
                case "baml":
                    return bundle.Include("~/Content/Styles/baml.css");
                case "tda":
                    return bundle.Include("~/Content/Styles/tda.css");
                //case "siebert":
                //    return bundle.Include("~/Content/Styles/siebert.css");
                //case "nextgen":
                //    return bundle.Include("~/Content/Styles/nextgen.css");
            }

            return bundle;
        }
    }
}