using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.DeveloperOperations.Controllers
{
    [RouteArea("DeveloperOperations")]
    [RoutePrefix("PerformanceMonitor")]
    public class PerformanceMonitorController : Controller
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }
    }
}