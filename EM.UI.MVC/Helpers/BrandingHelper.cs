using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Web;

namespace EM.UI.MVC.Helpers
{
    public static class BrandingHelper
    {
        public static readonly IList<string> TDA_BRAND_NAMES = new ReadOnlyCollection<string>(new List<string> {
            "equity360",
            "tda"
        });

        public const string TDA_BRAND = "tda";

        public const string TDA_BRAND_COMPANY = "TD Ameritrade";

        public static bool IsTdaBrand(string companyName)
        {
            return TDA_BRAND_NAMES.Contains(companyName);
        }

        public static string GetBrandClass(string companyName)
        {
            return IsTdaBrand(companyName) ? TDA_BRAND : companyName;
        }
    }
}