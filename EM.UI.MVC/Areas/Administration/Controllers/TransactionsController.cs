using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("Transactions")]
    public class TransactionsController : Controller
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }

        [Route("SeedCapital")]
        public ActionResult SeedCapitalIndex()
        {
            return View();
        }

        [Route("Detail/{exerciseId:int}")]
        public ActionResult SecurityDetail(int exerciseId)
        {
            return View("TransactionDetail");
        }
    }
}