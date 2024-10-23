using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("EsppParticipantPortal")]
    public class ESPPParticipantPortalController : Controller
    {
        // GET: Settings/ESPPParticipantPortal
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }
    }
}