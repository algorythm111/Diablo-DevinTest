using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("DocumentManagement")]
    public class DocumentManagementController : Controller
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }

        [Route("DocumentPackageDetails")]
        [Trace]
        public ActionResult DocumentPackageDetail()
        {
            return View("DocumentPackageDetails");
        }

        [Route("DocumentPackageDetails/{id:int}")]
        [Trace]
        public ActionResult DocumentPackageDetail(int _=0)
        {
            return View("DocumentPackageDetails");
        }
    }
}