using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("Analytics")]
    public class AnalyticsController : Controller
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }

        [Route("OutcomeScenario")]
        public ActionResult NewOutcomeScenario()
        {
            return View("OutcomeScenario");
        }

        [Route("CarveOut")]
        public ActionResult NewCarveOut()
        {
            return View("CarveOut");
        }

        [Route("CarveOutAllocation")]
        public ActionResult CarveOutAllocation()
        {
            return View("CarveOutAllocation");
        }

        [Route("CarveOutAllocationDetail")]
        public ActionResult CarveOutAllocationDetail()
        {
            return View("CarveOutAllocationDetail");
        }
    }
}