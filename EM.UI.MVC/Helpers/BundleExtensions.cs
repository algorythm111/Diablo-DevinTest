using System;
using System.Configuration;
using System.Web.Optimization;

namespace EM.UI.MVC.Helpers
{
    public static class BundleExtensions
    {
        public static Bundle IncludeBrandingStyles(this Bundle bundle)
        {
            if (bundle == null) throw new ArgumentNullException(nameof(bundle));

            var brandingPartner = ConfigurationManager.AppSettings["CompanyName"]?.ToLowerInvariant();

            switch (brandingPartner)
            {
                case "baml":
                    return bundle.Include("~/Content/Styles/baml.css");
                case "nextgen":
                    return bundle.Include("~/Content/Styles/nextgen.css");
            }

            return bundle;
        }
    }
}