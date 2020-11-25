using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Reports.Controllers
{
    [RouteArea("Reports")]
    [RoutePrefix("AuditLogs")]
    public class AuditLogsController : Controller
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }
    }
}