using Datadog.Trace.Annotations;
using System.Web.Mvc;

namespace EM.UI.MVC.Filters
{
    public class ValidateModelFilter : ActionFilterAttribute
    {
        [Trace]
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

        }

        [Trace]
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            base.OnActionExecuted(filterContext);
        }
    }
}