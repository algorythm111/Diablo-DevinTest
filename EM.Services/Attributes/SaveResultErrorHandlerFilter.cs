using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using EM.BusinessLogic.Interfaces.Results;
using Datadog.Trace.Annotations;


namespace EM.Services.Attributes
{
    /// <summary>
    /// Sets the HTTP status code to BadRequest (400) for unsuccessful <see cref="ISaveResult"/> responses.
    /// </summary>
    public class SaveResultErrorHandlerFilter : ActionFilterAttribute
    {
        private static readonly Serilog.ILogger Logger = Serilog.Log.ForContext<SaveResultErrorHandlerFilter>();

        [Trace]
        public override async Task OnActionExecutedAsync(HttpActionExecutedContext context, CancellationToken cancellationToken)
        {
            try
            {
                if (context.Response?.Content is ObjectContent<ISaveResult> content)
                {
                    if (content.Value is ISaveResult saveResult && !saveResult.Successful)
                    {
                        if (context.Response.IsSuccessStatusCode)
                        {
                            context.Response.StatusCode = HttpStatusCode.BadRequest;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Exception in SaveResultErrorHandlerFilter: {Message}", ex.Message);
            }

            await base.OnActionExecutedAsync(context, cancellationToken);
        }
    }
}