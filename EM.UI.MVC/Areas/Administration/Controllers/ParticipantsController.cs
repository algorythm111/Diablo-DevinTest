using System.Web.Mvc;
using EM.UI.MVC.Controllers;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("Participants")]
    public class ParticipantsController : BaseController
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }


        [Route("Detail/{equityHolderId:int}")]
        public ActionResult SecurityDetail(int equityHolderId)
        {
            return View("ParticipantDetail");
        }

        [Route("Detail")]
        public ActionResult NewPlan()
        {
            return View("ParticipantDetail");
        }
    }
}