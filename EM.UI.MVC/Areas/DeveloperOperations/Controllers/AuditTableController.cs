using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.DeveloperOperations.Controllers
{
    [RouteArea("DeveloperOperations")]
    [RoutePrefix("AuditTable")]
    public class AuditTableController : Controller
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }

        [Route("Detail/{tblhist}")]
        [Transaction(Web = true)]
        public ActionResult AuditDetail(string tblhist)
        {
            return View("AuditDetail");
        }
    }
}