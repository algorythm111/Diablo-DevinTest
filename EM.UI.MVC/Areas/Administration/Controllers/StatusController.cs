using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("Status")]
    public class StatusController : Controller
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }
    }
}