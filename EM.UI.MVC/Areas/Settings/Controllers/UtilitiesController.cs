using System.Web.Mvc;
using EM.UI.MVC.Controllers;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("Utilities")]
    public class UtilitiesController : BaseController
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }
    }
}