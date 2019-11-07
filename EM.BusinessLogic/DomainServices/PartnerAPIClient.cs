using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using Newtonsoft.Json;
using EM.BusinessLogic.LongShares;
using System.Collections.Concurrent;
using System.Net;
using Polly;

namespace EM.BusinessLogic.DomainServices
{
    public class PartnerAPIClient
    {
        private static readonly HttpClient httpClient = new HttpClient();
        private static readonly ConcurrentDictionary<string, TokenData> tokenCache = new ConcurrentDictionary<string, TokenData>();
        private static readonly HashSet<HttpStatusCode> httpCodesToRetry = new HashSet<HttpStatusCode>()
        {
            HttpStatusCode.RequestTimeout,       // 408
            HttpStatusCode.InternalServerError,  // 500
            HttpStatusCode.BadGateway,           // 502
            HttpStatusCode.ServiceUnavailable,   // 503
            HttpStatusCode.GatewayTimeout        // 504
        };

        public const int DEFAULT_MAX_RETRIES = 3;
        public const int DEFAULT_RETRY_DELAY_SEC = 1;

        private const string BalanceAndPositionsApiUrlKey = "LS_BalanceAndPositions";
        private const string KeyExpiresIn = "expires_in";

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
            var td = await GetBearerToken().ConfigureAwait(false);
            using (var request = new HttpRequestMessage(HttpMethod.Get, uriBuilder.ToString())) 
            using (var response = await SendHttpMessage(request, td.Token, cancellationToken).ConfigureAwait(false)) {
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
            var td = await GetBearerToken().ConfigureAwait(false);
            var sharesDepositUrl = GetPartnerDictionaryKeyValue("LS_SharesDepositUrl");
            string url = $"{_baseUrl}{sharesDepositUrl}";
            string jsonRequest = JsonConvert.SerializeObject(sharesDepositRequests);
            using (HttpRequestMessage msg = new HttpRequestMessage(HttpMethod.Post, url))
            {
                msg.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                using (var response = await SendHttpMessage(msg, td.Token, default).ConfigureAwait(false))
                {
                    response.EnsureSuccessStatusCode();
                    return await ReadResponseStreamAsync<List<DepositResponse>>(response).ConfigureAwait(false);
                }
            }
        }

        public async Task<bool> SendRSSaleRequestAsync(RSSaleRequests rsSaleRequests)
        {
            if (rsSaleRequests == null)
            {
                return false;
            }
            var td = await GetBearerToken().ConfigureAwait(false);
            var rsSaleRequestsUrl = GetPartnerDictionaryKeyValue("LS_RSSaleRequestUrl");
            string url = $"{_baseUrl}{rsSaleRequestsUrl}";
            string jsonRequest = JsonConvert.SerializeObject(rsSaleRequests);
            using (HttpRequestMessage msg = new HttpRequestMessage(HttpMethod.Post, url))
            {
                msg.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                using (var response = await SendHttpMessage(msg, td.Token, default).ConfigureAwait(false))
                {
                    return response.IsSuccessStatusCode;
                }
            }
        }

        public async Task<bool> SendUpdateLotsRequestAsync(UpdateLotsRequests updLotsRequests)
        {
            if (updLotsRequests == null)
            {
                return false;
            }
            var td = await GetBearerToken().ConfigureAwait(false);
            var updateLotsRequestUrl = GetPartnerDictionaryKeyValue("LS_UpdateLotsUrl");
            string url = $"{_baseUrl}{updateLotsRequestUrl}";
            string jsonRequest = JsonConvert.SerializeObject(updLotsRequests);
            using (HttpRequestMessage msg = new HttpRequestMessage(new HttpMethod("PATCH"), url))
            {
                msg.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                using (var response = await SendHttpMessage(msg, td.Token, default).ConfigureAwait(false))
                {
                    return response.IsSuccessStatusCode;
                }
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

        private async Task<HttpResponseMessage> SendHttpMessage(HttpRequestMessage request, string bearerToken, CancellationToken cancellationToken)
        {
            var authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
            return await SendHttpMessage(request, authorization, cancellationToken).ConfigureAwait(false);
        }

        private async Task<HttpResponseMessage> SendHttpMessage(HttpRequestMessage request, AuthenticationHeaderValue authHeader, CancellationToken cancelToken)
        {
            request.Headers.Authorization = authHeader;
            request.Headers.Accept.Clear();
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var response = await Policy.Handle<HttpRequestException>()
                .OrResult<HttpResponseMessage>(r => httpCodesToRetry.Contains(r.StatusCode))
                .WaitAndRetryAsync(DEFAULT_MAX_RETRIES, (i) => TimeSpan.FromSeconds(DEFAULT_RETRY_DELAY_SEC * i))
                .ExecuteAsync(async (cToken) =>
                {
                    return await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cToken)
                        .ConfigureAwait(false);
                }, cancelToken)
                .ConfigureAwait(false);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                var tokenUrl = GetTokenRequestUrl();
                ResetTokenForUrl(tokenUrl);
            }

            return response;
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

        private async Task<TokenData> GetBearerToken()
        {
            string tokenUrl = GetTokenRequestUrl();

            // return existing token if we think its valid
            if (tokenCache.TryGetValue(tokenUrl, out TokenData td) &&
                !string.IsNullOrEmpty(td.Token) && td.TokenExpiration >= DateTime.Now)
            {
                return td;
            }

            // Request new token if token is null or expired
            string username = GetPartnerDictionaryKeyValue("LS_RequestTokenUserName");
            string password = GetPartnerDictionaryKeyValue("LS_RequestTokenPassword");
            string grantType = GetPartnerDictionaryKeyValue("LS_RequestTokenGrantType");
            string contentType = GetPartnerDictionaryKeyValue("LS_RequestTokenContentType");
            string tokenKeyName = GetPartnerDictionaryKeyValue("LS_RequestTokenKeyName");

            using (HttpRequestMessage msg = new HttpRequestMessage(HttpMethod.Post, tokenUrl))
            {
                var authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}")));
                msg.Content = new StringContent($"grant_type={grantType}", Encoding.UTF8, contentType);
                using (var response = await SendHttpMessage(msg, authorization, default).ConfigureAwait(false))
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

                    TokenData retTokenData = td ?? new TokenData();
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