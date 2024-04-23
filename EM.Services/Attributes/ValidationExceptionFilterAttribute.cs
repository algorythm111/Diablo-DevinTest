using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation;
using FluentValidation.Results;

namespace EM.Services.Attributes
{
    /// <summary>
    /// An exception filter that is executed when a controller method throws a <see cref="ValidationException"/>
    /// exception and converts it into HTTP status code 400 with a <see cref="ISaveResult"/> object in the response. 
    /// </summary>
    /// <remarks>
    /// <see href="https://learn.microsoft.com/en-us/aspnet/web-api/overview/error-handling/exception-handling#exception-filters">Read more.</see>
    /// </remarks>
    public class ValidationExceptionFilterAttribute : ExceptionFilterAttribute
    {
        /// <inheritdoc/>
        public override void OnException(HttpActionExecutedContext context)
        {
            if (context.Exception is ValidationException e)
            {
                var errorResult = new ValidationResult(e.Errors).ToSaveResult();
                context.Response = context.Request.CreateResponse(HttpStatusCode.BadRequest, errorResult);
                base.OnException(context);
            }
        }
    }
}