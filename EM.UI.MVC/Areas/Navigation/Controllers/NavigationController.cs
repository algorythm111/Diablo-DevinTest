using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Navigation.Controllers
{
    [RouteArea("Navigation")]
    [RoutePrefix("")]
    public class NavigationController : Controller
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }
    }
}