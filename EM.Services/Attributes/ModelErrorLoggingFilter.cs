using System;
using System.Linq;
using System.Reflection;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using log4net;
using NewRelic.Api.Agent;

namespace EM.Services.Attributes
{
    /// <summary>
    /// This filter logs all errors that occur during deserialization and model validation.
    /// No handling is done here. Whether the model is valid or not, it will be passed further down the filter chain unchanged.
    /// </summary>
    public class ModelErrorLoggingFilter : ActionFilterAttribute
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The event gets called after building the DTO objects but before passing them to the controller action.
        /// </summary>
        [Transaction]
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            try
            {
                if (!actionContext.ModelState.IsValid)
                {
                    var actionName = actionContext.ActionDescriptor.ActionName;
                    var exceptions = actionContext.ModelState.Values
                        .SelectMany(x => x.Errors)
                        .Select(x => x.Exception)
                        .ToArray();

                    if (exceptions.Any())
                    {
                        if (exceptions.Count() == 1)
                            log.Error("Model error in WebAPI action: " + actionName, exceptions.FirstOrDefault());
                        else
                            log.Error("Model errors in WebAPI action: " + actionName,
                                new AggregateException(exceptions));
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Failed to log a model error", ex);
            }
        }
    }
}
