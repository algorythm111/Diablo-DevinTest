using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("Participants")]
    public class ParticipantsController : BaseController
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }


        [Route("Detail/{equityHolderId:int}")]
        [Trace]
        public ActionResult SecurityDetail(int equityHolderId)
        {
            return View("ParticipantDetail");
        }

        [Route("Detail")]
        [Trace]
        public ActionResult NewPlan()
        {
            return View("ParticipantDetail");
        }
    }
}