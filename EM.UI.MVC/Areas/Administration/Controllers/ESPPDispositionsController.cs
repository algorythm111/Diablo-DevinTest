using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("EsppDispositions")]
    public class ESPPDispositionsController : BaseController
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View("Index");
        }

        [Route("Detail/{dispositionId:int}")]
        [Transaction(Web = true)]
        public ActionResult DispositionDetail(int dispositionId)
        {
            return View("DispositionDetail");
        }

        [Route("Detail")]
        [Transaction(Web = true)]
        public ActionResult NewDisposition()
        {
            return View("DispositionDetail");
        }
    }
}