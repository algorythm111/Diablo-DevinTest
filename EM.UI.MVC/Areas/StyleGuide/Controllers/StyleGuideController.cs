using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.StyleGuide.Controllers
{
    public class StyleGuideController : Controller
    {
        // GET: StyleGuide/StyleGuide
        [Trace]
        public ActionResult Index()
        {
            return View("StyleGuide");
        }
    }
}