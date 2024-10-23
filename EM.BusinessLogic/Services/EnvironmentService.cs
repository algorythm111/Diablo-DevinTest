using EM.BusinessLogic.Interfaces.Services;
using System;
using System.Web;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Services
{
    public class EnvironmentService : IEnvironmentService
    {
        public EnvironmentService()
        {

        }

        [Trace]
        public string GetEnvironmentUrl()
        {
            return HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
        }
    }
}
