using EM.BusinessLogic.DomainServices;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using System.Threading;
using System.Net.Http;

namespace EM.Tests.DomainServiceTests
{
    public class PartnerAPIClientIntegrationTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task FailTest()
        {
            var partnerDictionary = new Dictionary<string, string>
            {
                { "LS_BaseURL", "https://apiext-ste0.tdameritrade.com"},
                { "LS_RequestTokenURL", "/v1/oauth2/token"},
                { "LS_RequestTokenGrantType", "client_credentials"},
                { "LS_RequestTokenContentType", "application/x-www-form-urlencoded"},
                { "LS_RequestTokenKeyName1", "access_token"},
                { "LS_Quotes", "/v2/marketdata/quotes"}
            };
            var accNum = "hello";
            var apple = "AAPL";

            var httpMessageHandler = new MockHttpMessageHandler((req, _) =>
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));
            });

            using (var httpClient = new HttpClient(httpMessageHandler))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var partnerApi = new PartnerAPIClient(httpClient, partnerDictionary);
                var res = await partnerApi.GetTdaRealtimeQuote(accNum, apple).ConfigureAwait(false);
            }
        }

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

            using (var httpClient = new HttpClient())
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var partnerApi = new PartnerAPIClient(httpClient, partnerDictionary);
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
        public async Task PollyRetry500Handling()
        {
            var partnerDictionary = new Dictionary<string, string>
            {
                { "LS_BaseURL", "https://apiext-ste0.tdameritrade.com"},
                { "LS_RequestTokenURL", "/v1/oauth2/token"},
                { "LS_RequestTokenUserName", "CERTENT@AMER.OAUTHAP"},
                { "LS_RequestTokenPassword", "23232323"},
                { "LS_RequestTokenGrantType", "client_credentials"},
                { "LS_RequestTokenContentType", "application/x-www-form-urlencoded"},
                { "LS_RequestTokenKeyName1", "access_token"},
                { "LS_Quotes", "/v2/marketdata/quotes"}
            };
            var accNum = "106000240";
            var apple = "AAPL";

            var httpMessageHandler = new MockHttpMessageHandler((req, _) =>
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));
            });

            using (var httpClient = new HttpClient(httpMessageHandler))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var partnerApi = new PartnerAPIClient(httpClient, partnerDictionary);
                var res = await partnerApi.GetTdaRealtimeQuote(accNum, apple).ConfigureAwait(false);
                // TODO assert responses
            }
        }

        public class MockHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> func;

            public MockHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> sendAsyncFunc)
            {
                func = sendAsyncFunc;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                return func(request, cancellationToken);
            }
        }
    }
}
