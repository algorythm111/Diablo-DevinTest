using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EM.UI.MVC.Helpers;

namespace EM.UI.MVC.Controllers
{
    [RoutePrefix("help")]
    public class HelpController : BaseController
    {
        [Route("")]
        [HttpGet]
        public ActionResult HelpHtml()
        {
            var token = HttpContext.GetBearerToken();
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Account");
            }
            
            return new RedirectResult("~/help/default.htm");
        }
    }
}