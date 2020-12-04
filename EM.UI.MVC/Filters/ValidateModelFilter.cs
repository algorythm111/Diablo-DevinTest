using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Filters
{
    public class ValidateModelFilter : ActionFilterAttribute
    {
        [Transaction]
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

        }

        [Transaction]
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            base.OnActionExecuted(filterContext);
        }
    }
}