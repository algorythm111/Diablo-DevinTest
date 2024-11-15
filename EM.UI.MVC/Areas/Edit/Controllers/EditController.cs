using System.Web.Mvc;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Areas.Edit.Controllers
{
    [RouteArea("Edit")]
    [RoutePrefix("Document")]
    public class DocumentController : Controller
    {
        [Route("")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }
    }
}