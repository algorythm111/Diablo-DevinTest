using EM.BusinessLogic.Interfaces.Services;
using System;
using System.Web;

namespace EM.BusinessLogic.Services
{
    public class EnvironmentService : IEnvironmentService
    {
        public EnvironmentService()
        {

        }
        public string GetEnvironmentUrl()
        {
            return HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority);
        }
    }
}
