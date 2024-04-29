using System.Web.Mvc;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Areas.Edit.Controllers
{
    [RouteArea("Edit")]
    [RoutePrefix("Document")]
    public class DocumentController : Controller
    {
        [Route("")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }
    }
}