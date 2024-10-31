using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("EsppForfeiturePercentage")]
    public class ESPPForfeiturePercentageController : Controller
    {
        // GET: Settings/ESPPForfeiturePercentage
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View("Index");
        }

        [Route("Detail/{forfeitureExpPctId:int}")]
        [Trace]
        public ActionResult ForfeitureDetail(int forfeitureExpPctId)
        {
            return View("ForfeitureDetail");
        }

        [Route("Detail")]
        [Trace]
        public ActionResult NewForfeiture()
        {
            return View("ForfeitureDetail");
        }
    }
}