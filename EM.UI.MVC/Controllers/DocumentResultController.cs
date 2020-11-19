using NewRelic.Api.Agent;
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
        [Transaction(Web = true)]
        public ActionResult DocumentSuccess()
        {
            return Redirect("DocumentSuccessWithSession", "DocumentSuccess");
        }

        [HttpGet]
        [Transaction(Web = true)]
        public ActionResult DocumentSuccessWithSession()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View("DocumentSuccessWithSession");
        }


        [AllowAnonymous]
        [HttpGet]
        [Transaction(Web = true)]
        public ActionResult DocumentDecline()
        {
            return Redirect("DocumentDeclineWithSession", "DocumentDecline");
        }

        [HttpGet]
        [Transaction(Web = true)]
        public ActionResult DocumentDeclineWithSession()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View("DocumentDeclineWithSession");
        }

        [AllowAnonymous]
        [HttpGet]
        [Transaction(Web = true)]
        public ActionResult DocumentLater()
        {
            return Redirect("DocumentLaterWithSession", "DocumentLater");
        }

        [HttpGet]
        [Transaction(Web = true)]
        public ActionResult DocumentLaterWithSession()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View("DocumentLaterWithSession");
        }

        [AllowAnonymous]
        [HttpGet]
        [Transaction(Web = true)]
        public ActionResult DocumentError()
        {
            return Redirect("DocumentErrorWithSession", "DocumentError");
        }

        [HttpGet]
        [Transaction(Web = true)]
        public ActionResult DocumentErrorWithSession()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View("DocumentErrorWithSession");
        }

        [Trace]
        private ActionResult Redirect(string redirectAction, string redirectView)
        {
            if (UserSession.UserId != 0)
            {
                return RedirectToAction(redirectAction);
            }
            else
            {
                return View(redirectView);
            }
        }
    }
}