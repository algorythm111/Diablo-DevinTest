using System.Web.Mvc;
using EM.UI.MVC.Controllers;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("EsppEnrollments")]
    public class ESPPEnrollmentsController : BaseController
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View("Index");
        }
    }
}