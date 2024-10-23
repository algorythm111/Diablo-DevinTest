using System;
using System.Web;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Helpers
{
    /// <summary>
    /// This authenticates request to static files inside the help system. 
    /// </summary>
    public class HelpSystemHandler : IHttpHandler
    {
        [Trace]
        public void ProcessRequest(HttpContext context)
        {
            var request = context.Request;
            var token = request.RequestContext.HttpContext.GetBearerToken();
            if (string.IsNullOrEmpty(token)
                && (request.Url.AbsolutePath.IndexOf("/help/", StringComparison.OrdinalIgnoreCase) >= 0
                 || request.Url.AbsolutePath.IndexOf("/help_espp/", StringComparison.OrdinalIgnoreCase) >= 0
                 || request.Url.AbsolutePath.IndexOf("/help_sec16/", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                context.Response.Redirect("/em/Account/Login");
            }
            if (!string.IsNullOrEmpty(token)
                && (request.Url.AbsolutePath.IndexOf("/help/Content/", StringComparison.OrdinalIgnoreCase) >= 0
                 || request.Url.AbsolutePath.IndexOf("/help_espp/Content/", StringComparison.OrdinalIgnoreCase) >= 0
                 || request.Url.AbsolutePath.IndexOf("/help_sec16/Content/", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                string fileName = "";
                if (request.Url.AbsoluteUri.Contains(".htm"))
                {
                    fileName = getFileName(".htm", request);
                }
                if (request.Url.AbsoluteUri.Contains(".pdf"))
                {
                    fileName = getFileName(".pdf", request);
                    context.Response.ContentType = "Application/pdf";
                }
                if (request.Url.AbsoluteUri.Contains(".docx"))
                {
                    fileName = getFileName(".docx", request);
                    context.Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                }
                context.Response.TransmitFile(HttpUtility.UrlDecode(context.Request.MapPath(fileName)));
                context.Response.End();

            }
        }

        [Trace]
        private string getFileName(string extension, HttpRequest request)
        {
            var start = request.Url.AbsoluteUri.IndexOf("/Content") + 9;
            var endIndex = request.Url.AbsoluteUri.IndexOf(extension);
            var fileName = request.Url.AbsoluteUri.Substring(start, endIndex - start + extension.Length);
            return fileName;
        }

        public bool IsReusable => true;
    }
}