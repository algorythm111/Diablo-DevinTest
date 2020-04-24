using EM.BusinessLogic.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.DomainServices
{
    public class PartnerAPIClientFactory : IPartnerAPIClientFactory
    {
        private static readonly log4net.ILog apiClientLogger = log4net.LogManager.GetLogger(typeof(PartnerAPIClient));
        private static readonly ConcurrentDictionary<string, PartnerApiTokenCache> tokenCache = new ConcurrentDictionary<string, PartnerApiTokenCache>();
        private readonly HttpClient httpClient;
        public PartnerAPIClientFactory(PartnerApiHttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public IPartnerAPIClient GetPartnerAPIClient(Dictionary<string, string> partnerDictionary)
        {
            return new PartnerAPIClient(httpClient, apiClientLogger, tokenCache, partnerDictionary);
        }
    }
}
