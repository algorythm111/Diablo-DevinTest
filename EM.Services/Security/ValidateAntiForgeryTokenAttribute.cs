using System.Linq;
using System.Web.Helpers;
using System.Web.Http;
using System.Web.Http.Controllers;


namespace EM.Services.Security
{
    /// <inheritdoc />
    public sealed class ValidateAntiForgeryTokenAttribute: AuthorizeAttribute
    {
        /// <inheritdoc/>
        protected override bool IsAuthorized(HttpActionContext context)
        { 
            var headers = context.Request.Headers;
            if (!headers.Contains("Authorization"))
            { 
                var cookieToken = "";
                var formToken = "";

                if (context.Request.Headers.TryGetValues("csrf-token", out var tokenHeaders))
                {
                    var tokensList = tokenHeaders.ToList();
                    if (tokensList.Any())
                    {
                        var tokens = tokensList.First().Split(':');
                        if (tokens.Length == 2)
                        {
                            cookieToken = tokens[0].Trim();
                            formToken = tokens[1].Trim();
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    return false;
                }
                AntiForgery.Validate(cookieToken, formToken);
            }
            return true;
        }
    }
}