using System;
using System.Linq;
using System.Text;
using System.Web;
using NewRelic.Api.Agent;

namespace EM.Utilities.Extensions
{
    public static class URLExtensions
    {
        /// <summary>
        /// This is intended to scrub out the all segments out of the URL that aren't API related.
        /// </summary>
        /// <param name="uri">URL</param>
        /// <param name="forceUpper">Want everything returned in upper case?</param>
        /// <param name="stripIDs">If true, remove any URL segments that are all numeric</param>
        /// <returns></returns>
        [Transaction]
        public static string GetAPIPath(this Uri uri, bool forceUpper = false, bool stripIDs = true)
        {
            if (uri.AbsolutePath.ToLower().Contains("api"))
            {
                if (uri.Segments.Count() < 2) return uri.AbsolutePath;
                StringBuilder sb = new StringBuilder();
                sb.Append(@"/");
                int startingIndex = 2;
                for (int i = 0; i < uri.Segments.Count(); i++)
                {
                    if (uri.Segments[i] == @"api/") startingIndex = i;
                }
                for (int i = startingIndex; i < uri.Segments.Count(); i++)
                {
                    long isID = 0;
                    if (Int64.TryParse(uri.Segments[i].Replace(@"/",""), out isID) && stripIDs)
                    {
                        continue;
                    }
                    sb.Append(uri.Segments[i]); 
                }

                string returnValue = forceUpper ? sb.ToString().ToUpper() : sb.ToString();

                // trim the trailing slash that would result if an ID were stripped out
                if (returnValue.Substring(returnValue.Length - 1) == @"/")
                    returnValue = returnValue.Substring(0, returnValue.Length - 1);

                return returnValue;
            }

            string apiPath = uri.GetLeftPart(UriPartial.Authority) + "/api";
            return apiPath;
        }

        /// <summary>
        /// Gets the path to the API from the current request context. This is the preferred way to do this.
        /// </summary>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        [Transaction]
        public static string GetAPIPath(this HttpContextBase httpContext, bool ignoreAppPath = false)
        {
            var host = httpContext.Request.Url.GetLeftPart(UriPartial.Authority);
            var relativePath = httpContext.Request.ApplicationPath + "/api/";
            var combined = host + relativePath;
            return combined;
        }

        [Transaction]
        public static string GetSubdomain(this Uri url)
        {
            string host = url.DnsSafeHost;
            string[] parts = host.Split('.');
            string subdomain = "";
            for (int i = 0; i < parts.Length - 2; i++)
            {
                subdomain += "." + parts[i];
            }
            if (subdomain.Length < 2) return "";
            subdomain = subdomain.Substring(1);
            return subdomain;
        }

    }
}
