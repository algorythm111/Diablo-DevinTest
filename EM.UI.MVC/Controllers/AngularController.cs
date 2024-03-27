using System.Web.Mvc;
using Serilog;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Controllers
{
    public class AngularController : BaseController
    {
        public AngularController()
            : base(Log.Logger.ForContext<AngularController>())
        { }

        [HttpGet]
        [AllowAnonymous]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            return View();
        }
    }
}