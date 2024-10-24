using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("Accounting")]
    public class AccountingController : BaseController
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }
    }
}