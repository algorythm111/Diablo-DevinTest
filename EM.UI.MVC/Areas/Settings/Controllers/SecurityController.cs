using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("Securities")]
    public class SecuritiesController : BaseController
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }

        [Route("Detail/{securityId:int}")]
        [Trace]
        public ActionResult SecurityDetail(int securityId)
        {
            return View("SecurityDetail");
        }

        [Route("Detail")]
        [Trace]
        public ActionResult NewPlan()
        {
            return View("SecurityDetail");
        }
    }
}