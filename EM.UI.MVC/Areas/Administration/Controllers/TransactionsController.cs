using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("Transactions")]
    public class TransactionsController : Controller
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }

        [Route("SeedCapital")]
        [Transaction(Web = true)]
        public ActionResult SeedCapitalIndex()
        {
            return View();
        }

        [Route("Detail/{exerciseId:int}")]
        [Transaction(Web = true)]
        public ActionResult SecurityDetail(int exerciseId)
        {
            return View("TransactionDetail");
        }
    }
}