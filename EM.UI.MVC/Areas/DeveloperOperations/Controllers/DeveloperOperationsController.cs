using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.DeveloperOperations.Controllers
{
    [RouteArea("DeveloperOperations")]
    public class DeveloperOperationsController : Controller
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }
    }
}