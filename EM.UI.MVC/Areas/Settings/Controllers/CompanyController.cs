using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("Company")]
    public class CompanyController : BaseController
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }

        [Route("CompanyContactDetails")]
        [Transaction(Web = true)]
        public ActionResult CompanyContactDetail()
        {
            return View("CompanyContactDetails");
        }

        [Route("CompanyContactDetails/{id:int}")]
        [Transaction(Web = true)]
        public ActionResult CompanyContactDetail(int id = 0)
        {
            return View("CompanyContactDetails");
        }
    }
}