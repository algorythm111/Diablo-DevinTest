using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using EM.DTO;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using RestSharp;

namespace EM.UI.MVC.Helpers
{
    public class API
    {
        private readonly string _token;
        private readonly string _baseURL;

        /// <summary>
        /// Initialize an API context. Your bearer token will automatically be read from cookies.
        /// </summary>
        /// <param name="apiBaseUrl"></param>
        /// <param name="bearerToken"></param>
        public API(string apiBaseUrl, string bearerToken)
        {
            _baseURL = apiBaseUrl;
            _token = bearerToken;
        }

        private async Task<MetaData<T>> ReadResponse<T>(HttpResponseMessage response) where T : class
        {
            string result = await response.Content.ReadAsStringAsync();
            if (response.StatusCode != HttpStatusCode.OK) return new MetaData<T> { StatusCode = response.StatusCode };
            var rehydrated = JsonConvert.DeserializeObject<MetaData<T>>(result);
            rehydrated.StatusCode = response.StatusCode;
            return rehydrated;
        }

        public async Task<MetaData<T>> PostDataAsync<T>(string route, List<KeyValuePair<string, string>> queryStringParams = null,
            List<KeyValuePair<string, string>> postValues = null, CancellationToken cancelToken = new CancellationToken()) where T : class
        {
            if (cancelToken.IsCancellationRequested) return new MetaData<T> { StatusCode = HttpStatusCode.NoContent };

            var client = BuildClient();
            var queriedRoute = route + BuildQueryString(queryStringParams);
            var postContent = new FormUrlEncodedContent(postValues ?? new List<KeyValuePair<string, string>>());
            var response = await client.PostAsync(queriedRoute, postContent, cancelToken);
            if (cancelToken.IsCancellationRequested) return new MetaData<T> { StatusCode = HttpStatusCode.NoContent };

            var result = await ReadResponse<T>(response);
            return result;
        }

        public async Task<MetaData<T>> PutDataAsync<T>(string route, List<KeyValuePair<string, string>> queryStringParams = null,
            List<KeyValuePair<string, string>> putValues = null, CancellationToken cancelToken = new CancellationToken()) where T : class
        {
            if (cancelToken.IsCancellationRequested) return new MetaData<T> { StatusCode = HttpStatusCode.NoContent };

            var client = BuildClient();
            var queriedRoute = route + BuildQueryString(queryStringParams);
            var putContent = new FormUrlEncodedContent(putValues ?? new List<KeyValuePair<string, string>>());
            var response = await client.PutAsync(queriedRoute, putContent, cancelToken);
            if (cancelToken.IsCancellationRequested) return new MetaData<T> { StatusCode = HttpStatusCode.NoContent };

            var result = await ReadResponse<T>(response);
            return result;
        }

        public async Task<MetaData<T>> GetDataAsync<T>(string route, List<KeyValuePair<string, string>> queryStringParams = null, 
            CancellationToken cancelToken = new CancellationToken()) where T : class
        {
            if (cancelToken.IsCancellationRequested) return new MetaData<T> { StatusCode = HttpStatusCode.NoContent };

            var client = BuildClient();
            var queriedRoute = route + BuildQueryString(queryStringParams);
            var response = await client.GetAsync(queriedRoute, cancelToken);
            if (cancelToken.IsCancellationRequested) return new MetaData<T> { StatusCode = HttpStatusCode.NoContent };

            var result = await ReadResponse<T>(response);
            return result;
        }

        public T PostData<T>(string route, List<KeyValuePair<string, string>> queryStringParams,
            List<KeyValuePair<string, string>> postValues, out HttpStatusCode statusCode) 
        {
            var client = BuildClient();
            var queriedRoute = route + BuildQueryString(queryStringParams);
            var postContent = new FormUrlEncodedContent(postValues ?? new List<KeyValuePair<string, string>>());
            var response = client.PostAsync(queriedRoute, postContent);
            string result = response.Result.Content.ReadAsStringAsync().Result;
            statusCode = response.Result.StatusCode;
            return JsonConvert.DeserializeObject<T>(result);
        }

        public TOut SharpPost<TOut>(string resource, string dto)
        {
            var client = new RestClient { BaseUrl = new Uri(_baseURL) };

            var request = new RestRequest(Method.POST) { Resource = resource, Timeout = 10000000 };
            request.AddHeader("Authorization", "Bearer " + _token);
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", dto, ParameterType.RequestBody);

            var httpResponse = client.Execute(request);

            var response = JsonConvert.DeserializeObject<TOut>(httpResponse.Content);

            return response;
        }

        public T PutData<T>(string route, List<KeyValuePair<string, string>> queryStringParams, List<KeyValuePair<string, string>> putValues,
            out HttpStatusCode statusCode) 
        {
            var client = BuildClient();
            var queriedRoute = route + BuildQueryString(queryStringParams);
            var putContent = new FormUrlEncodedContent(putValues ?? new List<KeyValuePair<string, string>>());
            var response = client.PutAsync(queriedRoute, putContent);
            string result = response.Result.Content.ReadAsStringAsync().Result;
            statusCode = response.Result.StatusCode;
            return JsonConvert.DeserializeObject<T>(result);
        }

        public T GetData<T>(string route, List<KeyValuePair<string, string>> queryStringParams, out HttpStatusCode statusCode)
        {
            var client = BuildClient();
            var queriedRoute = route + BuildQueryString(queryStringParams);
            var response = client.GetAsync(queriedRoute);
            string result = response.Result.Content.ReadAsStringAsync().Result;
            statusCode = response.Result.StatusCode;
            return JsonConvert.DeserializeObject<T>(result);
        }


        /// <summary>
        /// Use this to call the API when you expect data to come back. You will receive T directly, and the Http Status as an out param.
        /// Query strings are only supported with GET using this method. To use query strings with POST/PUT, use a different method.
        /// </summary>
        /// <typeparam name="T">The type returned by the API</typeparam>
        /// <param name="route">path relative to /api</param>
        /// <param name="method">GET/POST/PUT</param>
        /// <param name="statusCode">HTTP status code</param>
        /// <param name="parameters">Optional list of parameters.</param>
        /// <returns></returns>
        public T CallMethod<T>(string route, HttpMethod method, out HttpStatusCode statusCode, List<KeyValuePair<string, string>> parameters = null)
        {
            if (method == HttpMethod.Get)
            {
                return GetData<T>(route, parameters, out statusCode);
            }

            if (method == HttpMethod.Put)
            {
                return PutData<T>(route, null, parameters, out statusCode);
            }

            if (method == HttpMethod.Post)
            {
                return PostData<T>(route, null, parameters, out statusCode);
            }

            throw new ArgumentException(method + " is not supported");
        }

        /// <summary>
        /// use this to call the API when you don't care about return data. All you get is a HTTP status code.
        /// </summary>
        /// <param name="route">path relative to /api</param>
        /// <param name="method">GET/POST/PUT/DELETE</param>
        /// <param name="parameters">Optional list of parameters.</param>
        public HttpStatusCode CallMethod(string route, HttpMethod method, List<KeyValuePair<string, string>> parameters = null)
        {
            HttpStatusCode statusCode = HttpStatusCode.Unused;
            if (method == HttpMethod.Get)
            {
                GetData<string>(route, null, out statusCode);
            }

            if (method == HttpMethod.Put)
            {
                PutData<string>(route, null, parameters, out statusCode);
            }

            if (method == HttpMethod.Post)
            {
                PostData<string>(route, null, parameters, out statusCode);
            }

            if (statusCode == HttpStatusCode.Unused) throw new ArgumentException(method + " is not supported");
            return statusCode;
        }

        private string CreateAuthHeader(string token)
        {
            return "Bearer " + token;
        }

        private HttpClient BuildClient()
        {
            var client = new HttpClient {BaseAddress = new Uri(_baseURL)};
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            if (!string.IsNullOrEmpty(_token))
            {
                client.DefaultRequestHeaders.Add("Authorization", CreateAuthHeader(_token));
            }
            return client;
        }


        private string BuildQueryString(List<KeyValuePair<string, string>> queryStringParams)
        {
            if (queryStringParams == null) return "";
            if (queryStringParams.Count == 0) return "";

            var dictionary = queryStringParams.ToDictionary(keyItem => keyItem.Key, valueItem => valueItem.Value);

            var query = HttpUtility.ParseQueryString("");
            query.Add(dictionary.ToNameValueCollection());

            return "?" + query;
        }

    }
}