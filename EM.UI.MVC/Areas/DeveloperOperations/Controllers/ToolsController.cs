using EM.UI.MVC.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.DeveloperOperations.Controllers
{
    [RouteArea("DeveloperOperations")]
    [RoutePrefix("Tools")]
    public class ToolsController : BaseController
    {
        // GET: DeveloperOperations/Tools
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }
    }
}