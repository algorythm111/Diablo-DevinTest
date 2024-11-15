using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("Analytics")]
    public class AnalyticsController : Controller
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }

        [Route("OutcomeScenario")]
        [Trace]
        public ActionResult NewOutcomeScenario()
        {
            return View("OutcomeScenario");
        }

        [Route("CarveOut")]
        [Trace]
        public ActionResult NewCarveOut()
        {
            return View("CarveOut");
        }

        [Route("CarveOutAllocation")]
        [Trace]
        public ActionResult CarveOutAllocation()
        {
            return View("CarveOutAllocation");
        }

        [Route("CarveOutAllocationDetail")]
        [Trace]
        public ActionResult CarveOutAllocationDetail()
        {
            return View("CarveOutAllocationDetail");
        }
    }
}