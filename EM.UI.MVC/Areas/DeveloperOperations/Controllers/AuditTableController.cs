using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.DeveloperOperations.Controllers
{
    [RouteArea("DeveloperOperations")]
    [RoutePrefix("AuditTable")]
    public class AuditTableController : Controller
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }

        [Route("Detail/{tblhist}")]
        [Trace]
        public ActionResult AuditDetail(string tblhist)
        {
            return View("AuditDetail");
        }
    }
}