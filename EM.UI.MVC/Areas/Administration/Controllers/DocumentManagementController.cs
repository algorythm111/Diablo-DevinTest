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

        [Route("DocumentPackageDetails/{id:int}")]
        public ActionResult DocumentPackageDetail(int _=0)
        {
            return View("DocumentPackageDetails");
        }
    }
}