using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EM.UI.MVC.Controllers;

namespace EM.UI.MVC.Areas.DeveloperOperations.Controllers
{
    [RouteArea("DeveloperOperations")]
    [RoutePrefix("TFSDashboard")]
    public class TFSDashboardController : BaseController
    {
        // GET: DeveloperOperations/TFSDashboard
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }
    }
}