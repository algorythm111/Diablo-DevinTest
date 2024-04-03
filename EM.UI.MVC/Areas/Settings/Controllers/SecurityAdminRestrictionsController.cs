using EM.UI.MVC.Controllers;
using System.Web.Mvc;
using NewRelic.Api.Agent;


namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("Restrictions")]
    public class SecurityAdminRestrictionsController : BaseController
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }
    }
}