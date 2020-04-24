using EM.BusinessLogic.DomainServices;
using Newtonsoft.Json;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.DomainServiceTests
{
    public class PartnerAPIClientUnitTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task PollyRetry500ServerError()
        {
            var partnerDictionary = new Dictionary<string, string>
            {
                { "LS_BaseURL", "http://badlocalhost"},
                { "LS_RequestTokenURL", "/v1/oauth2/token"},
                { "LS_RequestTokenGrantType", "client_credentials"},
                { "LS_RequestTokenContentType", "application/x-www-form-urlencoded"},
                { "LS_RequestTokenKeyName", "access_token"},
                { "LS_Quotes", "/v2/marketdata/quotes"},
                { "LS_APIMaxRetry", "4" }
            };

            var httpMessageHandler = new MockHttpMessageHandler((req, _) =>
            {
                if (req.Headers.Authorization.Scheme == "Basic")
                {
                    var authTokenDict = new Dictionary<string, string>
                    {
                        [partnerDictionary["LS_RequestTokenKeyName"]] = "helloWorld123"
                    };
                    var json = JsonConvert.SerializeObject(authTokenDict);
                    var authResponseMsg = new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(json, Encoding.UTF8, "application/json")
                    };

                    return Task.FromResult(authResponseMsg);
                }

                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));
            });

            var logger = Substitute.For<log4net.ILog>();
            using (var httpClient = new HttpClient(httpMessageHandler))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var partnerApi = new PartnerAPIClient(httpClient, logger, partnerDictionary);

                var ex = await Assert.ThrowsAsync<HttpRequestException>(() => partnerApi.GetTdaRealtimeQuote("", ""));
                Assert.Equal("Response status code does not indicate success: 500 (Internal Server Error).", ex.Message);
            }
            var allCalls = logger.ReceivedCalls();
            var logMsgs = allCalls
                .SelectMany(c => c.GetArguments())
                .Cast<string>()
                .ToArray();

            int reauthLogs = logMsgs.Count(log => log.Contains(" re-auth. "));
            Assert.Equal(1, reauthLogs);
            // setup is 4 retries but 1 retry is handled by auth. We only want to assert 500 retries
            int retryLogs = logMsgs.Count(log => log.EndsWith(" retry. 500 Internal Server Error"));
            Assert.Equal(3, retryLogs);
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
