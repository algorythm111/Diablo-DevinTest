using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using EM.DTO.Logi;
using Newtonsoft.Json;
namespace EM.LogiServices.Common
{
    /// <summary>
    /// Rest Client helper
    /// </summary>
    public static class LogiAPICallHelper
    {
        private static HttpClient getHttpClient
        {
            get
            {
                // Setting UseCookies to false here allows to send different cookies for different requests withing the same HttpClient instance
                var handler = new HttpClientHandler { UseCookies = false };
                var client = HttpClientFactory.Create(handler);

                client.DefaultRequestHeaders.Accept.Clear();
                return client;
            }
        }
        private static HttpClient httpClient = getHttpClient;
        /// <summary>
        /// Get the base url from the the settings
        /// </summary>
        /// <returns>string url </returns>
        public static string GetAppBaseUrl()
        {
            string logiBaseUrl = ConfigurationManager.AppSettings[LogiConstants.LOGI_MAPNAGED_API_URL_KEY];
            return logiBaseUrl;
        }

        /// <summary>
        /// Get Logi Admin Credentials
        /// </summary>
        /// <returns>(string userName, string password)</returns>
        public static (string userName, string password) GetLogiAdminCreds()
        {
            var result = ("", "");
            var admin = ConfigurationManager.AppSettings[LogiConstants.ADMINCREDS];
            var bytes = Convert.FromBase64String(admin);
            var stringValue = Encoding.UTF8.GetString(bytes);
            var userNamePwd = !String.IsNullOrWhiteSpace(stringValue) ? stringValue.Split(',') : null;
            if (userNamePwd != null)
            {
                result = (userNamePwd[0], userNamePwd[1]);
            }
            return result;

        }

        /// <summary>
        /// Get session token post admin login
        /// </summary>
        /// <param name="accountName"></param>
        /// <param name="password"></param>
        /// <returns>token id</returns>
        public static async Task<string> GetAdminLoginToken(string accountName, string password)
        {
            string sessionId = string.Empty;
            var logonOptions = new LogiLogOnDTO
            {
                AccountName = accountName,
                Password = password,
                CultureName = string.Empty,
                DeleteOtherSessions = true,
                isWindowsLogOn = false
            };
            var response = await PostAsync<LogiLogOnDTO, LogiLogOnResultDataDTO>(logonOptions, LogiConstants.LOGI_LOG_ON_ROUTE);
            if (response.StatusCode != HttpStatusCode.OK
                || response.Result == null)
                return string.Empty;
            sessionId = response.Result.SessionId;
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
        public static async Task<LogiAPIResponseDTO<TResult>> PostAsync<TInput, TResult>(TInput postData, string resourcePath, Dictionary<string, IEnumerable<string>> headers = null)
        {
            LogiAPIResponseDTO<TResult> returnResult = new LogiAPIResponseDTO<TResult>();
            StringContent httpContent = GetHttpContent(postData);
            if (headers != null)
            {
                AddHeaders(headers, httpClient);
            }
            string url = GetAppBaseUrl() + resourcePath;
            using (var response = await httpClient.PostAsync(url, httpContent))
            {
                returnResult = ProcessResponse<TResult>(response);
            }
            return returnResult;
        }



        /// <summary>
        /// Get data from the specified http resource url
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="resourcePath">Resource path of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set.</param>
        /// <returns>Task of Generic type</returns>
        public static async Task<LogiAPIResponseDTO<TResult>> GetAsync<TResult>(string resourcePath, Dictionary<string, IEnumerable<string>> headers)

        {
            LogiAPIResponseDTO<TResult> returnResult = new LogiAPIResponseDTO<TResult>();
            HttpResponseMessage httpResponse = null;
            if (headers != null)
            {
                AddHeaders(headers, httpClient);
            }
            string url = GetAppBaseUrl() + resourcePath;
            using (httpResponse = await httpClient.GetAsync(url))
            {
                returnResult = ProcessResponse<TResult>(httpResponse);
            }

            return returnResult;
        }

        /// <summary>
        /// Updates an existing  http resource.
        /// </summary>
        /// <typeparam name="TInput"></typeparam>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="postData"></param>
        /// <param name="resourcePath">resource Path of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set</param>
        /// <returns>Task of Generic type</returns>
        public static async Task<LogiAPIResponseDTO<TResult>> PutAsync<TInput, TResult>(TInput postData, string resourcePath, Dictionary<string, IEnumerable<string>> headers)
        {
            LogiAPIResponseDTO<TResult> returnResult = new LogiAPIResponseDTO<TResult>();
            HttpResponseMessage httpResponse = null;
            StringContent httpContent = GetHttpContent(postData);
            if (headers != null)
            {
                AddHeaders(headers, httpClient);
            }
            string url = GetAppBaseUrl() + resourcePath;
            using (httpResponse = await httpClient.PutAsync(url, httpContent))
            {
                returnResult = ProcessResponse<TResult>(httpResponse);
            }


            return returnResult;
        }

        /// <summary>
        /// Deletes an existing http resource.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="resourcePath">resourcePath of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set.</param>
        /// <returns>Task of Generic type</returns>
        public static async Task<LogiAPIResponseDTO<TResult>> DeleteAsync<TResult>(string resourcePath, Dictionary<string, IEnumerable<string>> headers)
        {
            LogiAPIResponseDTO<TResult> returnResult = new LogiAPIResponseDTO<TResult>();
            HttpResponseMessage httpResponse = null;

            if (headers != null)
            {
                AddHeaders(headers, httpClient);
            }
            string url = GetAppBaseUrl() + resourcePath;
            using (httpResponse = await httpClient.DeleteAsync(url))
            {
                returnResult = ProcessResponse<TResult>(httpResponse);
            }

            return returnResult;

        }

        /// <summary>
        /// Short hand to get the auth header
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns>Dictionary<string, IEnumerable<string>></returns>
        public static Dictionary<string, IEnumerable<string>> GetAuthHeader(string sessionId)
        {
            return new Dictionary<string, IEnumerable<string>>
            {
                { LogiConstants.AUTHORIZATION, new string[] { $"{LogiConstants.BEARER} {sessionId}" } }
            };
        }

        /// <summary>
        /// TryParseJson
        /// </summary>
        /// <typeparam name="Type"></typeparam>
        /// <param name="json"></param>
        /// <param name="result"></param>
        /// <returns>bool</returns>
        private static bool TryParseJson<Type>(string json, out Type result)
        {
            var settings = new JsonSerializerSettings
            {
                Error = (sender, args) => { args.ErrorContext.Handled = true; },
                MissingMemberHandling = MissingMemberHandling.Error
            };
            result = JsonConvert.DeserializeObject<Type>(json, settings);
            return result != null;
        }


        /// <summary>
        /// Prepare the HttpContent as String Content
        /// </summary>
        /// <param name="postData">Payload which is to be converted to string content</param>
        /// <returns>StringContent</returns>
        private static StringContent GetHttpContent(object postData)
        {
            string json = JsonConvert.SerializeObject(postData);
            var httpContent = new StringContent(json, Encoding.UTF8,
                    LogiConstants.APPLICATION_TYPE_JSON);
            return httpContent;
        }

        /// <summary>
        /// Adds header to the http client object from a collection of input headers.
        /// </summary>
        /// <param name="headers">Contains the required http headers to be set</param>
        /// <param name="httpClient"></param>
        private static void AddHeaders(Dictionary<string, IEnumerable<string>> headers, HttpClient httpClient)
        {
            httpClient.DefaultRequestHeaders.Clear(); // clear any previously added headers and fill with fresh values
            foreach (var header in headers)
            {
                httpClient.DefaultRequestHeaders.Add(header.Key, header.Value);
            }
        }

        /// <summary>
        ///  This method process the Logi API response both for error and positive case
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="response"></param>
        /// <returns>LogiAPIResponseDTO<TResult></returns>
        private static LogiAPIResponseDTO<TResult> ProcessResponse<TResult>(HttpResponseMessage response)
        {
            LogiAPIResponseDTO<TResult> result = new LogiAPIResponseDTO<TResult>();

            result.StatusCode = response.StatusCode;
            var jsonStringRes = response.Content.ReadAsStringAsync().Result;

            if (response.StatusCode != HttpStatusCode.OK)
            {
                LogiErrorResponseDto error;
                if (jsonStringRes != null && TryParseJson(jsonStringRes, out error))
                {
                    result.Errors.Add(error);
                }
                else
                {
                    error = new LogiErrorResponseDto();
                    if (jsonStringRes != null)
                    {
                        error.Errors.Add(jsonStringRes);
                    }
                    else
                    {
                        error.Errors.Add(LogiConstants.SERVER_ERROR);
                    }
                    result.Errors.Add(error);

                }

                result.IsSuccess = false;
            }
            else
            {
                if (jsonStringRes != null)
                {
                    result.Result = JsonConvert.DeserializeObject<TResult>(jsonStringRes);
                }
                result.IsSuccess = true;
            }
            return result;
        }

    }
}
