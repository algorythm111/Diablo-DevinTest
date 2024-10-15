using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("Transactions.CapControls")]
    public class CapControlsController : Controller
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }
    }
}