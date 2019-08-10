using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using EM.BusinessLogic.LongShares;

namespace EM.BusinessLogic.DomainServices
{
    public class PartnerAPIClient
    {
        private const string KeyExpiresIn = "expires_in";
        private readonly static HttpClient httpClient = new HttpClient();
        private Dictionary<string, string> _partnerDictionary { get; set; }
        private string _baseUrl { get; set; }
        private string _token { get; set; }
        private DateTime _tokenExpiration { get; set; }
        public int _apiMaxRetryCount { get; set; }
        public int _partnerId { get; set; }
        public int _partnerCompanyId { get; set; }

        public PartnerAPIClient(Dictionary<string, string> partnerDictionary, int partnerId, int partnerCompanyId)
        {
            _partnerDictionary = partnerDictionary;
            _partnerId = partnerId;
            _partnerCompanyId = partnerCompanyId;
            _baseUrl = GetPartnerDictionaryKeyValue("LS_BaseURL");
            var retryCount = 0;
            _apiMaxRetryCount = (int.TryParse(GetPartnerDictionaryKeyValue("LS_APIMaxRetry"), out retryCount)) ? retryCount : 3;
        }

        public async Task<T> SendDepositRequestAsync<T>(string jsonRequest)
        {
            await RequestToken();
            var sharesDepositUrl = GetPartnerDictionaryKeyValue("LS_SharesDepositUrl");
            string url = string.Format("{0}{1}", _baseUrl, sharesDepositUrl);
            using (HttpRequestMessage msg = new HttpRequestMessage(HttpMethod.Post, url))
            {
                msg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
                msg.Headers.Accept.Clear();
                msg.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                msg.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                using (var response = await httpClient.SendAsync(msg, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false))
                {
                    using (Stream responseStream = response.Content.ReadAsStreamAsync().Result)
                    using (StreamReader sr = new StreamReader(responseStream))
                    using (JsonReader jr = new JsonTextReader(sr))
                    {
                        JsonSerializer serializer = new JsonSerializer();
                        var deserializedResponse = serializer.Deserialize<T>(jr);
                        return deserializedResponse;
                    }
                }
            }
        }

        public async Task<bool> SendRSSaleRequestAsync(string jsonRequest)
        {
            await RequestToken();
            var rsSaleRequestsUrl = GetPartnerDictionaryKeyValue("LS_RSSaleRequestUrl");
            string url = string.Format("{0}{1}", _baseUrl, rsSaleRequestsUrl);
            using (HttpRequestMessage msg = new HttpRequestMessage(HttpMethod.Post, url))
            {
                msg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
                msg.Headers.Accept.Clear();
                msg.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                msg.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                using (var response = await httpClient.SendAsync(msg, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false))
                {
                    if (response.StatusCode == HttpStatusCode.OK
                    ||  response.StatusCode == HttpStatusCode.Accepted)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public async Task<T> SendUpdateLotsRequestAsync<T>(string jsonRequest)
        {
            await RequestToken();
            var updateLotsRequestUrl = GetPartnerDictionaryKeyValue("LS_UpdateLotsUrl");
            string url = string.Format("{0}{1}", _baseUrl, updateLotsRequestUrl);
            using (HttpRequestMessage msg = new HttpRequestMessage(new HttpMethod("PATCH"), url))
            {
                msg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
                msg.Headers.Accept.Clear();
                msg.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                msg.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                using (var response = await httpClient.SendAsync(msg, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false))
                {
                    using (Stream responseStream = response.Content.ReadAsStreamAsync().Result)
                    using (StreamReader sr = new StreamReader(responseStream))
                    using (JsonReader jr = new JsonTextReader(sr))
                    {
                        JsonSerializer serializer = new JsonSerializer();
                        var deserializedResponse = serializer.Deserialize<T>(jr);
                        return deserializedResponse;
                    }
                }
            }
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

        private async Task RequestToken()
        {
            // Request new token if token is null or expired
            if (string.IsNullOrEmpty(_token) || _tokenExpiration < DateTime.Now)
            {
                string accessToken = string.Empty;
                string username = GetPartnerDictionaryKeyValue("LS_RequestTokenUserName");
                string password = GetPartnerDictionaryKeyValue("LS_RequestTokenPassword");
                string tokenUrl = GetPartnerDictionaryKeyValue("LS_RequestTokenURL");
                string grantType = GetPartnerDictionaryKeyValue("LS_RequestTokenGrantType");
                string contentType = GetPartnerDictionaryKeyValue("LS_RequestTokenContentType");
                string tokenKeyName = GetPartnerDictionaryKeyValue("LS_RequestTokenKeyName");

                string url = string.Format("{0}{1}", _baseUrl, tokenUrl);
                using (HttpRequestMessage msg = new HttpRequestMessage(HttpMethod.Post, url))
                {
                    msg.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}")));
                    msg.Headers.Accept.Clear();
                    msg.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    msg.Content = new StringContent(string.Format("grant_type={0}", grantType), Encoding.UTF8, contentType);
                    using (var response = await httpClient.SendAsync(msg, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false))
                    {
                        using (Stream responseStream = response.Content.ReadAsStreamAsync().Result)
                        using (StreamReader sr = new StreamReader(responseStream))
                        using (JsonReader jr = new JsonTextReader(sr))
                        {
                            JsonSerializer serializer = new JsonSerializer();
                            var jsonResponse = serializer.Deserialize<Dictionary<string, string>>(jr);
                            if (jsonResponse != null)
                            {
                                if (jsonResponse.ContainsKey(tokenKeyName)
                                && !string.IsNullOrWhiteSpace(jsonResponse[tokenKeyName]))
                                {
                                    _token = jsonResponse[tokenKeyName];
                                }

                                if (jsonResponse.ContainsKey(KeyExpiresIn)
                                && !string.IsNullOrWhiteSpace(jsonResponse[KeyExpiresIn]))
                                {
                                    var secondsToLive = int.Parse(jsonResponse[KeyExpiresIn]);
                                    _tokenExpiration = DateTime.Now.AddSeconds(secondsToLive);
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
