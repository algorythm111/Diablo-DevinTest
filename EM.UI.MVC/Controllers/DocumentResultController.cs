using Datadog.Trace.Annotations;
using System;
using System.Web.Mvc;

namespace EM.UI.MVC.Controllers
{
    public class DocumentResultController : BaseController
    {
        // For Document Management Feature, there are external signers who don't have a login with EM. They need to see feedback after 
        // they finished signing. Depending on whether they have  an active session we are redirecting to a different action which is 
        // authorized. Same applies to DocumentDecline, DocumentLater, DocumentError actions below. 
        [AllowAnonymous]
        [HttpGet]
        [Trace]
        public ActionResult DocumentSuccess()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        [Trace]
        public ActionResult DocumentDecline()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        [Trace]
        public ActionResult DocumentLater()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        [Trace]
        public ActionResult DocumentError()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View();
        }
    }
}