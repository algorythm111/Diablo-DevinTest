using System.Web.Mvc;
using EM.UI.MVC.Controllers;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("Plan")]
    public class PlanController : BaseController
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

        [Route("ProposedPlanDetail")]
        public ActionResult NewProposedPlan()
        {
            return View("ProposedPlanDetail");
        }

        [Route("ProposedPlanDetail/{planId:int}")]
        public ActionResult ProposedPlanDetail(int planId)
        {
            return View("PlanDetail");
        }


    }
}