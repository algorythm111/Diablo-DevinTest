using System.Web.Mvc;
using EM.UI.MVC.Areas.Administration.Models;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("Grants")]
    public class GrantsController : Controller
    {
        [Route("Index")]
        public ActionResult Index()
        {
            return View();
        }

        [Route("Detail/{awardType}/{awardId:int}")]
        public ActionResult AwardDetail(string awardType, int awardId)
        {
            var model = new GrantDetailViewModel();
            model.AwardType = awardType;
            return View("~/Areas/Administration/Views/Grants/Detail.cshtml", model);
        }

        [Route("Detail/{awardType}/{PerformanceAwardType}/{awardId:int}")]
        public ActionResult AwardDetail(string awardType, string PerformanceAwardType, int awardId)
        {
            var model = new GrantDetailViewModel();
            model.AwardType = awardType;
            model.PerformanceAwardType = PerformanceAwardType;
            return View("~/Areas/Administration/Views/Grants/Detail.cshtml", model);
        }

        [Route("Detail")]
        public ActionResult NewAward()
        {
            return View("NewGrant");
        }

        [Route("ViewProcessEvents")]
        public ActionResult ViewProcessEvents()
        {
            return View("ViewProcessEvents");
        }
    }
}