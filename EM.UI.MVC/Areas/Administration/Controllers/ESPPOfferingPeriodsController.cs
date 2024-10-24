using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RoutePrefix("ESPPOfferingPeriods")]
    [RouteArea("Administration")]
    public class ESPPOfferingPeriodsController : Controller
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }

        [Route("Detail/{id:int}")]
        [Trace]
        public ActionResult OfferingPeriodsDetail()
        {
            return View();
        }
    }
}