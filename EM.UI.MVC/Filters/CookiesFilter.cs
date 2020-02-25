using log4net;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace EM.UI.MVC.Filters
{
    public class CookiesFilter : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var ctx = filterContext.HttpContext;
            var requestHost = ctx.Request.Headers.Get("Host");

            var pattern = "\\.certent.com$|\\.tdameritrade.com$";
            var regExp = new Regex(pattern);
            if (!string.IsNullOrEmpty(requestHost) && regExp.IsMatch(requestHost))
            {
                foreach (var key in ctx.Response.Cookies.AllKeys)
                {
                    var cookie = ctx.Response.Cookies[key];
                    cookie.Domain = "certent.com";
                }
            }


            base.OnActionExecuted(filterContext);
        }
    }
}