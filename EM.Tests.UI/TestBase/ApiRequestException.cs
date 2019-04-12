using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace EM.Tests.UI.TestBase
{
    public class ApiRequestException : Exception
    {
        public string ErrorContent { get; }
        public string Path { get; }
        public int? StatusCode { get; }
        public override string Message { get; }

        public ApiRequestException(string errorContent, string path = null, int? statusCode = null)
        {
            ErrorContent = errorContent;
            Path = path;
            StatusCode = statusCode;

            Message = "API request";
            if (!string.IsNullOrEmpty(path))
                Message += " to " + path;
            Message += $" returned";
            if (statusCode != null)
                Message += $" Error {statusCode} ({HttpWorkerRequest.GetStatusDescription(statusCode.Value)})";
            else
                Message += " an error";
            if (!string.IsNullOrEmpty(errorContent))
                Message += ": " + errorContent;
        }
    }
}
