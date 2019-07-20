using System;
using System.Collections.Generic;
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
        private Dictionary<string, string> PartnerDictionary { get; set; }
        private string BaseUrl { get; set; }
        private string Token { get; set; }
        public int APIMaxRetryCount { get; set; }
        public int PartnerId { get; set; }
        public int PartnerCompanyId { get; set; }

        public PartnerAPIClient(Dictionary<string, string> _partnerDictionary, int partnerId, int partnerCompanyId)
        {
            PartnerDictionary = _partnerDictionary;
            PartnerId = partnerId;
            PartnerCompanyId = partnerCompanyId;
            BaseUrl = GetPartnerDictionaryKeyValue("LS_BaseURL");
            var retryCount = 0;
            APIMaxRetryCount = (int.TryParse(GetPartnerDictionaryKeyValue("LS_APIMaxRetry"), out retryCount)) ? retryCount : 3;
        }

        public List<DepositResponse> SendDepositRequest(string jsonRequest, out HttpStatusCode statusCode)
        {
            RequestToken();
            var sharesDepositUrl = GetPartnerDictionaryKeyValue("LS_SharesDepositUrl");
            var depositResponse  = PostData<List<DepositResponse>>(BaseUrl, sharesDepositUrl, Token, jsonRequest, out statusCode);
            return depositResponse;
        }

        private string GetPartnerDictionaryKeyValue(string keyName)
        {
            string keyValue = string.Empty;

            if (PartnerDictionary != null
            && PartnerDictionary.ContainsKey(keyName)
            && !string.IsNullOrWhiteSpace(PartnerDictionary[keyName]))
            {
                keyValue = PartnerDictionary[keyName];
            }
            return keyValue;
        }

        private void RequestToken()
        {
            string accessToken  = string.Empty;
            string username     = GetPartnerDictionaryKeyValue("LS_RequestTokenUserName");
            string password     = GetPartnerDictionaryKeyValue("LS_RequestTokenPassword");
            string tokenUrl     = GetPartnerDictionaryKeyValue("LS_RequestTokenURL");
            string grantType    = GetPartnerDictionaryKeyValue("LS_RequestTokenGrantType");
            string contentType  = GetPartnerDictionaryKeyValue("LS_RequestTokenContentType");
            string tokenKeyName = GetPartnerDictionaryKeyValue("LS_RequestTokenKeyName");

            var authValue = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}")));
            var baseAddress = new Uri(BaseUrl);

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = baseAddress;
                client.DefaultRequestHeaders.Authorization = authValue;
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var response = client.PostAsync(tokenUrl, new StringContent(string.Format("grant_type={0}", grantType), Encoding.UTF8, contentType)).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync();
                    Dictionary<string, string> jsonResponse = JsonConvert.DeserializeObject<Dictionary<string, string>>(result.Result);
                    if (jsonResponse != null
                    && jsonResponse.ContainsKey(tokenKeyName)
                    && !string.IsNullOrWhiteSpace(jsonResponse[tokenKeyName]))
                    {
                        Token = jsonResponse[tokenKeyName];
                    }
                }
            }
        }

        private T PostData<T>(string baseUrl, string route, string token, string jsonRequest, out HttpStatusCode statusCode)
        {
            var authValue = new AuthenticationHeaderValue("Bearer", token);
            var baseAddress = new Uri(baseUrl);
            HttpClient client = new HttpClient();
            client.BaseAddress = baseAddress;
            client.DefaultRequestHeaders.Authorization = authValue;
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var response = client.PostAsync(route, new StringContent(jsonRequest, Encoding.UTF8, "application/json")).Result;
            var deserialized = ReadResponse<T>(response, out statusCode);
            return deserialized;
        }

        private T ReadResponse<T>(HttpResponseMessage response, out HttpStatusCode statusCode)
        {
            if (response == null)
            {
                throw new ArgumentNullException(nameof(response));
            }
            if (response.Content == null)
            {
                throw new NullReferenceException($"Object reference not set to an instance of an object (Object Name: {nameof(response.Content)}).");
            }
            string result = response.Content.ReadAsStringAsync().Result;
            if (response.StatusCode != HttpStatusCode.Accepted)
            {
            }

            T rehydrated = default(T);
            if (!string.IsNullOrWhiteSpace(result))
            {
                rehydrated = JsonConvert.DeserializeObject<T>(result);
            }
            statusCode = response.StatusCode;
            return rehydrated;
        }
    }
}
