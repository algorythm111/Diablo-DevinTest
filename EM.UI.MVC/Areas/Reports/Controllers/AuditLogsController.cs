using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Reports.Controllers
{
    [RouteArea("Reports")]
    [RoutePrefix("AuditLogs")]
    public class AuditLogsController : Controller
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }
    }
}