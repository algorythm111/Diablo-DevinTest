using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Navigation.Controllers
{
    [RouteArea("Navigation")]
    [RoutePrefix("")]
    public class NavigationController : Controller
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }
    }
}