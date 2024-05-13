using System.Web;
using System.Web.Mvc;

namespace EM.UI.MVC.CustomHtmlHelper
{
    public static class CustomHtmlHelper
    {

        public static IHtmlString CSPNonce(this HtmlHelper helper)
        {
            var owinContext = helper.ViewContext.HttpContext.GetOwinContext();
            return new HtmlString(owinContext.Get<string>("CSPNonce"));
        }

    }
}