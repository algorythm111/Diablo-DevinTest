using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Areas.DeveloperOperations.Controllers
{
    [RouteArea("DeveloperOperations")]
    [RoutePrefix("TFSDashboard")]
    public class TFSDashboardController : BaseController
    {
        // GET: DeveloperOperations/TFSDashboard
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }
    }
}