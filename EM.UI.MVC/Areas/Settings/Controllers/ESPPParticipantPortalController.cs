using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("EsppParticipantPortal")]
    public class ESPPParticipantPortalController : Controller
    {
        // GET: Settings/ESPPParticipantPortal
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }
    }
}