using System.Web.Mvc;
using EM.UI.MVC.Controllers;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("Securities")]
    public class SecuritiesController : BaseController
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }

        [Route("Detail/{securityId:int}")]
        public ActionResult SecurityDetail(int securityId)
        {
            return View("SecurityDetail");
        }

        [Route("Detail")]
        public ActionResult NewPlan()
        {
            return View("SecurityDetail");
        }
    }
}