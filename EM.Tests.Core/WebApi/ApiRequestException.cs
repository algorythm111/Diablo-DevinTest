using System;
using System.Web;

namespace EM.Tests.Core.WebApi
{
    public class ApiRequestException : Exception
    {
        public string ErrorContent { get; }
        public string Path { get; }
        public int? StatusCode { get; }

        public override string Message
        {
            get
            {
                var message = "API request";
                if (!string.IsNullOrEmpty(Path))
                    message += " to " + Path;
                message += " returned";
                if (StatusCode != null)
                    message += $" Error {StatusCode} ({HttpWorkerRequest.GetStatusDescription(StatusCode.Value)})";
                else
                    message += " an error";
                if (!string.IsNullOrEmpty(ErrorContent))
                    message += ": " + ErrorContent;
                return message;
            }
        }

        public ApiRequestException(string errorContent, string path = null, int? statusCode = null)
        {
            ErrorContent = errorContent;
            Path = path;
            StatusCode = statusCode;
        }
    }
}
