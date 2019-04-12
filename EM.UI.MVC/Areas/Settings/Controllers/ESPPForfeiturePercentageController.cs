using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("EsppForfeiturePercentage")]
    public class ESPPForfeiturePercentageController : Controller
    {
        // GET: Settings/ESPPForfeiturePercentage
        [Route("Index")]
        public ActionResult Index()
        {
            return View("Index");
        }

        [Route("Detail/{forfeitureExpPctId:int}")]
        public ActionResult ForfeitureDetail(int forfeitureExpPctId)
        {
            return View("ForfeitureDetail");
        }

        [Route("Detail")]
        public ActionResult NewForfeiture()
        {
            return View("ForfeitureDetail");
        }
    }
}