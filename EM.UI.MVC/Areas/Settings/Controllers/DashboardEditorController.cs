using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("DashboardEditor")]
    public class DashboardEditorController : BaseController
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View("Index");
        }
    }
}