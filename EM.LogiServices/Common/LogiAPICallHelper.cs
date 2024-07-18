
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
        /// <returns>string url </returns>
        public static string GetAppBaseUrl()
        {
            string logiBaseUrl = ConfigurationManager.AppSettings[Constants.LOGI_BASE_URL_KEY];
            return logiBaseUrl;
        }

        /// <summary>
        /// GetLogiAdminCreds
        /// </summary>
        /// <returns>string[]</returns>
        public static string[] GetLogiAdminCreds() {
            var bytes = Convert.FromBase64String(ConfigurationManager.AppSettings[Constants.ADMINCREDS]);
            var stringValue = Encoding.UTF8.GetString(bytes);
            return !String.IsNullOrWhiteSpace(stringValue) ? stringValue.Split(',') : null;
        }

        /// <summary>
        /// Get session token post admin login
        /// </summary>
        /// <param name="accountName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static string GetAdminLoginToken(string accountName, string password)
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
                var response = httpClient.PostAsync(GetAppBaseUrl() + Constants.LOGI_LOG_ON_ROUTE, content).Result;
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
        /// <typeparam name="TInput">Generic return type.</typeparam>
        /// <typeparam name="TResult">Generic input data type.</typeparam>
        /// <param name="postData"></param>
        /// <param name="uri">Url of the http resource.</param>
        /// <param name="headers">Contains the required headers to be set.</param>
        /// <returns>Task of Generic type</returns>
        public static async Task<Response<TResult>> PostAsync<TInput, TResult>(TInput postData, string resourcePath, Dictionary<string, IEnumerable<string>> headers)
        {
            Response<TResult> response = new Response<TResult>();
            HttpResponseMessage httpResponse = null;
            StringContent httpContent = GetHttpContent(postData);
            using (HttpClient httpClient = new HttpClient())
            {
                AddHeaders(headers, httpClient);
                var uri = new Uri(GetAppBaseUrl() + "/" + resourcePath);
                httpResponse = await httpClient.PostAsync(uri, httpContent);
            }

            SetResponse(response, httpResponse);

            return response;
        }

      

        /// <summary>
        /// Get data from the specified http resource url
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="uri">Url of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set.</param>
        /// <returns>Task of Generic type</returns>
        public static async Task<Response<TResult>> GetAsync<TResult>(string resourcePath, Dictionary<string, IEnumerable<string>> headers)

        {
            Response<TResult> response = new Response<TResult>();
            HttpResponseMessage httpResponse = null;
            using (HttpClient httpClient = new HttpClient())
            {
                AddHeaders(headers, httpClient);
                var uri = new Uri(GetAppBaseUrl() + "/" + resourcePath);
                httpResponse = await httpClient.GetAsync(uri);

            }

            SetResponse(response, httpResponse);

            return response;

        }

        /// <summary>
        /// Updates an existing  http resource.
        /// </summary>
        /// <typeparam name="TInput"></typeparam>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="postData"></param>
        /// <param name="uri">Url of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set</param>
        /// <returns>Task of Generic type</returns>
        public static async Task<Response<TResult>> PutAsync<TInput , TResult>(TInput postData, string resourcePath, Dictionary<string, IEnumerable<string>> headers)
        {
            Response<TResult> response = new Response<TResult>();
            HttpResponseMessage httpResponse = null;
            StringContent httpContent = GetHttpContent(postData);
            using (HttpClient httpClient = new HttpClient())
            {
                AddHeaders(headers, httpClient);
                var uri = new Uri(GetAppBaseUrl() + "/" + resourcePath);
                httpResponse = await httpClient.PutAsync(uri, httpContent);
            }

            SetResponse(response, httpResponse);

            return response;

        }

        /// <summary>
        /// Deletes an existing http resource.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="uri">Url of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set.</param>
        /// <returns>Task of Generic type</returns>
        public static async Task<Response<TResult>> DeleteAsync<TResult>(string resourcePath, Dictionary<string, IEnumerable<string>> headers)
        {
            Response<TResult> response = new Response<TResult>();
            HttpResponseMessage httpResponse = null;
            using (HttpClient httpClient = new HttpClient())
            {
                AddHeaders(headers, httpClient);
                var uri = new Uri(GetAppBaseUrl() + "/" + resourcePath);
                httpResponse = await httpClient.DeleteAsync(uri);

            }
            SetResponse(response, httpResponse, true);

            return response;

        }

        /// <summary>
        /// Set the API Response result
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="response"></param>
        /// <param name="httpResponse"></param>
        private static void SetResponse<TResult>(Response<TResult> response, HttpResponseMessage httpResponse, bool isDelete = false)
        {
            if (httpResponse.StatusCode == System.Net.HttpStatusCode.OK)
            {
                response.isSuccess = true;
                if (!isDelete)
                {
                    response.Result = JsonConvert.DeserializeObject<TResult>(httpResponse.Content.ReadAsStringAsync().Result);
                }
            }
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
        private static void AddHeaders(Dictionary<string, IEnumerable<string>> headers, HttpClient httpClient)
        {
            foreach (var header in headers)
            {
                httpClient.DefaultRequestHeaders.Add(header.Key, header.Value);
            }
        }

    }
}
