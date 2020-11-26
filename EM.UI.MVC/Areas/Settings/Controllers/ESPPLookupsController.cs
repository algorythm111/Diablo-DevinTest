using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("EsppLookups")]
    public class ESPPLookupsController : Controller
    {
        // GET: Settings/ESPPParticipantPortal
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }

        [Route("Detail/{lookupId:int}")]
        [Transaction(Web = true)]
        public ActionResult LookupDetail(int lookupId)
        {
            return View("LookupDetail");
        }

        [Route("Detail")]
        [Transaction(Web = true)]
        public ActionResult NewLookup()
        {
            return View("LookupDetail");
        }
    }
}