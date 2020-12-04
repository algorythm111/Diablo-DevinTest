using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Areas.DeveloperOperations.Controllers
{
    [RouteArea("DeveloperOperations")]
    [RoutePrefix("TFSDashboard")]
    public class TFSDashboardController : BaseController
    {
        // GET: DeveloperOperations/TFSDashboard
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }
    }
}