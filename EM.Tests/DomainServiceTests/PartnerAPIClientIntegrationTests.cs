using EM.BusinessLogic.DomainServices;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using System.Threading;
using System.Net.Http;
using NSubstitute;
using System.Collections.Concurrent;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.Logging;
using Microsoft.Extensions.Logging;

namespace EM.Tests.DomainServiceTests
{
    public class PartnerAPIClientIntegrationTests
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task GetTdaRealtimeQuote()
        {
            var partnerDictionary = new Dictionary<string, string>
            {
                { "LS_BaseURL", "https://apiext-ste0.tdameritrade.com"},
                { "LS_RequestTokenURL", "/v1/oauth2/token"},
                { "LS_RequestTokenUserName", "CERTENT@AMER.OAUTHAP"},
                { "LS_RequestTokenPassword", "23232323"},
                { "LS_RequestTokenGrantType", "client_credentials"},
                { "LS_RequestTokenContentType", "application/x-www-form-urlencoded"},
                { "LS_RequestTokenKeyName", "access_token"},
                { "LS_Quotes", "/v2/marketdata/quotes"}
            };
            var accNum = "106000240";
            var apple = "AAPL";
            var reed = "REED";
            var invalid = "1XXX";

            using (var httpClient = HttpClientFactory.Create())
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var logger = Substitute.For<ILogger<PartnerAPIClient>>();
                var partnerApi = new PartnerAPIClient(httpClient, logger, new ConcurrentDictionary<string, PartnerApiTokenCache>(), partnerDictionary);
                var res = await partnerApi.GetTdaRealtimeQuote(accNum, apple, reed, invalid).ConfigureAwait(false);

                Assert.NotNull(res);
                Assert.Equal(2, res.Count);
                Assert.True(res.ContainsKey(apple));
                Assert.True(res.ContainsKey(reed));
                var appleQuote = res[apple];
                var reedQuote = res[reed];
                Assert.NotNull(appleQuote);
                Assert.True(appleQuote.LastPrice.GetValueOrDefault() > 0);
                Assert.NotNull(reedQuote);
                Assert.True(reedQuote.LastPrice.GetValueOrDefault() > 0);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task RSSaleRequest()
        {
            var partnerDictionary = new Dictionary<string, string>
            {
                { "LS_BaseURL", "https://apiext-ste0.tdameritrade.com"},
                { "LS_RequestTokenURL", "/v1/oauth2/token"},
                { "LS_RequestTokenUserName", "CERTENT@AMER.OAUTHAP"},
                { "LS_RequestTokenPassword", "23232323"},
                { "LS_RequestTokenGrantType", "client_credentials"},
                { "LS_RequestTokenContentType", "application/x-www-form-urlencoded"},
                { "LS_RequestTokenKeyName", "access_token"},
                { "LS_Quotes", "/v2/marketdata/quotes"},
                { "LS_RSSaleRequestUrl", "/sps/v2/lots/restricted-stock-sale" }
            };
            var rsSaleRequest = new RSSaleRequests
            {
                releases = new List<RSReleaseRequest>()
                {
                    new RSReleaseRequest()
                    {
                        Amount = 3667.82m,
                        AmountType = "DOLLARS",
                        LotId = 1000523
                    }
                }
            };

            using (var httpClient = HttpClientFactory.Create())
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var logger = Substitute.For<ILogger<PartnerAPIClient>>();
                var partnerApi = new PartnerAPIClient(httpClient, logger, new ConcurrentDictionary<string, PartnerApiTokenCache>(), partnerDictionary);
                var res = await partnerApi.SendRSSaleRequestAsync(rsSaleRequest).ConfigureAwait(false);

                Assert.NotNull(res);
                Assert.NotEmpty(res);
            }
        }
    }
}
