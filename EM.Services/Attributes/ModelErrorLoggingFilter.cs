using System;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Datadog.Trace.Annotations;

namespace EM.Services.Attributes
{
    /// <summary>
    /// This filter logs all errors that occur during deserialization and model validation.
    /// No handling is done here. Whether the model is valid or not, it will be passed further down the filter chain unchanged.
    /// </summary>
    public class ModelErrorLoggingFilter : ActionFilterAttribute
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<ModelErrorLoggingFilter>();

        /// <summary>
        /// The event gets called after building the DTO objects but before passing them to the controller action.
        /// </summary>
        [Trace]
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            try
            {
                if (!actionContext.ModelState.IsValid)
                {
                    var actionName = actionContext.ActionDescriptor.ActionName;
                    var modelStateErrors = actionContext.ModelState.Values.SelectMany(x => x.Errors).ToList();

                    var exceptions = modelStateErrors.Where(x => x.Exception != null).Select(x => x.Exception).ToList();
                    if (exceptions.Any())
                    {
                        if (exceptions.Count() == 1)
                            log.Error(exceptions.FirstOrDefault(), "Model error in WebAPI action: {ActionName}", actionName);
                        else
                            log.Error(new AggregateException(exceptions), "Model errors in WebAPI action: {ActionName}", actionName);
                    }

                    var validationMessages = modelStateErrors.Where(e => e.Exception == null).Select(e => e.ErrorMessage).ToList();
                    if (validationMessages.Any())
                    {
                        log.Warning("Model validation error(s) in WebAPI action: {ActionName}. Errors: {ValidationMessages}",
                            actionName, string.Join("; ", validationMessages));
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex, "Failed to log a model error");
            }
        }
    }
}
