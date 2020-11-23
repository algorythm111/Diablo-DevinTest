using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("EsppForfeiturePercentage")]
    public class ESPPForfeiturePercentageController : Controller
    {
        // GET: Settings/ESPPForfeiturePercentage
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View("Index");
        }

        [Route("Detail/{forfeitureExpPctId:int}")]
        [Transaction(Web = true)]
        public ActionResult ForfeitureDetail(int forfeitureExpPctId)
        {
            return View("ForfeitureDetail");
        }

        [Route("Detail")]
        [Transaction(Web = true)]
        public ActionResult NewForfeiture()
        {
            return View("ForfeitureDetail");
        }
    }
}