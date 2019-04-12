using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("EsppVolatilityRate")]
    public class ESPPVolatilityRateController : Controller
    {
        // GET: Settings/ESPPVolatilityRate
        [Route("Index")]
        public ActionResult Index()
        {
            return View("Index");
        }

        [Route("Detail/{volatilityRateId:int}")]
        public ActionResult VolatilityRateDetail(int volatilityRateId)
        {
            return View("VolatilityRateDetail");
        }

        [Route("Detail")]
        public ActionResult NewVolatilityRate()
        {
            return View("VolatilityRateDetail");
        }

    }
}