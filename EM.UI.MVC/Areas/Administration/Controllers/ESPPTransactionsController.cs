using System.Web.Mvc;
using EM.UI.MVC.Controllers;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("EsppTransactions")]
    public class ESPPTransactionsController : BaseController
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View("Index");
        }
    }
}