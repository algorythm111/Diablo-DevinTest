using System.Web.Mvc;
using EM.UI.MVC.Controllers;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("Company")]
    public class CompanyController : BaseController
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }

        [Route("CompanyContactDetails")]
        public ActionResult CompanyContactDetail()
        {
            return View("CompanyContactDetails");
        }
    }
}