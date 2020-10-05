using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Mvc;
using EM.DTO.Users;
using EM.UI.MVC.Attributes;
using EM.UI.MVC.Enums;
using EM.UI.MVC.Exceptions;
using EM.UI.MVC.Helpers;
using EM.UI.MVC.Models.Login;
using EM.UI.MVC.Models.Session;
using EM.Utilities.Extensions;
using Microsoft.Owin.Security.Provider;
using Newtonsoft.Json;
namespace EM.UI.MVC.Controllers
{
    public class DocumentResultController : BaseController
    {
        // For Document Management Feature, there are external signers who don't have a login with EM. They need to see feedback after 
        // they finished signing. Depending on whether they have  an active session we are redirecting to a different action which is 
        // authorized. Same applies to DocumentDecline, DocumentLater, DocumentError actions below. 
        [AllowAnonymous]
        [HttpGet]
        public ActionResult DocumentSuccess()
        {
            return Redirect("DocumentSuccessWithSession", "DocumentSuccess");
        }

        [HttpGet]
        public ActionResult DocumentSuccessWithSession()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View("DocumentSuccessWithSession");
        }


        [AllowAnonymous]
        [HttpGet]
        public ActionResult DocumentDecline()
        {
            return Redirect("DocumentDeclineWithSession", "DocumentDecline");
        }

        [HttpGet]
        public ActionResult DocumentDeclineWithSession()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View("DocumentDeclineWithSession");
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult DocumentLater()
        {
            return Redirect("DocumentLaterWithSession", "DocumentLater");
        }

        [HttpGet]
        public ActionResult DocumentLaterWithSession()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View("DocumentLaterWithSession");
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult DocumentError()
        {
            return Redirect("DocumentErrorWithSession", "DocumentError");
        }

        [HttpGet]
        public ActionResult DocumentErrorWithSession()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View("DocumentErrorWithSession");
        }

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