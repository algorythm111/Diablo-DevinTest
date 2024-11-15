using System.Web;
using EM.BusinessLogic.Interfaces;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.DomainServices
{
    /// <summary>
    /// Maps URL's to the IIS local area
    /// </summary>
    public class ServerPathProvider : IPathProvider
    {
        /// <summary>
        /// Maps a physical path as seen by IIS
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        [Trace]
        public string MapPath(string path)
        {
            return HttpContext.Current.Server.MapPath(path);
        }
    }
}