using System.Web.Mvc;
using Serilog;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Controllers
{
    public class AngularController : BaseController
    {
        public AngularController()
            : base(Log.Logger.ForContext<AngularController>())
        { }

        [HttpGet]
        [AllowAnonymous]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }
    }
}