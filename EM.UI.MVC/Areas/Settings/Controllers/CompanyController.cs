using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("Company")]
    public class CompanyController : BaseController
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }

        [Route("CompanyContactDetails")]
        [Trace]
        public ActionResult CompanyContactDetail()
        {
            return View("CompanyContactDetails");
        }

        [Route("CompanyContactDetails/{id:int}")]
        [Trace]
        public ActionResult CompanyContactDetail(int id = 0)
        {
            return View("CompanyContactDetails");
        }
    }
}