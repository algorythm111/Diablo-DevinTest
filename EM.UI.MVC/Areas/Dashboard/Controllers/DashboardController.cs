using System.Collections.Generic;
using System.Web.Mvc;
using EM.UI.MVC.Helpers;
using EM.UI.MVC.Models.Common;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.UI.MVC.Areas.Dashboard.Controllers
{
    [RouteArea("Dashboard")]
    [RoutePrefix("")]
    public class DashboardController : Controller
    {
        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
            var request = new List<KeyValuePair<string, string>>
            {
                    new KeyValuePair<string, string>("Url", HttpContext.Request.Url.ToString()),
                    new KeyValuePair<string, string>("UserAgent", HttpContext.Request.UserAgent),
                    new KeyValuePair<string, string>("ReportCode", null)
                };
            var log = api.PostDataAsync<SaveResult>("account/log", postValues: request).ConfigureAwait(false);
            return View();
        }
    }
}