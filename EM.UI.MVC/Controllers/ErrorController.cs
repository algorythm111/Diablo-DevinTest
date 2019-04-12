using System;
using System.Web.Mvc;
using EM.UI.MVC.Exceptions;
using EM.UI.MVC.Models;

namespace EM.UI.MVC.Controllers
{
    public class ErrorController : Controller
    {
        public ActionResult HandleError()
        {
            throw new NotImplementedException();
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult Unauthorized()
        {
            return View("Unauthorized");
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult SessionTimeout()
        {
            return View("SessionTimeout");
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult UnexpectedError(ExceptionDetail ex)
        {
            var model = new UnexpectedErrorViewModel();
            model.DebugEnabled = false;

            try
            {
                model.Action = ex.Action;
                model.Controller = ex.Controller;
                if (ex.Exception != null)
                {
                    model.Message = ex.Exception.Message;
                    model.StackTrace = ex.Exception.StackTrace ?? "";
                }

                model.DebugEnabled = true;

                return View("UnexpectedError", model);
            }
            catch
            {
                return View("UnexpectedError", model);
            }

        }

    }
}