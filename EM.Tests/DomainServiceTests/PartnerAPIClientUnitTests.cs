using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Logging;
using EM.BusinessLogic.LongShares;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NSubstitute;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Dynamic;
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
        public async Task PollyRetry500ServerErrorLogging()
        {
            var partnerDictionary = new Dictionary<string, string>
            {
                { "LS_BaseURL", "http://testlocalhost"},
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

            var logger = Substitute.For<ILogger<PartnerAPIClient>>();
            using (var httpClient = new HttpClient(httpMessageHandler, true))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var partnerApi = new PartnerAPIClient(httpClient, logger, new ConcurrentDictionary<string, PartnerApiTokenCache>(), partnerDictionary);

                var ex = await Assert.ThrowsAsync<HttpRequestException>(() => partnerApi.GetTdaRealtimeQuote("", ""));
                Assert.Equal("Response status code does not indicate success: 500 (Internal Server Error).", ex.Message);
            }
            
            var allCalls = logger.ReceivedCalls();
            var logMsgs = allCalls
                .SelectMany(c => c.GetArguments())
                .Select(c => c?.ToString())
                .Where(str => !string.IsNullOrEmpty(str))
                .ToArray();

            int reauthLogs = logMsgs.Count(log => log.Contains(" re-auth. "));
            Assert.Equal(1, reauthLogs);
            // setup is 4 retries but 1 retry is handled by auth. We only want to assert 500 retries
            int retryLogs = logMsgs.Count(log => log.EndsWith(" error retry. 500 Internal Server Error"));
            Assert.Equal(3, retryLogs);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task SuccessfulRequestWithAuthNoRetry()
        {
            var partnerDictionary = new Dictionary<string, string>
            {
                { "LS_BaseURL", "http://testlocalhost"},
                { "LS_RequestTokenURL", "/v1/oauth2/token"},
                { "LS_RequestTokenGrantType", "client_credentials"},
                { "LS_RequestTokenContentType", "application/x-www-form-urlencoded"},
                { "LS_RequestTokenKeyName", "access_token"},
                { "LS_Quotes", "/v2/marketdata/quotes"},
                { "LS_APIMaxRetry", "4" }
            };
            string ticker = "TESTTICKER";
            bool delayedQuote = true;
            double lastPrice = 123.45;

            bool authCalled = false;
            var httpMessageHandler = new MockHttpMessageHandler((req, _) =>
            {
                if (req.Headers.Authorization.Scheme == "Basic")
                {
                    var authTokenDict = new Dictionary<string, string>
                    {
                        [partnerDictionary["LS_RequestTokenKeyName"]] = "helloWorld123"
                    };
                    var authResponseMsg = new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(JsonConvert.SerializeObject(authTokenDict), Encoding.UTF8, "application/json")
                    };
                    authCalled = true;
                    return Task.FromResult(authResponseMsg);
                }

                dynamic quoteResponse = new ExpandoObject();
                quoteResponse.TESTTICKER = new ExpandoObject();
                quoteResponse.TESTTICKER.delayed = delayedQuote;
                quoteResponse.TESTTICKER.quote = new ExpandoObject();
                quoteResponse.TESTTICKER.quote.lastPrice = lastPrice;
                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(JsonConvert.SerializeObject(quoteResponse), Encoding.UTF8, "application/json")
                };

                return Task.FromResult(response);
            });

            var logger = Substitute.For<ILogger<PartnerAPIClient>>();
            Dictionary<string, TdaQuote> quote = new Dictionary<string, TdaQuote>();
            using (var httpClient = HttpClientFactory.Create(httpMessageHandler))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var partnerApi = new PartnerAPIClient(httpClient, logger, new ConcurrentDictionary<string, PartnerApiTokenCache>(), partnerDictionary);

                quote = await partnerApi.GetTdaRealtimeQuote("123hello", ticker);
            }

            Assert.NotNull(quote);
            Assert.True(quote.ContainsKey(ticker));
            var tickerQuote = quote[ticker];
            Assert.NotNull(tickerQuote);
            Assert.Equal(delayedQuote, tickerQuote.Delayed);
            Assert.Equal(lastPrice, tickerQuote.LastPrice);

            var allCalls = logger.ReceivedCalls();
            var logMsgs = allCalls
                .SelectMany(c => c.GetArguments())
                .Select(c => c?.ToString())
                .Where(str => !string.IsNullOrEmpty(str))
                .ToArray();

            Assert.True(authCalled);
            // assert no retries were issued
            Assert.DoesNotContain(logMsgs, logMsg => logMsg.EndsWith(" error retry. 500 Internal Server Error"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task SuccessfulRequestWithoutAuthNoRetry()
        {
            var partnerDictionary = new Dictionary<string, string>
            {
                { "LS_BaseURL", "http://testlocalhost"},
                { "LS_RequestTokenURL", "/v1/oauth2/token"},
                { "LS_RequestTokenGrantType", "client_credentials"},
                { "LS_RequestTokenContentType", "application/x-www-form-urlencoded"},
                { "LS_RequestTokenKeyName", "access_token"},
                { "LS_Quotes", "/v2/marketdata/quotes"},
                { "LS_APIMaxRetry", "4" }
            };
            string ticker = "TESTTICKER";
            bool delayedQuote = true;
            double lastPrice = 123.45;

            bool authCalled = false;
            var httpMessageHandler = new MockHttpMessageHandler((req, _) =>
            {
                if (req.Headers.Authorization.Scheme == "Basic")
                {
                    var authTokenDict = new Dictionary<string, string>
                    {
                        [partnerDictionary["LS_RequestTokenKeyName"]] = "helloWorld123"
                    };
                    var authResponseMsg = new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(JsonConvert.SerializeObject(authTokenDict), Encoding.UTF8, "application/json")
                    };
                    authCalled = true;

                    return Task.FromResult(authResponseMsg);
                }

                dynamic quoteResponse = new ExpandoObject();
                quoteResponse.TESTTICKER = new ExpandoObject();
                quoteResponse.TESTTICKER.delayed = delayedQuote;
                quoteResponse.TESTTICKER.quote = new ExpandoObject();
                quoteResponse.TESTTICKER.quote.lastPrice = lastPrice;
                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(JsonConvert.SerializeObject(quoteResponse), Encoding.UTF8, "application/json")
                };

                return Task.FromResult(response);
            });

            var logger = Substitute.For<ILogger<PartnerAPIClient>>();
            Dictionary<string, TdaQuote> quote = new Dictionary<string, TdaQuote>();
            var tokenData = new PartnerApiTokenCache
            {
                Token = "asdf",
            };
            var tokenCache = new ConcurrentDictionary<string, PartnerApiTokenCache>();
            tokenCache.AddOrUpdate(@"http://testlocalhost/v1/oauth2/token", tokenData, (x, y) => tokenData);
            using (var httpClient = HttpClientFactory.Create(httpMessageHandler))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var partnerApi = new PartnerAPIClient(httpClient, logger, tokenCache, partnerDictionary);

                quote = await partnerApi.GetTdaRealtimeQuote("123hello", ticker);    
            }
            
            Assert.NotNull(quote);
            Assert.True(quote.ContainsKey(ticker));
            var tickerQuote = quote[ticker];
            Assert.NotNull(tickerQuote);
            Assert.Equal(delayedQuote, tickerQuote.Delayed);
            Assert.Equal(lastPrice, tickerQuote.LastPrice);

            var logMsgs = logger.ReceivedCalls()
                .SelectMany(c => c.GetArguments())
                .Select(c => c?.ToString())
                .Where(str => !string.IsNullOrEmpty(str))
                .ToArray();

            Assert.False(authCalled);
            // assert 1 retry was issued
            Assert.DoesNotContain(logMsgs, logMsg => logMsg.EndsWith(" error retry. 500 Internal Server Error"));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public async Task SuccessfulRequestWithAuthOneRetry()
        {
            var partnerDictionary = new Dictionary<string, string>
            {
                { "LS_BaseURL", "http://testlocalhost"},
                { "LS_RequestTokenURL", "/v1/oauth2/token"},
                { "LS_RequestTokenGrantType", "client_credentials"},
                { "LS_RequestTokenContentType", "application/x-www-form-urlencoded"},
                { "LS_RequestTokenKeyName", "access_token"},
                { "LS_Quotes", "/v2/marketdata/quotes"},
                { "LS_APIMaxRetry", "4" }
            };
            string ticker = "TESTTICKER";
            bool delayedQuote = true;
            double lastPrice = 123.45;

            bool shouldFailRequest = true;
            bool authCalled = false;
            var httpMessageHandler = new MockHttpMessageHandler((req, _) =>
            {
                if (req.Headers.Authorization.Scheme == "Basic")
                {
                    var authTokenDict = new Dictionary<string, string>
                    {
                        [partnerDictionary["LS_RequestTokenKeyName"]] = "helloWorld123"
                    };
                    var authResponseMsg = new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(JsonConvert.SerializeObject(authTokenDict), Encoding.UTF8, "application/json")
                    };
                    authCalled = true;
                    return Task.FromResult(authResponseMsg);
                }

                if (shouldFailRequest)
                {
                    shouldFailRequest = false;
                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));
                }
                
                dynamic quoteResponse = new ExpandoObject();
                quoteResponse.TESTTICKER = new ExpandoObject();
                quoteResponse.TESTTICKER.delayed = delayedQuote;
                quoteResponse.TESTTICKER.quote = new ExpandoObject();
                quoteResponse.TESTTICKER.quote.lastPrice = lastPrice;
                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(JsonConvert.SerializeObject(quoteResponse), Encoding.UTF8, "application/json")
                };

                return Task.FromResult(response);
            });

            var logger = Substitute.For<ILogger<PartnerAPIClient>>();
            Dictionary<string, TdaQuote> quote = new Dictionary<string, TdaQuote>();
            using (var httpClient = HttpClientFactory.Create(httpMessageHandler))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var partnerApi = new PartnerAPIClient(httpClient, logger, new ConcurrentDictionary<string, PartnerApiTokenCache>(), partnerDictionary);

                quote = await partnerApi.GetTdaRealtimeQuote("123hello", ticker);    
            }

            Assert.NotNull(quote);
            Assert.True(quote.ContainsKey(ticker));
            var tickerQuote = quote[ticker];
            Assert.NotNull(tickerQuote);
            Assert.Equal(delayedQuote, tickerQuote.Delayed);
            Assert.Equal(lastPrice, tickerQuote.LastPrice);

            var logMsgs = logger.ReceivedCalls()
                .SelectMany(c => c.GetArguments())
                .Select(c => c?.ToString())
                .Where(str => !string.IsNullOrEmpty(str))
                .ToArray();

            Assert.True(authCalled);
            // assert 1 retry was issued
            Assert.Contains(logMsgs, logMsg => logMsg.EndsWith(" error retry. 500 Internal Server Error"));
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
