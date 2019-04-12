using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using EM.Utilities.Extensions;
using Newtonsoft.Json;

namespace EM.Tests.Helpers
{
    public class API
    {
        private readonly string _baseURL;
        private readonly HttpClient _client;

        /// <summary>
        /// </summary>
        public API(string apiURL)
        {
            _baseURL = apiURL;
        }

        /// <summary>
        /// Use for local in memory testing
        /// </summary>
        /// <param name="client"></param>
        /// <param name="bearerToken"></param>
        public API(HttpClient client, string bearerToken)
        {
            _client = client;
            _client.DefaultRequestHeaders.Accept.Clear();
            _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            _client.DefaultRequestHeaders.Add("Authorization", CreateAuthHeader(bearerToken));
        }

        public T PostData<T>(string route, IDictionary<string, string> queryStringParams,
            Dictionary<string, string> postValues, out HttpStatusCode statusCode, string bearerToken) 
        {
            var client = _client ?? BuildClient(bearerToken);
            var queriedRoute = route + BuildQueryString(queryStringParams);
            var postContent = new FormUrlEncodedContent(postValues ?? new Dictionary<string, string>());
            var response = client.PostAsync(queriedRoute, postContent);
            string result = response.Result.Content.ReadAsStringAsync().Result;
            statusCode = response.Result.StatusCode;
            return JsonConvert.DeserializeObject<T>(result);
        }

        public T PutData<T>(string route, IDictionary<string, string> queryStringParams, Dictionary<string, string> putValues,
            out HttpStatusCode statusCode, string bearerToken) 
        {
            var client = _client ?? BuildClient(bearerToken);
            var queriedRoute = route + BuildQueryString(queryStringParams);
            var putContent = new FormUrlEncodedContent(putValues ?? new Dictionary<string, string>());
            var response = client.PutAsync(queriedRoute, putContent);
            string result = response.Result.Content.ReadAsStringAsync().Result;
            statusCode = response.Result.StatusCode;
            return JsonConvert.DeserializeObject<T>(result);
        }

        public T GetData<T>(string route, IDictionary<string, string> queryStringParams, out HttpStatusCode statusCode, string bearerToken)
        {
            var client = _client ?? BuildClient(bearerToken);
            var queriedRoute = route + BuildQueryString(queryStringParams);
            var response = client.GetAsync(queriedRoute);
            string result = response.Result.Content.ReadAsStringAsync().Result;
            statusCode = response.Result.StatusCode;
            return JsonConvert.DeserializeObject<T>(result);
        }
       

        private string CreateAuthHeader(string token)
        {
            return "Bearer " + token;
        }


        private HttpClient BuildClient(string bearerToken)
        {
            var client = new HttpClient { BaseAddress = new Uri(_baseURL) };
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Add("Authorization", CreateAuthHeader(bearerToken));
            return client;
        }

        private string BuildQueryString(IDictionary<string, string> queryStringParams)
        {
            if (queryStringParams == null) return "";
            if (queryStringParams.Count == 0) return "";

            var query = HttpUtility.ParseQueryString("");
            query.Add(queryStringParams.ToNameValueCollection());

            return "?" + query;
        }

    }
}