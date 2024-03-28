using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using EM.DTO;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using RestSharp;
using Serilog;

namespace EM.UI.MVC.Helpers
{
    public class API
    {
        private static readonly string[] AffinityCookieNames = { "ApplicationGatewayAffinity", "ApplicationGatewayAffinityCORS" };
        private readonly string _token;
        private readonly string _baseURL;
        private readonly CookieContainer _affinityCookies;
        private readonly ILogger _logger = Log.Logger.ForContext<API>();


        /// <summary>
        /// Initialize an API context. Your bearer token will automatically be read from cookies.
        /// </summary>
        /// <param name="apiBaseUrl"></param>
        /// <param name="bearerToken"></param>
        /// <param name="cookies"></param>
        public API(string apiBaseUrl, string bearerToken, HttpCookieCollection cookies)
        {
            _baseURL = apiBaseUrl;
            _token = bearerToken;
            _affinityCookies = GetAffinityCookies(new Uri(apiBaseUrl), cookies);
        }

        [Transaction]
        public async Task<MetaData<T>> PostDataAsync<T>(string route, List<KeyValuePair<string, string>> queryStringParams = null,
            List<KeyValuePair<string, string>> postValues = null, CancellationToken cancelToken = new CancellationToken()) where T : class
        {
            if (cancelToken.IsCancellationRequested) return new MetaData<T> { StatusCode = HttpStatusCode.NoContent };

            var queriedRoute = route + BuildQueryString(queryStringParams);
            using (var postContent = new FormUrlEncodedContent(postValues ?? new List<KeyValuePair<string, string>>()))
            using (var response = await EmServicesHttpClient.SendAsync(HttpMethod.Post, this._baseURL, queriedRoute, this._token, postContent, _affinityCookies, cancelToken).ConfigureAwait(false))
            {
                if (cancelToken.IsCancellationRequested) return new MetaData<T> { StatusCode = HttpStatusCode.NoContent };
                var result = await EmServicesHttpClient.ReadResponseStreamAsync<T>(response).ConfigureAwait(false);
                return result;
            }
        }

        [Transaction]
        public async Task<MetaData<T>> PutDataAsync<T>(string route, List<KeyValuePair<string, string>> queryStringParams = null,
            List<KeyValuePair<string, string>> putValues = null, CancellationToken cancelToken = new CancellationToken()) where T : class
        {
            if (cancelToken.IsCancellationRequested) return new MetaData<T> { StatusCode = HttpStatusCode.NoContent };

            var queriedRoute = route + BuildQueryString(queryStringParams);
            using (var putContent = new FormUrlEncodedContent(putValues ?? new List<KeyValuePair<string, string>>()))
            using (var response = await EmServicesHttpClient.SendAsync(HttpMethod.Put, this._baseURL, queriedRoute, this._token, putContent, _affinityCookies, cancelToken).ConfigureAwait(false))
            {
                if (cancelToken.IsCancellationRequested) return new MetaData<T> { StatusCode = HttpStatusCode.NoContent };
                var result = await EmServicesHttpClient.ReadResponseStreamAsync<T>(response).ConfigureAwait(false);
                return result;
            }
        }

        [Transaction]
        public async Task<MetaData<T>> GetDataAsync<T>(string route, List<KeyValuePair<string, string>> queryStringParams = null, 
            CancellationToken cancelToken = new CancellationToken()) where T : class
        {
            if (cancelToken.IsCancellationRequested) return new MetaData<T> { StatusCode = HttpStatusCode.NoContent };

            var queriedRoute = route + BuildQueryString(queryStringParams);
            using (var response = await EmServicesHttpClient.SendAsync(HttpMethod.Get, this._baseURL, queriedRoute, this._token, null, _affinityCookies, cancelToken).ConfigureAwait(false))
            {
                if (cancelToken.IsCancellationRequested) return new MetaData<T> { StatusCode = HttpStatusCode.NoContent };
                var result = await EmServicesHttpClient.ReadResponseStreamAsync<T>(response).ConfigureAwait(false);
                return result;
            }
        }

        [Transaction]
        public T PostData<T>(string route, List<KeyValuePair<string, string>> queryStringParams,
            List<KeyValuePair<string, string>> postValues, out HttpStatusCode statusCode) 
        {
            var queriedRoute = route + BuildQueryString(queryStringParams);
            using (var postContent = new FormUrlEncodedContent(postValues ?? new List<KeyValuePair<string, string>>()))
            {
                var respTask = EmServicesHttpClient.SendAsync(HttpMethod.Post, this._baseURL, queriedRoute, this._token, postContent, _affinityCookies).ConfigureAwait(false);
                using (var response = respTask.GetAwaiter().GetResult())
                {
                    var resultTask = EmServicesHttpClient.ReadResponseStreamNoMetaDataAsync<T>(response).ConfigureAwait(false);
                    (T result, HttpStatusCode code) = resultTask.GetAwaiter().GetResult();
                    statusCode = code;
                    return result;
                }
            }
        }

        [Transaction]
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

        [Transaction]
        public T PutData<T>(string route, List<KeyValuePair<string, string>> queryStringParams, List<KeyValuePair<string, string>> putValues,
            out HttpStatusCode statusCode) 
        {
            var queriedRoute = route + BuildQueryString(queryStringParams);
            using (var putContent = new FormUrlEncodedContent(putValues ?? new List<KeyValuePair<string, string>>()))
            {
                var respTask = EmServicesHttpClient.SendAsync(HttpMethod.Put, this._baseURL, queriedRoute, this._token, putContent, _affinityCookies).ConfigureAwait(false);
                using (var response = respTask.GetAwaiter().GetResult())
                {
                    var resultTask = EmServicesHttpClient.ReadResponseStreamNoMetaDataAsync<T>(response).ConfigureAwait(false);
                    (T result, HttpStatusCode code) = resultTask.GetAwaiter().GetResult();
                    statusCode = code;
                    return result;
                }
            }
        }

        [Transaction]
        public T GetData<T>(string route, List<KeyValuePair<string, string>> queryStringParams, out HttpStatusCode statusCode)
        {
            var queriedRoute = route + BuildQueryString(queryStringParams);
            var respTask = EmServicesHttpClient.SendAsync(HttpMethod.Get, this._baseURL, queriedRoute, this._token, null, _affinityCookies).ConfigureAwait(false);
            using (var response = respTask.GetAwaiter().GetResult())
            {
                var resultTask = EmServicesHttpClient.ReadResponseStreamNoMetaDataAsync<T>(response).ConfigureAwait(false);
                (T result, HttpStatusCode code) = resultTask.GetAwaiter().GetResult();
                statusCode = code;
                return result;
            }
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
        [Transaction]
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
        [Transaction]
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

        [Trace]
        private string BuildQueryString(List<KeyValuePair<string, string>> queryStringParams)
        {
            if (queryStringParams == null) return "";
            if (queryStringParams.Count == 0) return "";

            var dictionary = queryStringParams.ToDictionary(keyItem => keyItem.Key, valueItem => valueItem.Value);

            var query = HttpUtility.ParseQueryString("");
            query.Add(dictionary.ToNameValueCollection());

            return "?" + query;
        }

        [Trace]
        private CookieContainer GetAffinityCookies(Uri uri, HttpCookieCollection cookies)
        {
            var cookieContainer = new CookieContainer();

            foreach (var cookieName in AffinityCookieNames)
            {
                try
                {
                    var cookie = cookies.AllKeys.Contains(cookieName) ? cookies[cookieName] : null;
                    if (cookie != null)
                    {
                        cookieContainer.Add(uri, new Cookie { Name = cookie.Name, Value = cookie.Value });
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(ex, "Error while copying affinity cookie {CookieName}", cookieName);
                }
            }

            _logger.Debug("Affinity cookies: {AffinityCookies}", cookieContainer.GetCookieHeader(uri));

            return cookieContainer;
        }
    }
}