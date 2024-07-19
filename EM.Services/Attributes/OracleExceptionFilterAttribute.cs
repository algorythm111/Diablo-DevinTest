using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Results;
using Oracle.ManagedDataAccess.Client;

namespace EM.Services.Attributes
{
    /// <summary>
    /// An exception filter that is executed when a controller method throws a user-defined
    /// exception and converts it into HTTP status code 400 with a <see cref="ISaveResult"/> object in the response. 
    /// </summary>
    /// <remarks>
    /// <see href="https://learn.microsoft.com/en-us/aspnet/web-api/overview/error-handling/exception-handling#exception-filters">Read more.</see><br/>
    /// <see href="https://docs.oracle.com/cd/E11882_01/appdev.112/e25519/errors.htm#LNPLS99960">RAISE_APPLICATION_ERROR Procedure.</see>
    /// </remarks>
    public class OracleExceptionFilterAttribute : ExceptionFilterAttribute
    {
        /// <inheritdoc/>
        public override void OnException(HttpActionExecutedContext context)
        {
            // A Number in the range -20000..-20999 is user-defined error code
            if (context.Exception is OracleException e && 20000 <= e.Number && e.Number <= 20999)
            {
                var exceptionString = "ORA-" + e.Number.ToString() + ": ";
                var errorMessage = e.Message.Split('\n')[0]?.Replace(exceptionString, "");
                context.Response = context.Request.CreateResponse(HttpStatusCode.BadRequest, ResultErrorFactory.GetErrorResult(errorMessage));
                base.OnException(context);
            }
        }
    }
}