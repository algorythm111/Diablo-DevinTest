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

namespace EM.BusinessLogic.DomainServices
{
    public class PartnerAPIClient
    {
        private static readonly HttpClient httpClient = new HttpClient();



        public const int DEFAULT_MAX_RETRIES = 3;
        private const string BalanceAndPositionsApiUrlKey = "LS_BalanceAndPositions";
        private const string KeyExpiresIn = "expires_in";

        private Dictionary<string, string> _partnerDictionary { get; set; }
        private string _baseUrl { get; set; }
        private string _token { get; set; }
        private DateTime _tokenExpiration { get; set; }

        public PartnerAPIClient(Dictionary<string, string> partnerDictionary, int partnerId, int partnerCompanyId)
        {
            _partnerDictionary = partnerDictionary;
            _baseUrl = GetPartnerDictionaryKeyValue("LS_BaseURL");
        }

        /// <summary>
        /// Gets balance and position information for the specified account.
        /// </summary>
        /// <param name="accountNumber">The participant's account number to retrieve balance and positions for.</param>
        /// <param name="tickerSymbol">The company's ticker symbol.</param>
        /// <param name="token">Optional <see cref="CancellationToken"/> value used to cancel the asynchronous operation.</param>
        /// <exception cref="ArgumentException"><paramref name="accountNumber"/> is a <c>null</c> or empty <see cref="string"/>
        /// -or- <paramref name="tickerSymbol"/> is a <c>null</c> or empty <see cref="string"/>.</exception>
        /// <exception cref="HttpRequestException">The HTTP response was unsuccessful.</exception>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task<BalanceAndPositions> GetAccountBalanceAndPositionsAsync(string accountNumber,
            string tickerSymbol, CancellationToken token = default)
        {
            if (string.IsNullOrWhiteSpace(accountNumber)) {
                throw new ArgumentException("Account number is requried", nameof(accountNumber));
            }

            if (string.IsNullOrWhiteSpace(tickerSymbol)) {
                throw new ArgumentException("Ticker symbol is requried", nameof(tickerSymbol));
            }

            await RequestAndSetToken().ConfigureAwait(false);

            var uriBuilder = new UriBuilder(_baseUrl)
            {
                Path = string.Format(GetPartnerDictionaryKeyValue(BalanceAndPositionsApiUrlKey), accountNumber),
                Query = $"tickerSymbol={tickerSymbol}"
            };

            using (var request = new HttpRequestMessage(HttpMethod.Get, uriBuilder.ToString())) 
            using (var response = await SendHttpMessage(request, token).ConfigureAwait(false)) {
                response.EnsureSuccessStatusCode();
                return await ReadResponseStreamAsync<BalanceAndPositions>(response).ConfigureAwait(false);
            }
        }

        public async Task<List<DepositResponse>> SendDepositRequestAsync(string jsonRequest)
        {
            await RequestAndSetToken().ConfigureAwait(false);
            var sharesDepositUrl = GetPartnerDictionaryKeyValue("LS_SharesDepositUrl");
            string url = string.Format("{0}{1}", _baseUrl, sharesDepositUrl);
            using (HttpRequestMessage msg = new HttpRequestMessage(HttpMethod.Post, url))
            {
                msg.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                using (var response = await SendHttpMessage(msg, default).ConfigureAwait(false))
                {
                    response.EnsureSuccessStatusCode();
                    return await ReadResponseStreamAsync<List<DepositResponse>>(response);
                }
            }
        }

        public async Task<bool> SendRSSaleRequestAsync(string jsonRequest)
        {
            await RequestAndSetToken().ConfigureAwait(false);
            var rsSaleRequestsUrl = GetPartnerDictionaryKeyValue("LS_RSSaleRequestUrl");
            string url = string.Format("{0}{1}", _baseUrl, rsSaleRequestsUrl);
            using (HttpRequestMessage msg = new HttpRequestMessage(HttpMethod.Post, url))
            {
                msg.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                using (var response = await SendHttpMessage(msg, default).ConfigureAwait(false))
                {
                    return response.IsSuccessStatusCode;
                }
            }
        }

        public async Task<bool> SendUpdateLotsRequestAsync(string jsonRequest)
        {
            await RequestAndSetToken().ConfigureAwait(false);
            var updateLotsRequestUrl = GetPartnerDictionaryKeyValue("LS_UpdateLotsUrl");
            string url = string.Format("{0}{1}", _baseUrl, updateLotsRequestUrl);
            using (HttpRequestMessage msg = new HttpRequestMessage(new HttpMethod("PATCH"), url))
            {
                msg.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                using (var response = await SendHttpMessage(msg, default).ConfigureAwait(false))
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

        private async Task<HttpResponseMessage> SendHttpMessage(HttpRequestMessage request, CancellationToken token)
        {
            var authorization = new AuthenticationHeaderValue("Bearer", _token);
            return await SendHttpMessage(request, authorization, token);
        }

        private async Task<HttpResponseMessage> SendHttpMessage(HttpRequestMessage request, AuthenticationHeaderValue authHeader, CancellationToken token)
        {
            request.Headers.Authorization = authHeader;
            request.Headers.Accept.Clear();
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            // TODO Polly retry
            return await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token);
        }

        /// <summary>
        /// Reads the specified response message's content as a stream and returns the deserialized result.
        /// </summary>
        /// <typeparam name="TResult">The type of object contained in the response content.</typeparam>
        /// <param name="response">An <see cref="HttpResponseMessage"/> instance containing the content
        /// to read and deserialize.</param>
        /// <returns>The deserialized <typeparamref name="TResult"/> object.</returns>
        private static async Task<TResult> ReadResponseStreamAsync<TResult>(HttpResponseMessage response)
        {
            using (var stream = await response.Content.ReadAsStreamAsync()) 
            using (var reader = new StreamReader(stream)) 
            using (var jsonReader = new JsonTextReader(reader))
            { 
                var serializer = new JsonSerializer();
                return serializer.Deserialize<TResult>(jsonReader);
            }
        }

        private async Task RequestAndSetToken()
        {
            // Request new token if token is null or expired
            if (!string.IsNullOrEmpty(_token) && _tokenExpiration >= DateTime.Now)
            {
                return;
            }

            string username = GetPartnerDictionaryKeyValue("LS_RequestTokenUserName");
            string password = GetPartnerDictionaryKeyValue("LS_RequestTokenPassword");
            string tokenUrl = GetPartnerDictionaryKeyValue("LS_RequestTokenURL");
            string grantType = GetPartnerDictionaryKeyValue("LS_RequestTokenGrantType");
            string contentType = GetPartnerDictionaryKeyValue("LS_RequestTokenContentType");
            string tokenKeyName = GetPartnerDictionaryKeyValue("LS_RequestTokenKeyName");

            string key = $"{tokenUrl}_{username}_{password}";


            string url = string.Format("{0}{1}", _baseUrl, tokenUrl);
            using (HttpRequestMessage msg = new HttpRequestMessage(HttpMethod.Post, url))
            {
                var authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}")));
                msg.Content = new StringContent(string.Format("grant_type={0}", grantType), Encoding.UTF8, contentType);
                using (var response = await SendHttpMessage(msg, authorization, default).ConfigureAwait(false))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        resetTokenAndExpiration();
                        return;
                    }

                    var jsonResponse = await ReadResponseStreamAsync<Dictionary<string, string>>(response).ConfigureAwait(false);
                    if (jsonResponse == null)
                    {
                        resetTokenAndExpiration();
                        return;
                    }

                    _token = jsonResponse.TryGetValue(tokenKeyName, out string tokenValue) ? tokenValue : null;
                    _tokenExpiration = jsonResponse.TryGetValue(KeyExpiresIn, out string expIn) && int.TryParse(expIn, out int expiresIn) ?
                        DateTime.Now.AddSeconds(expiresIn) :
                        _tokenExpiration;
                }
            }

            void resetTokenAndExpiration()
            {
                _token = null;
                _tokenExpiration = DateTime.Now.AddDays(-1);
            }
        }
    }
}