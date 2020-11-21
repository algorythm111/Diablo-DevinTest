using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Navigation.Controllers
{
    [RouteArea("Navigation")]
    [RoutePrefix("")]
    public class NavigationController : Controller
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }
    }
}