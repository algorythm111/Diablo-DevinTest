using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("EsppSalaries")]
    public class ESPPSalariesController : Controller
    {
        // GET: Settings/ESPPSalaries
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }
        [Route("Detail/{payrollDataId:int}")]
        [Trace]
        public ActionResult SalaryDetail(int payrollDataId)
        {
            return View("SalaryDetail");
        }

        [Route("Detail")]
        [Trace]
        public ActionResult NewSalary()
        {
            return View("SalaryDetail");
        }
    }
}