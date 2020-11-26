using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.StyleGuide.Controllers
{
    public class StyleGuideController : Controller
    {
        // GET: StyleGuide/StyleGuide
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View("StyleGuide");
        }
    }
}