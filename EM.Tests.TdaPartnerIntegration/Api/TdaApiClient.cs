using AutoMapper;
using EM.DTO;
using EM.Entities.Results;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.WebApi;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using PartnerApi.DTO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace EM.Tests.TdaPartnerIntegration.Api
{
    public class TdaApiClient : IDisposable
    {
        private HttpClient client;
        private HttpClientHandler httpClientHandler;
        private DelegatingHandler loggingHandler;
        private JsonSerializerSettings jsonSerializerSettings;

        public TdaApiClient()
        {
            jsonSerializerSettings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                DateFormatHandling = DateFormatHandling.IsoDateFormat
            };

            httpClientHandler = new HttpClientHandler()
            {
                AllowAutoRedirect = false
            };

            loggingHandler = new WebApiClient.LoggingHandler(httpClientHandler);

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls12;

            client = new HttpClient(loggingHandler)
            {
                BaseAddress = new Uri(EnvironmentManager.Instance.BaseApiUrl),
                Timeout = TimeSpan.FromMinutes(2),
            };
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }


        public void Dispose()
        {
            client.Dispose();
            loggingHandler.Dispose();
            httpClientHandler.Dispose();
        }

        private void EnsureSuccessStatusCode(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                string content = "";
                try
                {
                    content = response.Content.ReadAsStringAsync().Result;
                }
                catch (System.Exception)
                {
                    // Ignore any exception.
                }

                int statusCode = (int) response.StatusCode;
                string statusCodeDescription = HttpWorkerRequest.GetStatusDescription(statusCode);
                string message = null;
                if (!string.IsNullOrEmpty(content) && statusCode <= 400)
                {
                    message = content.Truncate(1024, "...");
                }

                throw new ApiRequestException(message, response.RequestMessage.RequestUri.AbsolutePath, statusCode);
            }
        }

        private UnsuccessfulApiResponse UnsuccessfulStatusCodeHandler(HttpResponseMessage response)
        {
            var unsuccessfulResponse = new UnsuccessfulApiResponse();

            if (!response.IsSuccessStatusCode)
            {
                string content = "";
                try
                {
                    content = response.Content.ReadAsStringAsync().Result;
                }
                catch (System.Exception)
                {
                    // Ignore any exception.
                }

                int statusCode = (int) response.StatusCode;
                string statusCodeDescription = HttpWorkerRequest.GetStatusDescription(statusCode);

                unsuccessfulResponse.StatusCode = statusCode;
                unsuccessfulResponse.ReasonPhrase = statusCodeDescription;
                unsuccessfulResponse.Errors = JsonConvert.DeserializeObject<Dictionary<string, string[]>>(content);
            }

            return unsuccessfulResponse;
        }

        private ResultType GetApiCallResponseContent<ResultType, ResultDTOType>(HttpResponseMessage response)
            where ResultType : class
            where ResultDTOType : class
        {
            ResultDTOType responseResult;
            if (typeof(IList).IsAssignableFrom(typeof(ResultDTOType)) ||
                typeof(IDictionary).IsAssignableFrom(typeof(ResultDTOType)))
            {
                responseResult = response.Content.ReadAsAsync<MetaData<ResultDTOType>>().Result.Data;
            }
            else
            {
                responseResult = response.Content.ReadAsAsync<ResultDTOType>().Result;
            }

            if (typeof(ResultDTOType) == typeof(ResultType))
            {
                return responseResult as ResultType;
            }
            else
            {
                return Mapper.Map<ResultType>(responseResult);
            }
        }

        private HttpContent SerializeToJson<T>(T value)
        {
            var json = JsonConvert.SerializeObject(value, jsonSerializerSettings);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }

        private ResultDTOType MakeApiCall<ResultDTOType, EntityDTOType>(HttpMethod method, string path,
            EntityDTOType value)
            where ResultDTOType : class
        {
            var request = new HttpRequestMessage(method, path)
            {
                Content = SerializeToJson(value)
            };
            HttpResponseMessage response = client.SendAsync(request).Result;
            EnsureSuccessStatusCode(response);
            return response.Content.ReadAsAsync<ResultDTOType>().Result;
        }

        private UnsuccessfulApiResponse MakeApiCallWithDifferentStatusCodes<EntityDTOType>(HttpMethod method,
            string path,
            EntityDTOType value)
        {
            var request = new HttpRequestMessage(method, path)
            {
                Content = SerializeToJson(value)
            };
            HttpResponseMessage response = client.SendAsync(request).Result;
            return UnsuccessfulStatusCodeHandler(response);
        }

        private ResultType MakeApiCall<ResultType>(HttpMethod method, string path, string payload = null)
        {
            var request = new HttpRequestMessage(method, path);
            if (payload != null)
            {
                request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
            }

            HttpResponseMessage response = client.SendAsync(request).Result;
            EnsureSuccessStatusCode(response);
            return response.Content.ReadAsAsync<ResultType>().Result;
        }

        public void Authorize()
        {
            var accessToken = GetToken().Result;

            client.DefaultRequestHeaders.Remove("Authorization");
            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + accessToken);
        }

        public void ClearAuthorization()
        {
            client.DefaultRequestHeaders.Remove("Authorization");
        }

        public SaveResult IsIdentityServerRunning()
        {
            string path = "/IdentityServer/.well-known/openid-configuration";
            return MakeApiCall<SaveResult>(HttpMethod.Get, path);
        }

        /// <summary>Gets the content of a POST response message. </summary>
        /// <returns>The access token of the POST response message.</returns>
        public async Task<string> GetToken()
        {
            string loginPath = "/IdentityServer/connect/token";
            string clientSecret = EnvironmentManager.Instance.TestingEnvironment.ClientSecret;

            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("client_id", "partnerApiTda"),
                new KeyValuePair<string, string>("client_secret", clientSecret),
                new KeyValuePair<string, string>("grant_type", "client_credentials"),
                new KeyValuePair<string, string>("scope", "partnerApi"),
            });
            HttpResponseMessage tokenPostResponse = client.PostAsync(loginPath, content).Result;
            if (tokenPostResponse.StatusCode != HttpStatusCode.OK)
            {
                throw new Exception(
                    $"Access token request failure: POST request to {loginPath} returned status code {tokenPostResponse.StatusCode}");
            }

            string json = await tokenPostResponse.Content.ReadAsStringAsync();
            JObject accessToken = JsonConvert.DeserializeObject<JObject>(json);
            var token = accessToken["access_token"].ToString();
            if (token == null)
            {
                throw new Exception("Access token failure: response with an access token is empty");
            }

            return token;
        }

        public AuthResponse RequestTwoFactorShortToken(EquityHolderIdentifier equityHolderIdentifier)
        {
            string path = "/Partner/Api/Account/requestTwoFactorToken?api-version=1.0";

            return MakeApiCall<AuthResponse, EquityHolderIdentifier>(HttpMethod.Post, path, equityHolderIdentifier);
        }

        public UnsuccessfulApiResponse RequestTwoFactorShortTokenWithDifferentStatusCodes(
            EquityHolderIdentifier equityHolderIdentifier)
        {
            string path = "/Partner/Api/Account/requestTwoFactorToken?api-version=1.0";
            return MakeApiCallWithDifferentStatusCodes(HttpMethod.Post, path,
                equityHolderIdentifier);
        }

        public AuthResponse TwoFactorParticipantAuth(TwoFactorAuthAssertion twoFactorAuthBody)
        {
            string path = "/Partner/Api/Account/TwoFactorParticipantAuth?api-version=1.0";

            return MakeApiCall<AuthResponse, TwoFactorAuthAssertion>(HttpMethod.Post, path, twoFactorAuthBody);
        }

        public UnsuccessfulApiResponse TwoFactorParticipantAuthWithDifferentStatusCodes(
            TwoFactorAuthAssertion twoFactorAuthBody)
        {
            string path = "/Partner/Api/Account/TwoFactorParticipantAuth?api-version=1.0";
            return MakeApiCallWithDifferentStatusCodes(HttpMethod.Post, path,
                twoFactorAuthBody);
        }


        /// <summary>
        /// Makes three similar API calls to get the token status changed to MaxAttemptsReached
        /// </summary>
        public void ChangeTwoFactorTokenStatusToMaxAttemptsReached(TwoFactorAuthAssertion twoFactorAuthBody)
        {
            string path = "/Partner/Api/Account/TwoFactorParticipantAuth?api-version=1.0";
            for (int i = 0; i < 3; i++)
            {
                MakeApiCall<AuthResponse, TwoFactorAuthAssertion>(HttpMethod.Post, path, twoFactorAuthBody);
            }
             
        }

        public AuthResponse ParticipantAuth(AuthAssertion participantAuthBody)
        {
            string path = "/Partner/Api/Account/ParticipantAuth?api-version=1.0";

            return MakeApiCall<AuthResponse, AuthAssertion>(HttpMethod.Post, path, participantAuthBody);
        }

        public UnsuccessfulApiResponse ParticipantAuthWithDifferentStatusCodes(
            AuthAssertion participantAuthBody)
        {
            string path = "/Partner/Api/Account/ParticipantAuth?api-version=1.0";
            return MakeApiCallWithDifferentStatusCodes(HttpMethod.Post, path,
                participantAuthBody);
        }

        public AuthResponse ParticipantEnable(EquityHolderEnable participantEnableBody)
        {
            string path = "/Partner/Api/Account/ParticipantEnable?api-version=1.0";
            return MakeApiCall<AuthResponse, EquityHolderEnable>(HttpMethod.Put, path, participantEnableBody);
        }

        public UnsuccessfulApiResponse ParticipantEnableWithDifferentStatusCodes(EquityHolderEnable participantEnableBody)
        {
            string path = "/Partner/Api/Account/ParticipantEnable?api-version=1.0";
            return MakeApiCallWithDifferentStatusCodes(HttpMethod.Put, path,
                participantEnableBody);
        }
    }
}