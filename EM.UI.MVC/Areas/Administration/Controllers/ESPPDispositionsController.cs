using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("EsppDispositions")]
    public class ESPPDispositionsController : BaseController
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View("Index");
        }

        [Route("Detail/{dispositionId:int}")]
        [Trace]
        public ActionResult DispositionDetail(int dispositionId)
        {
            return View("DispositionDetail");
        }

        [Route("Detail")]
        [Trace]
        public ActionResult NewDisposition()
        {
            return View("DispositionDetail");
        }
    }
}