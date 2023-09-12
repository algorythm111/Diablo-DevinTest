using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.Threading;
using Newtonsoft.Json;
using EM.BusinessLogic.LongShares;
using System.Collections.Concurrent;
using System.Net;
using Polly;
using Polly.Extensions.Http;
using System.Net.Http;
using Polly.Retry;
using System.Linq;
using Newtonsoft.Json.Linq;
using EM.BusinessLogic.Interfaces;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using Certent.EM.Logging;
using Serilog.Context;

namespace EM.BusinessLogic.DomainServices
{
    public class PartnerAPIClient : IPartnerAPIClient
    {

        public const int DEFAULT_MAX_RETRIES = 3;
        public const int DEFAULT_RETRY_DELAY_SEC = 1;

        private const string BalanceAndPositionsApiUrlKey = "LS_BalanceAndPositions";
        private const string KeyExpiresIn = "expires_in";
        private const string BearerTokenPollyCtxKey = "bearer_token";

        private readonly HttpClient _httpClient;
        private ILogger<PartnerAPIClient> _logger;

        private Dictionary<string, string> _partnerDictionary { get; set; }
        private readonly ConcurrentDictionary<string, PartnerApiTokenCache> _tokenCache;
        private string _baseUrl { get; set; }

        public PartnerAPIClient(HttpClient httpClient, ILogger<PartnerAPIClient> logger,
            ConcurrentDictionary<string, PartnerApiTokenCache> tokenCache, Dictionary<string, string> partnerDictionary)
        {
            _logger = logger;
            _httpClient = httpClient;
            _partnerDictionary = partnerDictionary;
            _baseUrl = GetPartnerDictionaryKeyValue("LS_BaseURL");
            _tokenCache = tokenCache;
        }

        /// <summary>
        /// Gets balance and position information for the specified account.
        /// </summary>
        /// <param name="accountNumber">The participant's account number to retrieve balance and positions for.</param>
        /// <param name="tickerSymbol">The company's ticker symbol.</param>
        /// <param name="cancellationToken">Optional <see cref="CancellationToken"/> value used to cancel the asynchronous operation.</param>
        /// <exception cref="ArgumentException"><paramref name="accountNumber"/> is a <c>null</c> or empty <see cref="string"/>
        /// -or- <paramref name="tickerSymbol"/> is a <c>null</c> or empty <see cref="string"/>.</exception>
        /// <exception cref="HttpRequestException">The HTTP response was unsuccessful.</exception>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [Transaction]
        public async Task<BalanceAndPositions> GetAccountBalanceAndPositionsAsync(string accountNumber,
            string tickerSymbol, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                throw new ArgumentException("Account number is requried", nameof(accountNumber));
            }

            if (string.IsNullOrWhiteSpace(tickerSymbol))
            {
                throw new ArgumentException("Ticker symbol is requried", nameof(tickerSymbol));
            }

            string urlTemplate = GetPartnerDictionaryKeyValue(BalanceAndPositionsApiUrlKey);
            var uriBuilder = new UriBuilder(_baseUrl)
            {
                Path = string.Format(urlTemplate, accountNumber),
                Query = $"tickerSymbol={tickerSymbol}"
            };
            using (var response = await SendHttpMessage(HttpMethod.Get, uriBuilder.ToString(), urlTemplate, cancellationToken).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                return await ReadResponseStreamAsync<BalanceAndPositions>(response).ConfigureAwait(false);
            }
        }

        [Transaction]
        public async Task<List<DepositResponse>> SendDepositRequestAsync(SharesDepositRequests sharesDepositRequests)
        {
            if (sharesDepositRequests == null)
            {
                return null;
            }
            var sharesDepositUrl = GetPartnerDictionaryKeyValue("LS_SharesDepositUrl");
            string url = $"{_baseUrl}{sharesDepositUrl}";
            string serialized = JsonConvert.SerializeObject(sharesDepositRequests);
            using (var response = await SendHttpMessage(HttpMethod.Post, url, sharesDepositUrl, default, serialized).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                return await ReadResponseStreamAsync<List<DepositResponse>>(response).ConfigureAwait(false);
            }
        }

        [Transaction]
        public async Task<List<RSSaleResponse>> SendRSSaleRequestAsync(RSSaleRequests rsSaleRequests)
        {
            if (rsSaleRequests == null)
            {
                return null;
            }
            var rsSaleRequestsUrl = GetPartnerDictionaryKeyValue("LS_RSSaleRequestUrl");
            string url = $"{_baseUrl}{rsSaleRequestsUrl}";
            string serialized = JsonConvert.SerializeObject(rsSaleRequests);
            using (var response = await SendHttpMessage(HttpMethod.Post, url, rsSaleRequestsUrl, default, serialized).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                return await ReadResponseStreamAsync<List<RSSaleResponse>>(response).ConfigureAwait(false);
            }
        }

        [Transaction]
        public async Task<bool> SendUpdateLotsRequestAsync(UpdateLotsRequests updLotsRequests)
        {
            if (updLotsRequests == null)
            {
                return false;
            }
            var updateLotsRequestUrl = GetPartnerDictionaryKeyValue("LS_UpdateLotsUrl");
            string url = $"{_baseUrl}{updateLotsRequestUrl}";
            string serialized = JsonConvert.SerializeObject(updLotsRequests);
            using (var response = await SendHttpMessage(new HttpMethod("PATCH"), url, updateLotsRequestUrl, default, serialized).ConfigureAwait(false))
            {
                return response.IsSuccessStatusCode;
            }
        }

        [Transaction]
        public async Task<bool> SendAddLotsRequestAsync(AddLotRequests addLotRequests)
        {
            var addLotRequestUrl = GetPartnerDictionaryKeyValue("LS_UpdateLotsUrl");
            string url = $"{_baseUrl}{addLotRequestUrl}";
            string serialized = JsonConvert.SerializeObject(addLotRequests);
            using (var response = await SendHttpMessage(HttpMethod.Post, url, addLotRequestUrl, default, serialized).ConfigureAwait(false))
            {
                return response.IsSuccessStatusCode;
            }
        }

        [Transaction]
        public async Task<Dictionary<string, TdaQuote>> GetTdaRealtimeQuote(string accountNumber, params string[] tickerSymbols)
        {
            var result = new Dictionary<string, TdaQuote>();
            var tickers = (tickerSymbols ?? new string[0])
                .Where(t => !string.IsNullOrEmpty(t))
                .Select(t => t.ToUpper())
                .ToArray();
            if (!tickerSymbols.Any())
            {
                return result;
            }
            string tickersUrlQry = string.Join(",", tickers);
            string quotesRequestUrl = GetPartnerDictionaryKeyValue("LS_Quotes");
            string url = $"{_baseUrl}{quotesRequestUrl}?symbol={tickersUrlQry}&fields=all&source=sps&userid={accountNumber}";
            using (var response = await SendHttpMessage(HttpMethod.Get, url, quotesRequestUrl, default).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                // response is a lookup json with a lot of unnecessary properties
                // we are doing a "surgical" serialization here instead
                string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                _logger.LogDebug($"Partner API [{nameof(GetTdaRealtimeQuote)}] Response = {{ResponseContent}}", json?.Substring(0, Math.Min(json.Length, 4096)));
                var quoteLkp = JObject.Parse(json);
                foreach (var ticker in tickers)
                {
                    var tickerQuoteObj = quoteLkp.SelectToken(ticker);
                    if (tickerQuoteObj == null) { continue; }
                    result[ticker] = new TdaQuote
                    {
                        Ticker = ticker,
                        Delayed = tickerQuoteObj.SelectToken("delayed")?.Value<bool>(),
                        LastPrice = tickerQuoteObj.SelectToken("quote.lastPrice")?.Value<double>()
                    };
                }
            }
            return result;
        }

        [Transaction]
        public async Task<bool> BeginProcessingNotification(string tickerSymbol)
        {
            var urlTemplate = GetPartnerDictionaryKeyValue("LS_BeginProcessingUrl");
            string url = $"{_baseUrl}{string.Format(urlTemplate, tickerSymbol)}";
            using (var response = await SendHttpMessage(HttpMethod.Post, url, url, default).ConfigureAwait(false))
            {
                return response.IsSuccessStatusCode;
            }
        }

        [Transaction]
        public int GetMaxApiRetries()
        {
            return int.TryParse(GetPartnerDictionaryKeyValue("LS_APIMaxRetry"), out int retryCount) ? retryCount : DEFAULT_MAX_RETRIES;
        }

        [Transaction]
        public int? GetMaxRequestBatchSize()
        {
            return int.TryParse(GetPartnerDictionaryKeyValue("LS_RequestBatchSize"), out int chunkSize) ? chunkSize : (int?)null;
        }

        [Trace]
        private string GetPartnerDictionaryKeyValue(string keyName)
        {
            string keyValue = string.Empty;

            if (_partnerDictionary != null
            && _partnerDictionary.ContainsKey(keyName)
            && !string.IsNullOrWhiteSpace(_partnerDictionary[keyName]))
            {
                keyValue = _partnerDictionary[keyName];
            }
            return keyValue;
        }

        /// <summary>
        /// Create and send HTTP request. Retry on transient errors.
        /// Retry policy will also handle re-auth when necessary.
        /// Retry policies are implemented with the help of Polly middleware.
        /// See documetation here: https://github.com/App-vNext/Polly
        /// </summary>
        /// <param name="method"></param>
        /// <param name="url"></param>
        /// <param name="requestId"></param>
        /// <param name="requestBody"></param>
        /// <param name="contentType"></param>
        /// <param name="authHeader"></param>
        /// <param name="cancelToken"></param>
        /// <returns></returns>
        [Trace]
        private async Task<HttpResponseMessage> SendHttpMessage(
            HttpMethod method,
            string url,
            string requestId,
            CancellationToken cancelToken,
            string requestBody = null,
            string contentType = null,
            AuthenticationHeaderValue authHeader = null)
        {
            var logContext = new { HttpMethod = method.ToString(), RequestUrl = url, RequestIdStr = requestId, Guid = Guid.NewGuid().ToString().Substring(0, 6) };
            using (LogContext.PushProperty("SendHttpMessage", logContext, true))
            {
                // setup retry policies based on re-auth requirements
                bool generateAuthHeader = authHeader == null;
                var requestAuthCtx = new Context();
                int maxRetries = GetMaxApiRetries();
                AsyncRetryPolicy<HttpResponseMessage> apiRetryPolicy = null;
                if (generateAuthHeader)
                {
                    // setup request authentication context
                    var tokenUrl = GetTokenRequestUrl();
                    var tokenData = GetBearerToken(tokenUrl);
                    requestAuthCtx.Add(BearerTokenPollyCtxKey, tokenData?.Token);

                    apiRetryPolicy = HttpPolicyExtensions
                        .HandleTransientHttpError()
                        .OrResult(r => HttpStatusCode.Unauthorized == r?.StatusCode)
                        .WaitAndRetryAsync(
                            retryCount: Math.Max(2, maxRetries), // at least 2 retries to account for first auth
                            sleepDurationProvider: (i) => TimeSpan.FromSeconds(DEFAULT_RETRY_DELAY_SEC * i),
                            onRetryAsync: async (outcome, _, ctx) =>
                            {
                                if (HttpStatusCode.Unauthorized == outcome.Result?.StatusCode)
                                {
                                    LogErrorResponse(outcome.Result, null, "triggering re-auth", false);
                                    var newTokenData = await GenerateNewBearerToken().ConfigureAwait(false);
                                    LogErrorResponse(outcome.Result, null, "re-auth got token", false);
                                    ctx[BearerTokenPollyCtxKey] = newTokenData.Token;
                                    return;
                                }
                                LogErrorResponse(outcome.Result, null, "error retry", true);
                            });
                }
                else
                {
                    apiRetryPolicy = HttpPolicyExtensions
                        .HandleTransientHttpError()
                        .WaitAndRetryAsync(
                            retryCount: maxRetries,
                            sleepDurationProvider: (i) => TimeSpan.FromSeconds(DEFAULT_RETRY_DELAY_SEC * i),
                            onRetry: (outcome, _, ctx) =>
                            {
                                LogErrorResponse(outcome.Result, null, "auth error retry", false);
                            });
                }

                // execute request then capture results and unhandled exceptions
                _logger.LogInformation($"Partner API - Starting request");
                _logger.LogDebug("Partner API - Request URL: {Url}", url);
                var pollyResponse = await apiRetryPolicy
                    .ExecuteAndCaptureAsync(
                        action: async (ctx, cToken) =>
                        {
                            AuthenticationHeaderValue requestAuthHeader = authHeader;
                            if (generateAuthHeader)
                            {
                                string token = ctx.TryGetValue(BearerTokenPollyCtxKey, out object bearerToken) && bearerToken != null ? 
                                    bearerToken.ToString() : string.Empty;
                                // AC 2019-11-08 API request returns 500 rather than 401 on malformed auth header (null bearer token).
                                // Force unauthorized response and let retry logic handle the re-auth
                                if (string.IsNullOrEmpty(token))
                                {
                                    return new HttpResponseMessage
                                    {
                                        ReasonPhrase = "Malformed bearer token",
                                        StatusCode = HttpStatusCode.Unauthorized
                                    };
                                }
                                requestAuthHeader = new AuthenticationHeaderValue("Bearer", token);
                            }

                            using (var request = new HttpRequestMessage(method, url))
                            {
                                request.Headers.Authorization = requestAuthHeader;
                                request.Headers.Accept.Clear();
                                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                                if (!string.IsNullOrEmpty(requestBody) || method == HttpMethod.Post)
                                {
                                    request.Content = new StringContent(requestBody ?? string.Empty, Encoding.UTF8, contentType ?? "application/json");
                                }
                                _logger.LogInformation($"Partner API - Starting Send");
                                using (_logger.CreateContext(cb => cb.WithPii()))
                                {
                                    _logger.LogInformation("Partner API - Starting Send. Body: {RequestBody}", requestBody ?? string.Empty);
                                }
                                return await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cToken)
                                    .ConfigureAwait(false);
                            }
                        },
                        context: requestAuthCtx,
                        cancellationToken: cancelToken)
                    .ConfigureAwait(false);

                // handle request failures
                bool isSuccessfulResponse = pollyResponse.Result?.IsSuccessStatusCode ?? false;
                if (pollyResponse.Outcome == OutcomeType.Failure || !isSuccessfulResponse)
                {
                    if (pollyResponse.FinalException != null)
                    {
                        _logger.LogError(pollyResponse.FinalException, $"Partner API - Failed to send message.");
                        throw pollyResponse.FinalException;
                    }
                    LogErrorResponse(pollyResponse.Result, pollyResponse.FinalHandledResult, "Failed to send message", true);
                }

                return pollyResponse.Result ?? pollyResponse.FinalHandledResult;

                void LogErrorResponse(HttpResponseMessage result, HttpResponseMessage handledResult, string msg, bool isError)
                {
                    int statusCode;
                    string reason;
                    if (result != null)
                    {
                        statusCode = (int)result.StatusCode;
                        reason = result.ReasonPhrase;
                    }
                    else if (handledResult != null)
                    {
                        statusCode = (int)handledResult.StatusCode;
                        reason = handledResult.ReasonPhrase;
                    }
                    else
                    {
                        statusCode = 0;
                        reason = "Unknown error";
                    }
                    if (isError)
                    {
                        HttpContent responseContent = result != null && result.Content != null ? 
                            result.Content : 
                            handledResult != null && handledResult.Content != null ? 
                                handledResult.Content : null;
                        if (responseContent != null)
                        {
                            var strContent = responseContent.ReadAsStringAsync();
                            strContent.ConfigureAwait(false);
                            strContent.Wait();
                            var responseStr = strContent.Result;
                            _logger.LogError("Partner API - {Msg}. {StatusCodeInt} {Reason}. {ResponseContent}", msg, statusCode, reason, responseStr);
                        }
                        else
                        {
                            _logger.LogError("Partner API - {Msg}. {StatusCodeInt} {Reason}", msg, statusCode, reason);
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Partner API - {Msg}. {StatusCodeInt} {Reason}", msg, statusCode, reason);
                    }
                }
            }
        }

        /// <summary>
        /// Reads the specified response message's content as a stream and returns the deserialized result.
        /// This implementation helps to minimize memory footprint when reading large responses.
        /// </summary>
        /// <typeparam name="TResult">The type of object contained in the response content.</typeparam>
        /// <param name="response">An <see cref="HttpResponseMessage"/> instance containing the content
        /// to read and deserialize.</param>
        /// <returns>The deserialized <typeparamref name="TResult"/> object.</returns>
        [Trace]
        private async Task<TResult> ReadResponseStreamAsync<TResult>(HttpResponseMessage response)
        {
            using (var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
            using (var reader = new StreamReader(stream))
            using (var jsonReader = new JsonTextReader(reader))
            {
                var serializer = new JsonSerializer();
                return serializer.Deserialize<TResult>(jsonReader);
            }
        }

        [Trace]
        private string GetTokenRequestUrl()
        {
            string tokenRequestPath = GetPartnerDictionaryKeyValue("LS_RequestTokenURL");
            return $"{_baseUrl}{tokenRequestPath}";
        }

        [Trace]
        private PartnerApiTokenCache GetBearerToken(string tokenUrl)
        {
            return _tokenCache.TryGetValue(tokenUrl, out PartnerApiTokenCache td) ? td : null;
        }

        [Trace]
        private async Task<PartnerApiTokenCache> GenerateNewBearerToken()
        {
            string tokenUrl = GetTokenRequestUrl();
            string username = GetPartnerDictionaryKeyValue("LS_RequestTokenUserName");
            string password = GetPartnerDictionaryKeyValue("LS_RequestTokenPassword");
            string grantType = GetPartnerDictionaryKeyValue("LS_RequestTokenGrantType");
            string contentType = GetPartnerDictionaryKeyValue("LS_RequestTokenContentType");
            string tokenKeyName = GetPartnerDictionaryKeyValue("LS_RequestTokenKeyName");

            _logger.LogDebug("Partner API [{MethodName}] Generating new token for {UserName} from {TokenUrl}", nameof(GenerateNewBearerToken), username, tokenUrl);

            using (HttpRequestMessage msg = new HttpRequestMessage(HttpMethod.Post, tokenUrl))
            {
                AuthenticationHeaderValue authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}")));
                var content = $"grant_type={grantType}";
                using (var response = await SendHttpMessage(
                    HttpMethod.Post, tokenUrl, tokenUrl, default, content, contentType, authorization).ConfigureAwait(false))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        ResetTokenForUrl(tokenUrl);
                        return new PartnerApiTokenCache();
                    }

                    var jsonResponse = await ReadResponseStreamAsync<Dictionary<string, string>>(response).ConfigureAwait(false);
                    if (jsonResponse == null)
                    {
                        ResetTokenForUrl(tokenUrl);
                        return new PartnerApiTokenCache();
                    }

                    PartnerApiTokenCache retTokenData = GetBearerToken(tokenUrl) ?? new PartnerApiTokenCache();
                    retTokenData.Token = jsonResponse.TryGetValue(tokenKeyName, out string tokenValue) ? tokenValue : null;
                    retTokenData.TokenExpiration = jsonResponse.TryGetValue(KeyExpiresIn, out string expIn) && int.TryParse(expIn, out int expiresIn) ?
                            DateTime.Now.AddSeconds(expiresIn) :
                            retTokenData.TokenExpiration;

                    _tokenCache.AddOrUpdate(tokenUrl, retTokenData, (url, existing) => retTokenData);
                    _logger.LogDebug("Partner API [{MethodName}] Successfully generated new token for {UserName}", nameof(GenerateNewBearerToken), username);

                    return retTokenData;
                }
            }
        }

        [Trace]
        private void ResetTokenForUrl(string url)
        {
            _tokenCache.TryRemove(url, out _);
        }
    }
}