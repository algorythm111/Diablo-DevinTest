using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("DocumentManagement")]
    public class DocumentManagementController : Controller
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }

        [Route("DocumentPackageDetails")]
        public ActionResult DocumentPackageDetail()
        {
            return View("DocumentPackageDetails");
        }
    }
}