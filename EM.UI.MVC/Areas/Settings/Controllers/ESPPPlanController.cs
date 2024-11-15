using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("EsppPlans")]
    public class EsppPlanController : BaseController
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View("Index");
        }

        [Route("Detail/{planId:int}")]
        [Trace]
        public ActionResult PlanDetail(int planId)
        {
            return View("PlanDetail");
        }

        [Route("Detail")]
        [Trace]
        public ActionResult NewPlan()
        {
            return View("PlanDetail");
        }
    }
}