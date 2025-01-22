using EM.UI.MVC.Controllers;
using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("BulkAccountingUpdate")]
    public class BulkAccountingUpdateController : Controller
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }
        
        [Route("BulkUpdate")]
        [Trace]
        public ActionResult BulkUpdate()
        {
            return View("BulkUpdate");
        }
    }
}