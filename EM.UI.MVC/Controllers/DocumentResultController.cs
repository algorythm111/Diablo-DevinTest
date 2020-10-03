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
using Newtonsoft.Json;
namespace EM.UI.MVC.Controllers
{
    public class DocumentResultController : BaseController
    {
        [AllowAnonymous]
        [HttpGet]
        public ActionResult DocumentSuccess()
        {
            if(UserSession.UserId != 0)
            {        
                return RedirectToAction("DocumentSuccessWithSession");
            }
            else
            {
                return View("DocumentSuccess");
            }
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
            if (UserSession.UserId !=0 )
            {
                return RedirectToAction("DocumentDeclineWithSession");
            }
            else
            {
                return View("DocumentDecline");
            }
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
            if (UserSession.UserId != 0)
            {
                return RedirectToAction("DocumentLaterWithSession");
            }
            else
            {
                return View("DocumentLater");
            }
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
            if (UserSession.UserId != 0)
            {
                return RedirectToAction("DocumentErrorWithSession");
            }
            else
            {
                return View("DocumentError");
            }
        }

        [HttpGet]
        public ActionResult DocumentErrorWithSession()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View("DocumentErrorWithSession");
        }
    }
}