using System.Web.Mvc;
using EM.UI.MVC.Controllers;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("EsppDispositions")]
    public class ESPPDispositionsController : BaseController
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View("Index");
        }

        [Route("Detail/{dispositionId:int}")]
        public ActionResult DispositionDetail(int dispositionId)
        {
            return View("DispositionDetail");
        }

        [Route("Detail")]
        public ActionResult NewDisposition()
        {
            return View("DispositionDetail");
        }
    }
}