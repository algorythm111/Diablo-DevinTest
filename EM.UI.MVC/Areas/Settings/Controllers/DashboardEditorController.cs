using System.Web.Mvc;
using EM.UI.MVC.Controllers;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("DashboardEditor")]
    public class DashboardEditorController : BaseController
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View("Index");
        }
    }
}