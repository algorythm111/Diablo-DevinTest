using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("ESPPProviders")]
    public class ESPPProvidersController : Controller
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }
    }
}