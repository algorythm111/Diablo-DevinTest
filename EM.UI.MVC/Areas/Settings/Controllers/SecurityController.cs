using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("Securities")]
    public class SecuritiesController : BaseController
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }

        [Route("Detail/{securityId:int}")]
        [Transaction(Web = true)]
        public ActionResult SecurityDetail(int securityId)
        {
            return View("SecurityDetail");
        }

        [Route("Detail")]
        [Transaction(Web = true)]
        public ActionResult NewPlan()
        {
            return View("SecurityDetail");
        }
    }
}