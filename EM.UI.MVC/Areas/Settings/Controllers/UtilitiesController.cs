using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("Utilities")]
    public class UtilitiesController : BaseController
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }
    }
}