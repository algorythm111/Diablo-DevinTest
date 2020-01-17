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

namespace EM.BusinessLogic.DomainServices
{
    public class PartnerAPIClient
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly HttpClient httpClient = new HttpClient();
        private static readonly ConcurrentDictionary<string, TokenData> tokenCache = new ConcurrentDictionary<string, TokenData>();

        public const int DEFAULT_MAX_RETRIES = 3;
        public const int DEFAULT_RETRY_DELAY_SEC = 1;

        private const string BalanceAndPositionsApiUrlKey = "LS_BalanceAndPositions";
        private const string KeyExpiresIn = "expires_in";
        private const string BearerTokenPollyCtxKey = "bearer_token";

        private Dictionary<string, string> _partnerDictionary { get; set; }
        private string _baseUrl { get; set; }

        public PartnerAPIClient(Dictionary<string, string> partnerDictionary)
        {
            _partnerDictionary = partnerDictionary;
            _baseUrl = GetPartnerDictionaryKeyValue("LS_BaseURL");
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
        public async Task<BalanceAndPositions> GetAccountBalanceAndPositionsAsync(string accountNumber,
            string tickerSymbol, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(accountNumber)) {
                throw new ArgumentException("Account number is requried", nameof(accountNumber));
            }

            if (string.IsNullOrWhiteSpace(tickerSymbol)) {
                throw new ArgumentException("Ticker symbol is requried", nameof(tickerSymbol));
            }
            
            var uriBuilder = new UriBuilder(_baseUrl)
            {
                Path = string.Format(GetPartnerDictionaryKeyValue(BalanceAndPositionsApiUrlKey), accountNumber),
                Query = $"tickerSymbol={tickerSymbol}"
            };
            using (var response = await SendHttpMessage(HttpMethod.Get, uriBuilder.ToString(), cancellationToken).ConfigureAwait(false)) {
                response.EnsureSuccessStatusCode();
                return await ReadResponseStreamAsync<BalanceAndPositions>(response).ConfigureAwait(false);
            }
        }

        public async Task<List<DepositResponse>> SendDepositRequestAsync(SharesDepositRequests sharesDepositRequests)
        {
            if (sharesDepositRequests == null)
            {
                return null;
            }
            var sharesDepositUrl = GetPartnerDictionaryKeyValue("LS_SharesDepositUrl");
            string url = $"{_baseUrl}{sharesDepositUrl}";
            string serialized = JsonConvert.SerializeObject(sharesDepositRequests);
            using (var response = await SendHttpMessage(HttpMethod.Post, url, default, serialized).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                return await ReadResponseStreamAsync<List<DepositResponse>>(response).ConfigureAwait(false);
            }
        }

        public async Task<List<RSSaleResponse>> SendRSSaleRequestAsync(RSSaleRequests rsSaleRequests)
        {
            if (rsSaleRequests == null)
            {
                return null;
            }
            var rsSaleRequestsUrl = GetPartnerDictionaryKeyValue("LS_RSSaleRequestUrl");
            string url = $"{_baseUrl}{rsSaleRequestsUrl}";
            string serialized = JsonConvert.SerializeObject(rsSaleRequests);
            using (var response = await SendHttpMessage(HttpMethod.Post, url, default, serialized).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                return await ReadResponseStreamAsync<List<RSSaleResponse>>(response).ConfigureAwait(false);
            }
        }

        public async Task<bool> SendUpdateLotsRequestAsync(UpdateLotsRequests updLotsRequests)
        {
            if (updLotsRequests == null)
            {
                return false;
            }
            var updateLotsRequestUrl = GetPartnerDictionaryKeyValue("LS_UpdateLotsUrl");
            string url = $"{_baseUrl}{updateLotsRequestUrl}";
            string serialized = JsonConvert.SerializeObject(updLotsRequests);
            using (var response = await SendHttpMessage(new HttpMethod("PATCH"), url, default, serialized).ConfigureAwait(false))
            {
                return response.IsSuccessStatusCode;
            }
        }

        public async Task<List<AddLotResponse>> SendAddLotsRequestAsync(AddLotRequests addLotRequests)
        {
            if (addLotRequests == null)
            {
                return null;
            }
            var addLotRequestUrl = GetPartnerDictionaryKeyValue("LS_UpdateLotsUrl");
            string url = $"{_baseUrl}{addLotRequestUrl}";
            string serialized = JsonConvert.SerializeObject(addLotRequests);
            using (var response = await SendHttpMessage(HttpMethod.Post, url, default, serialized).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                return await ReadResponseStreamAsync<List<AddLotResponse>>(response).ConfigureAwait(false);
            }
        }

        public int GetMaxApiRetries()
        {
            return int.TryParse(GetPartnerDictionaryKeyValue("LS_APIMaxRetry"), out int retryCount) ? retryCount : DEFAULT_MAX_RETRIES;
        }

        private string GetPartnerDictionaryKeyValue(string keyName)
        {
            string keyValue = string.Empty;

            if (_partnerDictionary != null
            &&  _partnerDictionary.ContainsKey(keyName)
            &&  !string.IsNullOrWhiteSpace(_partnerDictionary[keyName]))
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
        /// <param name="requestBody"></param>
        /// <param name="contentType"></param>
        /// <param name="authHeader"></param>
        /// <param name="cancelToken"></param>
        /// <returns></returns>
        private async Task<HttpResponseMessage> SendHttpMessage(
            HttpMethod method,
            string url,
            CancellationToken cancelToken,
            string requestBody = null,
            string contentType = null,
            AuthenticationHeaderValue authHeader = null)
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
                        retryCount: Math.Max(2, maxRetries),        // at least 2 retries to account for first auth
                        sleepDurationProvider: (i) => TimeSpan.FromSeconds(DEFAULT_RETRY_DELAY_SEC * i),
                        onRetryAsync: async (outcome, _, ctx) =>
                        {
                            if (HttpStatusCode.Unauthorized == outcome.Result?.StatusCode)
                            {
                                var newTokenData = await GenerateNewBearerToken().ConfigureAwait(false);
                                ctx[BearerTokenPollyCtxKey] = newTokenData.Token;
                            }
                        });
            }
            else
            {
                apiRetryPolicy = HttpPolicyExtensions
                    .HandleTransientHttpError()
                    .WaitAndRetryAsync(
                        retryCount: maxRetries,
                        sleepDurationProvider: (i) => TimeSpan.FromSeconds(DEFAULT_RETRY_DELAY_SEC * i));
            }

            // execute request then capture results and unhandled exceptions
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
                            if (!string.IsNullOrEmpty(requestBody))
                            {
                                request.Content = new StringContent(requestBody, Encoding.UTF8, contentType ?? "application/json");
                            }
                            return await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cToken)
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
                    Log.Error($"Failed to send PartnerAPI message. Got exception:", pollyResponse.FinalException);
                    throw pollyResponse.FinalException;
                }
                Log.Error($"Failed to send PartnerAPI message. Got status code: {pollyResponse.Result?.StatusCode}");
            }

            return pollyResponse.Result;
        }

        /// <summary>
        /// Reads the specified response message's content as a stream and returns the deserialized result.
        /// This implementation helps to minimize memory footprint when reading large responses.
        /// </summary>
        /// <typeparam name="TResult">The type of object contained in the response content.</typeparam>
        /// <param name="response">An <see cref="HttpResponseMessage"/> instance containing the content
        /// to read and deserialize.</param>
        /// <returns>The deserialized <typeparamref name="TResult"/> object.</returns>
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

        private string GetTokenRequestUrl()
        {
            string tokenRequestPath = GetPartnerDictionaryKeyValue("LS_RequestTokenURL");
            return $"{_baseUrl}{tokenRequestPath}";
        }

        private TokenData GetBearerToken(string tokenUrl)
        {
            return tokenCache.TryGetValue(tokenUrl, out TokenData td) ? td : null;
        }

        private async Task<TokenData> GenerateNewBearerToken()
        {
            string tokenUrl = GetTokenRequestUrl();
            string username = GetPartnerDictionaryKeyValue("LS_RequestTokenUserName");
            string password = GetPartnerDictionaryKeyValue("LS_RequestTokenPassword");
            string grantType = GetPartnerDictionaryKeyValue("LS_RequestTokenGrantType");
            string contentType = GetPartnerDictionaryKeyValue("LS_RequestTokenContentType");
            string tokenKeyName = GetPartnerDictionaryKeyValue("LS_RequestTokenKeyName");

            using (HttpRequestMessage msg = new HttpRequestMessage(HttpMethod.Post, tokenUrl))
            {
                var authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}")));
                var content = $"grant_type={grantType}";
                using (var response = await SendHttpMessage(HttpMethod.Post, tokenUrl, default, content, contentType, authorization).ConfigureAwait(false))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        ResetTokenForUrl(tokenUrl);
                        return new TokenData();
                    }

                    var jsonResponse = await ReadResponseStreamAsync<Dictionary<string, string>>(response).ConfigureAwait(false);
                    if (jsonResponse == null)
                    {
                        ResetTokenForUrl(tokenUrl);
                        return new TokenData();
                    }

                    TokenData retTokenData = GetBearerToken(tokenUrl) ?? new TokenData();
                    retTokenData.Token = jsonResponse.TryGetValue(tokenKeyName, out string tokenValue) ? tokenValue : null;
                    retTokenData.TokenExpiration = jsonResponse.TryGetValue(KeyExpiresIn, out string expIn) && int.TryParse(expIn, out int expiresIn) ?
                            DateTime.Now.AddSeconds(expiresIn) :
                            retTokenData.TokenExpiration;

                    tokenCache.AddOrUpdate(tokenUrl, retTokenData, (url, existing) => retTokenData);
                    return retTokenData;
                }
            }
        }

        private void ResetTokenForUrl(string url)
        {
            tokenCache.TryRemove(url, out _);
        }

        private class TokenData
        {
            public string Token { get; set; }
            public DateTime TokenExpiration { get; set; }
        }
    }
}