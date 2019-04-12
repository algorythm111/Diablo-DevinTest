using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Settings.Controllers
{
    [RouteArea("Settings")]
    [RoutePrefix("EsppLookups")]
    public class ESPPLookupsController : Controller
    {
        // GET: Settings/ESPPParticipantPortal
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }

        [Route("Detail/{lookupId:int}")]
        public ActionResult LookupDetail(int lookupId)
        {
            return View("LookupDetail");
        }

        [Route("Detail")]
        public ActionResult NewLookup()
        {
            return View("LookupDetail");
        }
    }
}