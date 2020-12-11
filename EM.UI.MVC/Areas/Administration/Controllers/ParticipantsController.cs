using System.Web.Mvc;
using EM.UI.MVC.Controllers;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("Participants")]
    public class ParticipantsController : BaseController
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }


        [Route("Detail/{equityHolderId:int}")]
        [Transaction(Web = true)]
        public ActionResult SecurityDetail(int equityHolderId)
        {
            return View("ParticipantDetail");
        }

        [Route("Detail")]
        [Transaction(Web = true)]
        public ActionResult NewPlan()
        {
            return View("ParticipantDetail");
        }
    }
}