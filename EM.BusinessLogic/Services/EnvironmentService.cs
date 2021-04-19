using EM.BusinessLogic.Interfaces.Services;
using System;
using System.Web;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Services
{
    public class EnvironmentService : IEnvironmentService
    {
        public EnvironmentService()
        {

        }

        [Transaction]
        public string GetEnvironmentUrl()
        {
            return HttpContext.Current?.Request.Url.GetLeftPart(UriPartial.Authority) ?? "https://engspl4.certent.com/";
        }
    }
}
