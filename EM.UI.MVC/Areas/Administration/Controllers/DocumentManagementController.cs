using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("DocumentManagement")]
    public class DocumentManagementController : Controller
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }

        [Route("DocumentPackageDetails")]
        [Transaction(Web = true)]
        public ActionResult DocumentPackageDetail()
        {
            return View("DocumentPackageDetails");
        }

        [Route("DocumentPackageDetails/{id:int}")]
        [Transaction(Web = true)]
        public ActionResult DocumentPackageDetail(int _=0)
        {
            return View("DocumentPackageDetails");
        }
    }
}