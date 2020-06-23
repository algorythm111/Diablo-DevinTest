using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Logging;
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
        private static readonly ConcurrentDictionary<string, PartnerApiTokenCache> tokenCache = new ConcurrentDictionary<string, PartnerApiTokenCache>();
        private readonly HttpClient httpClient;
        private readonly ILog<PartnerAPIClient> _log;

        public PartnerAPIClientFactory(PartnerApiHttpClient httpClient, ILog<PartnerAPIClient> log)
        {
            this.httpClient = httpClient;
            _log = log;
        }

        public IPartnerAPIClient GetPartnerAPIClient(Dictionary<string, string> partnerDictionary)
        {
            return new PartnerAPIClient(httpClient, _log, tokenCache, partnerDictionary);
        }
    }
}
