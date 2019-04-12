using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("EsppSalaries")]
    public class ESPPSalariesController : Controller
    {
        // GET: Settings/ESPPSalaries
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }
        [Route("Detail/{payrollDataId:int}")]
        public ActionResult SalaryDetail(int payrollDataId)
        {
            return View("SalaryDetail");
        }

        [Route("Detail")]
        public ActionResult NewSalary()
        {
            return View("SalaryDetail");
        }
    }
}