using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("Analytics")]
    public class AnalyticsController : Controller
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }

        [Route("OutcomeScenario")]
        [Transaction(Web = true)]
        public ActionResult NewOutcomeScenario()
        {
            return View("OutcomeScenario");
        }

        [Route("CarveOut")]
        [Transaction(Web = true)]
        public ActionResult NewCarveOut()
        {
            return View("CarveOut");
        }

        [Route("CarveOutAllocation")]
        [Transaction(Web = true)]
        public ActionResult CarveOutAllocation()
        {
            return View("CarveOutAllocation");
        }

        [Route("CarveOutAllocationDetail")]
        [Transaction(Web = true)]
        public ActionResult CarveOutAllocationDetail()
        {
            return View("CarveOutAllocationDetail");
        }
    }
}