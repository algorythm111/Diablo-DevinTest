using System.Configuration;
using System.Web;
using System.Web.Mvc;
using EM.UI.MVC.Helpers;

namespace EM.UI.MVC.CustomHtmlHelper
{
    public static class CustomHtmlHelper
    {

        public static IHtmlString CSPNonce(this HtmlHelper helper)
        {
            var owinContext = helper.ViewContext.HttpContext.GetOwinContext();
            return new HtmlString(owinContext.Get<string>("CSPNonce"));
        }

        public static IHtmlString RenderBrandedFavicon(this HtmlHelper htmlHelper)
        {
            string faviconPath = htmlHelper.GetBrandedAssetAbsolutePath("favicon.ico");
            string html = string.Format(@"<link rel=""icon"" href=""{0}"" />", faviconPath);
            return new HtmlString(html);
        }

        private static string GetBrandedAssetAbsolutePath(this HtmlHelper htmlHelper, string assetPath)
        {
            string companyName = ConfigurationManager.AppSettings["CompanyName"] ?? "";
            string brandClass = BrandingHelper.GetBrandClass(companyName.ToLower());

            UrlHelper urlHelper = new UrlHelper(htmlHelper.ViewContext.RequestContext, htmlHelper.RouteCollection);
            return urlHelper.Content("~/Content/assets/" + brandClass + "/" + assetPath.TrimStart('/'));
        }
    }
}