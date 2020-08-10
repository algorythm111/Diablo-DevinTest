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
using log4net;
using Newtonsoft.Json;
namespace EM.UI.MVC.Controllers
{
    public class DocumentResultController : BaseController
    {

        [HttpGet]
        public ActionResult DocumentSuccess()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View("DocumentSuccess");
        }

        [HttpGet]
        public ActionResult DocumentDecline()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View("DocumentDecline");
        }

        [HttpGet]
        public ActionResult DocumentLater()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View("DocumentLater");
        }

        [HttpGet]
        public ActionResult DocumentError()
        {
            ViewBag.Url = HttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            return View("DocumentError");
        }
    }
}