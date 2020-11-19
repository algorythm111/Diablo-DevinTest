using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("EsppSalaries")]
    public class ESPPSalariesController : Controller
    {
        // GET: Settings/ESPPSalaries
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }
        [Route("Detail/{payrollDataId:int}")]
        [Transaction(Web = true)]
        public ActionResult SalaryDetail(int payrollDataId)
        {
            return View("SalaryDetail");
        }

        [Route("Detail")]
        [Transaction(Web = true)]
        public ActionResult NewSalary()
        {
            return View("SalaryDetail");
        }
    }
}