using Serilog;
using System.Linq;
using System.Web.Helpers;
using System.Web.Http;
using System.Web.Http.Controllers;


namespace EM.Services.Security
{
    /// <inheritdoc />
    public sealed class ValidateAntiForgeryTokenAttribute: AuthorizeAttribute
    {
        private static readonly ILogger Log = Serilog.Log.ForContext<ValidateAntiForgeryTokenAttribute>();
        /// <inheritdoc/>
        protected override bool IsAuthorized(HttpActionContext context)
        {
            return true;
            Log.Verbose("Validating Anti Forgery Token");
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
                            Log.Information("Invalid Anti Forgery Token");
                            return false;
                        }
                    }
                }
                else
                {
                    Log.Information("Missing Anti Forgery Token");
                    return false;
                }
                AntiForgery.Validate(cookieToken, formToken);
                Log.Information("Anti Forgery Token Validated");

            }
            return true;
        }
    }
}