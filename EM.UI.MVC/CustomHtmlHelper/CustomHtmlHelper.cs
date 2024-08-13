using System;
using System.Configuration;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using System.Web.Optimization;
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

        public static MvcHtmlString GetCSPWithNonce()
        {
            
            return new MvcHtmlString("default - src 'self'; " +
                                     "base-uri 'self';" +
                                     "connect-src 'self' https://bam.nr-data.net https://app.pendo.io https://acsbapp.com;" +
                                     "form-action 'self' https://uschat1.contivio.com https://help.insightsoftware.com;" +
                                     "font-src 'self' https://cdnjs.cloudflare.com https://fonts.gstatic.com https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net data:;" +
                                     "img-src 'self' https://sdr.totango.com https://bam.nr-data.net https://app.pendo.io https://fonts.gstatic.com https://fonts.googleapis.com data:;" +
                                     "style-src 'self' 'unsafe-inline' https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net https://fonts.googleapis.com;" +
                                     "style-src-elem 'self' 'unsafe-inline' https://uschat1.contivio.com https://cdnjs.cloudflare.com https://fonts.googleapis.com https://cdn.pendo.io https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net https://fonts.googleapis.com;" +
                                     "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://cdn.pendo.io https://app.pendo.io https://tracker.totango.com https://bam.nr-data.net https://js-agent.newrelic.com https://cdn.jsdelivr.net https://fonts.googleapis.com;" +
                                     "script-src-elem 'self' 'unsafe-inline' 'unsafe-eval' https://js-agent.newrelic.com https://tracker.totango.com https://uschat1.contivio.com https://cdn.pendo.io https://app.pendo.io https://acsbap.com https://acsbapp.com https://js-agent.newrelic.com https://bam.nr-data.net https://madcappulse.certent.com https://cdnjs.cloudflare.com https://cdn.jsdelivr.net https://fonts.googleapis.com https://acsbapp.com;"
            );
        }
        /// <summary>
        /// Generates an HTML link tag referencing the favicon icon for the current brand.
        /// </summary>
        /// <remarks>
        /// This method attempts to locate the favicon for the current brand based on configuration settings.
        /// If the branded favicon cannot be found, it returns <see cref="null"/>, causing the web page to fall
        /// back to the default favicon typically located at the root of the website (usually /favicon.ico).
        /// </remarks>
        /// <param name="htmlHelper">An instance of the <see cref="HtmlHelper"/> class used for accessing view 
        /// context information.</param>
        /// <returns>
        /// An <see cref="IHtmlString"/> representing the generated HTML link tag for the branded favicon, 
        /// or <see cref="null"/> if the branded favicon is not found.
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown if the htmlHelper parameter is null.</exception>
        public static IHtmlString RenderBrandedFavicon(this HtmlHelper htmlHelper)
        {
            if (htmlHelper == null) throw new ArgumentNullException(nameof(htmlHelper));

            string faviconPath = htmlHelper.GetBrandedAssetAbsolutePath("favicon.ico");
            if (faviconPath == null) return null;
            return new HtmlString($"<link rel=\"icon\" href=\"{faviconPath}\" />");
        }

        private static string GetBrandedAssetAbsolutePath(this HtmlHelper htmlHelper, string assetPath)
        {
            if (htmlHelper == null) throw new ArgumentNullException(nameof(htmlHelper));
            if (assetPath == null) throw new ArgumentNullException(nameof(assetPath));

            string companyName = ConfigurationManager.AppSettings["CompanyName"] ?? "";
            string brandClass = BrandingHelper.GetBrandClass(companyName.ToLower());
            string virtualPath = "~/Content/assets/" + brandClass + "/" + assetPath.TrimStart('/');

            if (HostingEnvironment.VirtualPathProvider.FileExists(virtualPath) && htmlHelper.ViewContext != null)
            {
                UrlHelper urlHelper = new UrlHelper(htmlHelper.ViewContext.RequestContext, htmlHelper.RouteCollection);
                return urlHelper.Content(virtualPath);
            }

            return null;
        }

        public static IHtmlString RenderSyncfusionStyles(this HtmlHelper htmlHelper)
        {
            if (htmlHelper == null) throw new ArgumentNullException(nameof(htmlHelper));

            string path = BrandingHelper.IsBamlBrand() ? "~/Content/css/baml/ej2"
                        : "~/Content/css/ej2"; // TODO add NextGen

            return Styles.Render(path);
        }
    }
}