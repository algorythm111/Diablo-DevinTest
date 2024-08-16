using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using EM.BusinessLogic.Interfaces.Results;
using NewRelic.Api.Agent;


namespace EM.Services.Attributes
{
    /// <summary>
    /// Sets the HTTP status code to BadRequest (400) for unsuccessful <see cref="ISaveResult"/> responses.
    /// </summary>
    public class SaveResultErrorHandlerFilter : ActionFilterAttribute
    {
        [Transaction]
        public override Task OnActionExecutedAsync(HttpActionExecutedContext context, CancellationToken cancellationToken)
        {
            if (context.Response.Content is ObjectContent<ISaveResult> content)
            {
                if (content.Value is ISaveResult saveResult && !saveResult.Successful)
                {
                    if (context.Response.IsSuccessStatusCode)
                    {
                        context.Response.StatusCode = HttpStatusCode.BadRequest;
                    }
                }
            }

            return base.OnActionExecutedAsync(context, cancellationToken);
        }
    }
}