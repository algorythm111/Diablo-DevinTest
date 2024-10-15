using EM.UI.MVC.Controllers;
using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("Restrictions")]
    public class RestrictionsController : BaseController
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }
    }
}