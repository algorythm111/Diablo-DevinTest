using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RoutePrefix("ESPPOfferingPeriods")]
    [RouteArea("Administration")]
    public class ESPPOfferingPeriodsController : Controller
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }

        [Route("Detail/{id:int}")]
        public ActionResult OfferingPeriodsDetail()
        {
            return View();
        }
    }
}