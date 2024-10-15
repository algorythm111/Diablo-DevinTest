using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("EsppEnrollments")]
    public class ESPPEnrollmentsController : BaseController
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View("Index");
        }
    }
}