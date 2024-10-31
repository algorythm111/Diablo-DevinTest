using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Reflection;
using Certent.EM.Logging;
using Datadog.Trace.Annotations;
using Newtonsoft.Json;
using Serilog;

namespace EM.UI.MVC.Exceptions
{
    public class TokenRequestExceptionFactory
    {
        [Trace]
        public static TokenRequestException GetException(HttpResponseMessage response, ILogger logger)
        {
            logger = logger.ForContext<TokenRequestExceptionFactory>();

            string msg = "Issue processing your request, please try again later.  If this error continues, please contact your system administrator";
            var result = response.Content.ReadAsStringAsync().Result;
            using (logger.CreateContext(cb => cb.WithResponse(result, "string")))
            {
                logger.Error("Token exception: {result}", result);
            }

            // check for PasswordMustChange
            string errorReason = "";
            try
            {
                var returnValues = JsonConvert.DeserializeObject<Dictionary<string, string>>(response.Content.ReadAsStringAsync().Result);
                errorReason = returnValues["error"] ?? "";
            }
            catch (Exception ex)
            {
                logger.Error(ex, "No reason supplied with token exception");
            }
            if (errorReason == "PasswordMustChange")
            {
                msg = "Password must be changed.";
                var exception = new TokenRequestException(msg);
                exception.ExceptionType = TokenExceptionType.PasswordMustChange;
                return exception;
            }

            if (errorReason == "Failure")
            {
                msg = "Invalid username or password";
                var exception = new TokenRequestException(msg);
                exception.ExceptionType = TokenExceptionType.InvalidLogin;
                return exception;
            }

            if (errorReason == "TemporaryPasswordExpired")
            {
                msg = "Temporary password has expired.";
                var exception = new TokenRequestException(msg);
                exception.ExceptionType = TokenExceptionType.TemporaryPasswordExpired;
                return exception;
            }
            
            if (errorReason == "Disabled")
            {
                msg = "Account is disabled. Contact your administrator.";
                var exception = new TokenRequestException(msg);
                exception.ExceptionType = TokenExceptionType.TemporaryPasswordExpired;
                return exception;
            }

            if (errorReason == "CompanySuspended")
            {
                msg = "Your company is currently suspended. Please contact Certent Customer Support.";
                var exception = new TokenRequestException(msg);
                exception.ExceptionType = TokenExceptionType.InvalidLogin;
                return exception;
            }

            if (errorReason == "NoAccess")
            {
                msg = "Invalid user sesson.";
                var exception = new TokenRequestException(msg);
                exception.ExceptionType = TokenExceptionType.InvalidLogin;
                return exception;
            }

            if (errorReason == "MissingRole")
            {
                msg = "Unable to set participant settings.";
                var exception = new TokenRequestException(msg);
                exception.ExceptionType = TokenExceptionType.InvalidLogin;
                return exception;
            }

            var defaultException = new TokenRequestException(msg);
            defaultException.ExceptionType = TokenExceptionType.InvalidLogin;
            return defaultException;

        }
    }
}