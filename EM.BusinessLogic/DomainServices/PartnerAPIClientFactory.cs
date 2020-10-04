using EM.BusinessLogic.Interfaces;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<PartnerAPIClient> _logger;

        public PartnerAPIClientFactory(PartnerApiHttpClient httpClient, ILogger<PartnerAPIClient> logger)
        {
            this.httpClient = httpClient;
            _logger = logger;
        }

        public IPartnerAPIClient GetPartnerAPIClient(Dictionary<string, string> partnerDictionary)
        {
            return new PartnerAPIClient(httpClient, _logger, tokenCache, partnerDictionary);
        }
    }
}
