using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("EsppLookups")]
    public class ESPPLookupsController : Controller
    {
        // GET: Settings/ESPPParticipantPortal
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }

        [Route("Detail/{lookupId:int}")]
        [Trace]
        public ActionResult LookupDetail(int lookupId)
        {
            return View("LookupDetail");
        }

        [Route("Detail")]
        [Trace]
        public ActionResult NewLookup()
        {
            return View("LookupDetail");
        }
    }
}