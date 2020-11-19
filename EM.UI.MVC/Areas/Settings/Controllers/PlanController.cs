using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("Plan")]
    public class PlanController : BaseController
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View("Index");
        }

        [Route("Detail/{planId:int}")]
        [Transaction(Web = true)]
        public ActionResult PlanDetail(int planId)
        {
            return View("PlanDetail");
        }

        [Route("Detail")]
        [Transaction(Web = true)]
        public ActionResult NewPlan()
        {
            return View("PlanDetail");
        }


    }
}