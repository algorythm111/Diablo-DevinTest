using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using EM.DTO.LOGI;
using Newtonsoft.Json;
namespace EM.LogiServices.Common
{
    /// <summary>
    /// Rest Client helper
    /// </summary>
    public static class LogiAPICallHelper
    {
        /// <summary>
        /// Get the base url from the the settings
        /// </summary>
        /// <returns>string url </returns>
        public static string GetAppBaseUrl()
        {
            string logiBaseUrl = "https://logidevng.certent.com/managed/"; //TODO: ConfigurationManager.AppSettings[Constants.LOGI_BASE_URL_KEY];
            return logiBaseUrl;
        }

        /// <summary>
        /// Get Logi Admin Credentials
        /// </summary>
        /// <returns>string[]</returns>
        public static string[] GetLogiAdminCreds()
        {
            var bytes = Convert.FromBase64String("Z2F1dGFtLnJha3NoaXQsQWRtaW5fUmVwMHJ0JA==");
            var stringValue = Encoding.UTF8.GetString(bytes);
            return !String.IsNullOrWhiteSpace(stringValue) ? stringValue.Split(',') : null;
        }

        /// <summary>
        /// Get session token post admin login
        /// </summary>
        /// <param name="accountName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static async Task<string> GetAdminLoginToken(string accountName, string password)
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
                var response = await httpClient.PostAsync(GetAppBaseUrl() + Constants.LOGI_LOG_ON_ROUTE, content);
                if (response.StatusCode != HttpStatusCode.OK)
                    return string.Empty;

                var jsonString =
                    response.Content.ReadAsStringAsync().Result;
                var obj = JsonConvert.DeserializeObject<LogOnResultDataDto>(jsonString);
                sessionId = obj.SessionId;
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
        public static async Task<LogiAPIResponseDTO<TResult>> PostAsync<TInput, TResult>(TInput postData, string resourcePath, Dictionary<string, IEnumerable<string>> headers = null)
        {
            LogiAPIResponseDTO<TResult> returnResult = new LogiAPIResponseDTO<TResult>();
            StringContent httpContent = GetHttpContent(postData);
            using (HttpClient httpClient = new HttpClient())
            {
                if (headers != null)
                {
                    AddHeaders(headers, httpClient);
                }
                string url = GetAppBaseUrl() + resourcePath;
                using (var response = await httpClient.PostAsync(url, httpContent))
                {
                    returnResult = ProcessResponse<TResult>(response);
                }
            }
            return returnResult;
        }



        /// <summary>
        /// Get data from the specified http resource url
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="uri">Url of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set.</param>
        /// <returns>Task of Generic type</returns>
        public static async Task<LogiAPIResponseDTO<TResult>> GetAsync<TResult>(string resourcePath, Dictionary<string, IEnumerable<string>> headers)

        {
            LogiAPIResponseDTO<TResult> returnResult = new LogiAPIResponseDTO<TResult>();
            HttpResponseMessage httpResponse = null;
            using (HttpClient httpClient = new HttpClient())
            {
                AddHeaders(headers, httpClient);
                string url = GetAppBaseUrl() + resourcePath;
                using (httpResponse = await httpClient.GetAsync(url))
                {
                    returnResult = ProcessResponse<TResult>(httpResponse);
                }

            }

            return returnResult;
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
        public static async Task<LogiAPIResponseDTO<TResult>> PutAsync<TInput, TResult>(TInput postData, string resourcePath, Dictionary<string, IEnumerable<string>> headers)
        {
            LogiAPIResponseDTO<TResult> returnResult = new LogiAPIResponseDTO<TResult>();
            HttpResponseMessage httpResponse = null;
            StringContent httpContent = GetHttpContent(postData);
            using (HttpClient httpClient = new HttpClient())
            {
                AddHeaders(headers, httpClient);
                string url = GetAppBaseUrl() + resourcePath;
                using (httpResponse = await httpClient.PutAsync(url, httpContent))
                {
                    returnResult = ProcessResponse<TResult>(httpResponse);
                }

            }

            return returnResult;
        }

        /// <summary>
        /// Deletes an existing http resource.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="uri">Url of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set.</param>
        /// <returns>Task of Generic type</returns>
        public static async Task<LogiAPIResponseDTO<TResult>> DeleteAsync<TResult>(string resourcePath, Dictionary<string, IEnumerable<string>> headers)
        {
            LogiAPIResponseDTO<TResult> returnResult = new LogiAPIResponseDTO<TResult>();
            HttpResponseMessage httpResponse = null;
            using (HttpClient httpClient = new HttpClient())
            {
                AddHeaders(headers, httpClient);
                string url = GetAppBaseUrl() + resourcePath;
                using (httpResponse = await httpClient.DeleteAsync(url))
                {
                    returnResult = ProcessResponse<TResult>(httpResponse);
                }
            }

            return returnResult;

        }

        /// <summary>
        /// Short hand to get the auth header
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public static Dictionary<string, IEnumerable<string>> GetAuthHeader(string sessionId)
        {
            return new Dictionary<string, IEnumerable<string>>
            {
                { "Authorization", new string[] { $"Bearer {sessionId}" } }
            };
        }
        /// <summary>
        /// TryParseJson
        /// </summary>
        /// <typeparam name="Type"></typeparam>
        /// <param name="json"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        private static bool TryParseJson<Type>(string json, out Type result)
        {
            bool success = true;
            var settings = new JsonSerializerSettings
            {
                Error = (sender, args) => { success = false; args.ErrorContext.Handled = true; },
                MissingMemberHandling = MissingMemberHandling.Error
            };
            result = JsonConvert.DeserializeObject<Type>(json, settings);
            return success;
        }

        /// <summary>
        /// Set the API LogiAPIResponseDTO result
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="response"></param>
        /// <param name="httpResponse"></param>
        private static void SetResponse<TResult>(LogiAPIResponseDTO<TResult> response, HttpResponseMessage httpResponse, bool isDelete = false)
        {
            if (httpResponse.StatusCode == System.Net.HttpStatusCode.OK)
            {
                response.IsSuccess = true;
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
            string json = JsonConvert.SerializeObject(postData);
            var httpContent = new StringContent(json, Encoding.UTF8,
                    Constants.APPLICATION_TYPE_JSON);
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

        /// <summary>
        ///  This method process the Logi API response both for error and positive case
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="response"></param>
        /// <returns></returns>
        private static LogiAPIResponseDTO<TResult> ProcessResponse<TResult>(HttpResponseMessage response)
        {
            LogiAPIResponseDTO<TResult> result = new LogiAPIResponseDTO<TResult>();

            result.StatusCode = response.StatusCode;
            var jsonStringRes = response.Content.ReadAsStringAsync().Result;

            if (response.StatusCode != HttpStatusCode.OK)
            {
                LogiErrorResponseDto error = new LogiErrorResponseDto();
                if (jsonStringRes != null && TryParseJson(jsonStringRes, out error))
                {
                    result.Errors.Add(error);
                }
                else
                {
                    if (jsonStringRes != null)
                    {
                        error.Errors.Add(jsonStringRes);
                    }
                    else
                    {
                        error.Errors.Add(Constants.SERVER_ERROR);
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
