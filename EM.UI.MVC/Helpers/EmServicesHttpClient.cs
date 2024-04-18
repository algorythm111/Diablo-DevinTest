using EM.DTO;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Serilog;

namespace EM.UI.MVC.Helpers
{
    public static class EmServicesHttpClient
    {
        private static ILogger Logger => Log.Logger.ForContext(typeof(EmServicesHttpClient));
        
        [Trace]
        private static HttpClient GetSingletonHttpClient()
        {
            // Setting UseCookies to false here allows to send different cookies for different requests withing the same HttpClient instance
            var handler = new HttpClientHandler { UseCookies = false };
            var client = HttpClientFactory.Create(handler);

            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        private static readonly HttpClient httpClient = GetSingletonHttpClient();

        /// <summary>
        /// Reads the specified response message's content as a stream and returns the deserialized result.
        /// This implementation helps to minimize memory footprint when reading large responses.
        /// </summary>
        /// <typeparam name="TResult">The type of object contained in the response content.</typeparam>
        /// <param name="response">An <see cref="HttpResponseMessage"/> instance containing the content
        /// to read and deserialize.</param>
        /// <returns>The deserialized <typeparamref name="TResult"/> object wrapped in MetaData.</returns>
        [Transaction]
        public static async Task<MetaData<TResult>> ReadResponseStreamAsync<TResult>(HttpResponseMessage response) where TResult : class
        {
            // Cant use IsStatusCodeSuccessful because callers expected different results for differet 2xx codes
            if (response.StatusCode != HttpStatusCode.OK) {
                return new MetaData<TResult> { StatusCode = response.StatusCode };
            }

            using (var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
            using (var reader = new StreamReader(stream))
            using (var jsonReader = new JsonTextReader(reader))
            {
                var serializer = new JsonSerializer();
                var rehydrated = serializer.Deserialize<MetaData<TResult>>(jsonReader);
                rehydrated.StatusCode = response.StatusCode;
                return rehydrated;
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
        [Transaction]
        public static async Task<(TResult result, HttpStatusCode statusCode)> ReadResponseStreamNoMetaDataAsync<TResult>(HttpResponseMessage response)
        {
            using (var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
            using (var reader = new StreamReader(stream))
            using (var jsonReader = new JsonTextReader(reader))
            {
                var serializer = new JsonSerializer();
                var result  = serializer.Deserialize<TResult>(jsonReader);
                return (result, response.StatusCode);
            }
        }

        [Transaction]
        public static async Task<HttpResponseMessage> SendAsync(HttpMethod method, Uri baseUrl, string route, string bearerToken, FormUrlEncodedContent requestContent, CookieContainer cookies, CancellationToken cToken = new CancellationToken())
        {
            var url = new Uri(baseUrl, route);
            var authHeader = string.IsNullOrEmpty(bearerToken) ? null : new AuthenticationHeaderValue("Bearer", bearerToken);
            using (var request = new HttpRequestMessage(method, url))
            {
                if (authHeader != null)
                {
                    request.Headers.Authorization = authHeader;
                }
                if (requestContent != null)
                {
                    request.Content = requestContent;
                }

                if (cookies != null && cookies.Count > 0)
                {
                    // This only works if UseCookies is set to false in the HttpClientHandler
                    request.Headers.Add("Cookie", cookies.GetCookieHeader(baseUrl));
                }

                var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cToken).ConfigureAwait(false);
                Logger.Debug("Received {StatusCodeStr} response from {Method:l} request to {Url}", response.StatusCode.ToString(), method, url);

                return response;
            }
        }
    }
}