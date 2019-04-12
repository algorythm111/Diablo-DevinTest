using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Routing;

namespace EM.UI.MVC.Helpers
{
    /// <summary>
    /// This authenticates request to static files inside the help system. 
    /// </summary>
    public class HelpSystemHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            var request = context.Request;
            var token = request.RequestContext.HttpContext.GetBearerToken();
            if (string.IsNullOrEmpty(token) && request.Url.AbsoluteUri.Contains("/help/"))
            {
                context.Response.Redirect("/em/Account/Login");
            }
            if (!string.IsNullOrEmpty(token) && request.Url.AbsoluteUri.Contains("/help/Content/"))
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