using EM.BusinessLogic.Interfaces;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Http;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.DomainServices
{
    public class PartnerAPIClientFactory : IPartnerAPIClientFactory
    {
        private static readonly ConcurrentDictionary<string, PartnerApiTokenCache> tokenCache = new ConcurrentDictionary<string, PartnerApiTokenCache>();
        private readonly HttpClient httpClient;
        private readonly ILogger<PartnerAPIClient> _log;

        public PartnerAPIClientFactory(PartnerApiHttpClient httpClient, ILogger<PartnerAPIClient> log)
        {
            this.httpClient = httpClient;
            _log = log;
        }

        [Trace]
        public IPartnerAPIClient GetPartnerAPIClient(Dictionary<string, string> partnerDictionary)
        {
            return new PartnerAPIClient(httpClient, _log, tokenCache, partnerDictionary);
        }
    }
}
