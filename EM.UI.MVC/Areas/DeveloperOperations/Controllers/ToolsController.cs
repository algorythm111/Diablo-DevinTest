using EM.UI.MVC.Controllers;
using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.DeveloperOperations.Controllers
{
    [RouteArea("DeveloperOperations")]
    [RoutePrefix("Tools")]
    public class ToolsController : BaseController
    {
        // GET: DeveloperOperations/Tools
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }
    }
}