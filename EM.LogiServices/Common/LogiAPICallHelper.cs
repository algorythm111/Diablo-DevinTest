
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using EM.DTO.LOGI;
using Newtonsoft.Json;
namespace EM.LogiServices.Common
{
    /// <summary>
    /// Rest Client helper
    /// </summary>
    public class LogiAPICallHelper
    {
        /// <summary>
        /// Get the base url from the the settings
        /// </summary>
        /// <returns></returns>
        public static string GetAppBaseUrl()
        {
            string logiBaseUrl = ConfigurationManager.AppSettings[Constants.LOGI_BASE_URL_KEY];
            return logiBaseUrl;
        }

        /// <summary>
        /// Get session token post admin login
        /// </summary>
        /// <param name="accountName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public string GetAdminLoginToken(string accountName, string password)
        {
            string sessionId = string.Empty;
            var logonOptions = new LogOnDTO
            {
                AccountName = accountName,
                Password = password,
                CultureName = string.Empty,
                DeleteOtherSessions = true,
                isWindowsLogOn = false
            };

            var requestBodyAsString = JsonConvert.SerializeObject(logonOptions);
            StringContent content =
                new StringContent(
                    requestBodyAsString,
                    Encoding.UTF8,
                    Constants.APPLICATION_TYPE_JSON
                );
            using (var httpClient = new HttpClient())
            {
                var response = httpClient.PostAsync(GetAppBaseUrl() + Constants.LOG_ON_ROUTE, content).Result;
                var jsonString =
                    response.Content.ReadAsStringAsync().Result;
                var obj = (Dictionary<string, object>)JsonConvert.DeserializeObject(jsonString);
                sessionId= obj[Constants.SESSIONID].ToString();
            }

            return sessionId;
        }

        /// <summary>
        /// Post a resource to a http server 
        /// </summary>
        /// <typeparam name="O">Generic return type.</typeparam>
        /// <typeparam name="I">Generic input data type.</typeparam>
        /// <param name="postData"></param>
        /// <param name="uri">Url of the http resource.</param>
        /// <param name="headers">Contains the required headers to be set.</param>
        /// <returns>Task of Generic type</returns>
        public static async Task<O> PostAsync<O, I>(I postData, string resourcePath, HttpHeaders headers)
        {
            HttpResponseMessage httpResponse = null;
            StringContent httpContent = GetHttpContent(postData);
            using (HttpClient httpClient = new HttpClient())
            {
                AddHeaders(headers, httpClient);
                var uri = new Uri(GetAppBaseUrl() + "/" + resourcePath);
                httpResponse = await httpClient.PostAsync(uri, httpContent);
            }

            return JsonConvert.DeserializeObject<O>(httpResponse.Content.ReadAsStringAsync().Result);
        }

        /// <summary>
        /// Get data from the specified http resource url
        /// </summary>
        /// <typeparam name="O"></typeparam>
        /// <param name="uri">Url of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set.</param>
        /// <returns>Task of Generic type</returns>
        public static async Task<O> GetAsync<O>(string resourcePath, HttpHeaders headers)

        {
            HttpResponseMessage httpResponse = null;
            using (HttpClient httpClient = new HttpClient())
            {
                AddHeaders(headers, httpClient);
                var uri = new Uri(GetAppBaseUrl() + "/" + resourcePath);
                httpResponse = await httpClient.GetAsync(uri);

            }

            return JsonConvert.DeserializeObject<O>(httpResponse.Content.ReadAsStringAsync().Result);

        }

        /// <summary>
        /// Updates an existing  http resource.
        /// </summary>
        /// <typeparam name="O"></typeparam>
        /// <typeparam name="I"></typeparam>
        /// <param name="postData"></param>
        /// <param name="uri">Url of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set</param>
        /// <returns>Task of Generic type</returns>
        public static async Task<O> PutAsync<O, I>(I postData, string resourcePath, HttpHeaders headers)
        {
            HttpResponseMessage httpResponse = null;

            StringContent httpContent = GetHttpContent(postData);
            using (HttpClient httpClient = new HttpClient())
            {
                AddHeaders(headers, httpClient);
                var uri = new Uri(GetAppBaseUrl() + "/" + resourcePath);
                httpResponse = await httpClient.PutAsync(uri, httpContent);
            }

            return JsonConvert.DeserializeObject<O>(httpResponse.Content.ReadAsStringAsync().Result);

        }

        /// <summary>
        /// Deletes an existing http resource.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="uri">Url of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set.</param>
        /// <returns>Task of Generic type</returns>
        public static async Task<T> DeleteAsync<T>(string resourcePath, HttpHeaders headers)
        {
            HttpResponseMessage httpResponse = null;

            using (HttpClient httpClient = new HttpClient())
            {
                AddHeaders(headers, httpClient);
                var uri = new Uri(GetAppBaseUrl() + "/" + resourcePath);
                httpResponse = await httpClient.DeleteAsync(uri);

            }

            return JsonConvert.DeserializeObject<T>(httpResponse.Content.ReadAsStringAsync().Result);

        }

        /// <summary>
        /// Prepare the HttpContent as String Content
        /// </summary>
        /// <param name="postData">Payload which is to be converted to string content</param>
        /// <returns>StringContent</returns>
        private static StringContent GetHttpContent(object postData)
        {
            string json = JsonConvert.SerializeObject(postData, Formatting.Indented);
            var httpContent = new StringContent(json);
            return httpContent;
        }

        /// <summary>
        /// Adds header to the http client object from a collection of input headers.
        /// </summary>
        /// <param name="headers">Contains the required http headers to be set</param>
        /// <param name="httpClient"></param>
        private static void AddHeaders(HttpHeaders headers, HttpClient httpClient)
        {
            foreach (var header in headers)
            {
                httpClient.DefaultRequestHeaders.Add(header.Key, header.Value);
            }
        }

    }
}
