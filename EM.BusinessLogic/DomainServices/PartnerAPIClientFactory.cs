using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Logging;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Http;

namespace EM.BusinessLogic.DomainServices
{
    public class PartnerAPIClientFactory : IPartnerAPIClientFactory
    {

        private readonly ILog<PartnerAPIClient> _log;
        private readonly IHttpClientFactory _httpClientFactory;

        private static readonly ConcurrentDictionary<string, PartnerApiTokenCache> TokenCache =
            new ConcurrentDictionary<string, PartnerApiTokenCache>();

        public PartnerAPIClientFactory(
            ILog<PartnerAPIClient> log,
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _log = log;
        }

        public IPartnerAPIClient GetPartnerAPIClient(Dictionary<string, string> partnerDictionary) =>
            new PartnerAPIClient(_httpClientFactory.CreateClient(), _log, TokenCache, partnerDictionary);
    }
}
