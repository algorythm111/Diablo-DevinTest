using System.Web.Mvc;
using EM.UI.MVC.Areas.Administration.Models;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("Grants")]
    public class GrantsController : Controller
    {
        [Route("Index")]
        [Trace]
        public ActionResult Index()
        {
            return View();
        }

        [Route("Detail/{awardType}/{awardId:int}")]
        [Trace]
        public ActionResult AwardDetail(string awardType, int awardId)
        {
            var model = new GrantDetailViewModel();
            model.AwardType = awardType;
            return View("~/Areas/Administration/Views/Grants/Detail.cshtml", model);
        }

        [Route("Detail")]
        [Trace]
        public ActionResult NewAward()
        {
            return View("NewGrant");
        }

        [Route("ViewProcessEvents")]
        [Trace]
        public ActionResult ViewProcessEvents()
        {
            return View("ViewProcessEvents");
        }

        [Route("TransferDetail")]
        [Trace]
        public ActionResult TransferDetail()
        {
            return View("TransferDetail");
        }
    }
}