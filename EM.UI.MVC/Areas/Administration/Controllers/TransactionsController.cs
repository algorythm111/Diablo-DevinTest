using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("Transactions")]
    public class TransactionsController : Controller
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }

        [Route("SeedCapital")]
        [Trace]
        public ActionResult SeedCapitalIndex()
        {
            return View();
        }

        [Route("Detail/{exerciseId:int}")]
        [Trace]
        public ActionResult SecurityDetail(int exerciseId)
        {
            return View("TransactionDetail");
        }

        [Route("Transfer")]
        [Trace]
        public ActionResult TransferIndex()
        {
            return View();
        }

    }
}