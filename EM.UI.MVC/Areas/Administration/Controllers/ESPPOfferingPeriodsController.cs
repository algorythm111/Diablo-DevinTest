using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RoutePrefix("ESPPOfferingPeriods")]
    [RouteArea("Administration")]
    public class ESPPOfferingPeriodsController : Controller
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }

        [Route("Detail/{id:int}")]
        [Transaction(Web = true)]
        public ActionResult OfferingPeriodsDetail()
        {
            return View();
        }
    }
}