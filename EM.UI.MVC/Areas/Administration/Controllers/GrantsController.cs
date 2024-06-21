using System.Web.Mvc;
using EM.UI.MVC.Areas.Administration.Models;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("Grants")]
    public class GrantsController : Controller
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }

        [Route("Detail/{awardType}/{awardId:int}")]
        [Transaction(Web = true)]
        public ActionResult AwardDetail(string awardType, int awardId)
        {
            var model = new GrantDetailViewModel();
            model.AwardType = awardType;
            return View("~/Areas/Administration/Views/Grants/Detail.cshtml", model);
        }

        [Route("Detail")]
        [Transaction(Web = true)]
        public ActionResult NewAward()
        {
            return View("NewGrant");
        }

        [Route("ViewProcessEvents")]
        [Transaction(Web = true)]
        public ActionResult ViewProcessEvents()
        {
            return View("ViewProcessEvents");
        }

        [Route("TransferDetail")]
        [Transaction(Web = true)]
        public ActionResult TransferDetail()
        {
            return View("TransferDetail");
        }
    }
}