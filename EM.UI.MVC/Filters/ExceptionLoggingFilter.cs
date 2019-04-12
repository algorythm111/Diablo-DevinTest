using System.Net;
using System.Reflection;
using System.Web.Mvc;
using System.Web.Routing;
using EM.UI.MVC.Exceptions;
using EM.UI.MVC.Helpers;
using EM.UI.MVC.Models;
using EM.Utilities.Extensions;
using log4net;

namespace EM.UI.MVC.Filters
{
    /// <summary>
    /// Used to write a log for any unhandled exceptions that are missed in global.asax
    /// This is not intended to handle the exception, just log it. 
    /// This also differs from the WebAPI version as the base class is different to play ball with MVC.
    /// </summary>
    public class ExceptionLoggingFilter : HandleErrorAttribute
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        public override void OnException(ExceptionContext filterContext)
        {
            var expired = IsSessionExpired(filterContext);
            if (expired)
            {
                var failsafeRedirect = new RouteValueDictionary();
                failsafeRedirect.Add("controller", "Account");
                failsafeRedirect.Add("action", "SessionTimeout");
                failsafeRedirect.Add("area", "");
                filterContext.ExceptionHandled = true;
                filterContext.Result = new RedirectToRouteResult(failsafeRedirect);
            }
            else
            {
                if (filterContext.ExceptionHandled) return;

                log.Error("Unhandled exception: " + filterContext.Exception);

                // ignore cancellation errors as these fire when a browser moves on without waiting for a response
                if (filterContext.Exception.Message != "The operation was canceled.")
                {
                    var exceptionDetail = new ExceptionDetail();
                    exceptionDetail.Action = filterContext.RouteData.Values["action"].ToString();
                    exceptionDetail.Controller = filterContext.RouteData.Values["controller"].ToString();
                    exceptionDetail.Exception = filterContext.Exception;

                    log.Error(
                        "Unhandled MVC exception. Action = " + exceptionDetail.Action + ", Controller = " +
                        exceptionDetail.Controller, filterContext.Exception);
                    filterContext.ExceptionHandled = true;

                    var model = new UnexpectedErrorViewModel();
                    model.DebugEnabled = false;
                    try
                    {
                        model.Action = exceptionDetail.Action;
                        model.Controller = exceptionDetail.Controller;
                        model.Message = exceptionDetail.Exception.Message;
                        model.StackTrace = exceptionDetail.Exception.StackTrace;

#if DEBUG
                        model.DebugEnabled = true;
#endif

                        var viewData = new ViewDataDictionary(model);
                        ViewResultBase viewResult = new ViewResult();
                        viewResult.ViewName = "UnexpectedError";
                        viewResult.ViewData = viewData;
                        filterContext.RouteData.Values["controller"] = "Error";
                        filterContext.RouteData.Values["area"] = "";
                        filterContext.Result = viewResult;
                    }
                    catch
                    {
                        var failsafeRedirect = new RouteValueDictionary();
                        failsafeRedirect.Add("controller", "Error");
                        failsafeRedirect.Add("action", "UnexpectedError");
                        failsafeRedirect.Add("area", "");
                        filterContext.Result = new RedirectToRouteResult(failsafeRedirect);
                    }
                }
            }
            base.OnException(filterContext);
        }

        private bool IsSessionExpired(ExceptionContext filterContext)
        {
            try
            {
                HttpStatusCode code;
                var api = new API(filterContext.HttpContext.GetAPIPath(), filterContext.HttpContext.GetBearerToken());
                var expired = api.GetData<bool>("account/sessionexpiry", null, out code);
                if (code != HttpStatusCode.OK) return true;
                return expired;
            }
            catch
            {
                return true;
            }

        }
    }
}