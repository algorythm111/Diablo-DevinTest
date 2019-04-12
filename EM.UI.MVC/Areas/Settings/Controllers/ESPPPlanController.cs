using System.Web.Mvc;
using EM.UI.MVC.Controllers;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("EsppPlans")]
    public class EsppPlanController : BaseController
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View("Index");
        }

        [Route("Detail/{planId:int}")]
        public ActionResult PlanDetail(int planId)
        {
            return View("PlanDetail");
        }

        [Route("Detail")]
        public ActionResult NewPlan()
        {
            return View("PlanDetail");
        }
    }
}