using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using EM.DTO.Logi;
using EM.DTO.Logi.Enums;
using Newtonsoft.Json;
namespace EM.LogiServices.Common
{
    /// <summary>
    /// Rest Client helper
    /// </summary>
    public class LogiAPICallHelper : ILogiAPICallHelper
    {
        private readonly HttpClient _httpClient;
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<LogiAPICallHelper>();

        public LogiAPICallHelper(HttpClient client)
        {
            this._httpClient = client;
        }
        /// <summary>
        /// Get the base url from the the settings
        /// </summary>
        /// <returns>string url </returns>
        public string GetAppBaseUrl(LogiServiceTypeEnum serviceType = LogiServiceTypeEnum.Dundas)
        {
            string logiBaseUrl = string.Empty;
            if (serviceType == LogiServiceTypeEnum.Dundas)
                logiBaseUrl = ConfigurationManager.AppSettings[LogiConstants.LOGI_BASE_URL_KEY] + LogiConstants.LOGI_DUNDAS_ROUTE;
            else if (serviceType == LogiServiceTypeEnum.Composer)
                logiBaseUrl = ConfigurationManager.AppSettings[LogiConstants.LOGI_BASE_URL_KEY] + LogiConstants.LOGI_COMPOSER_ROUTE;
            return logiBaseUrl;
        }
        /// <summary>
        /// Get Logi Admin Credentials
        /// </summary>
        /// <returns>(string userName, string password)</returns>
        public (string userName, string password) GetLogiAdminCreds()
        {
            var result = ("", "");
            var adminUserName = ConfigurationManager.AppSettings[LogiConstants.LOGIADMINUSERNAME];
            var adminPwd = ConfigurationManager.AppSettings[LogiConstants.LOGIADMINPWD];

            if (!string.IsNullOrWhiteSpace(adminUserName) && !string.IsNullOrWhiteSpace(adminPwd))
            {
                result = (adminUserName, adminPwd);
            }
            return result;

        }

        /// <summary>
        /// Get session token post admin login
        /// </summary>
        /// <param name="accountName"></param>
        /// <param name="password"></param>
        /// <returns>token id</returns>
        public async Task<string> GetAdminLoginToken(string accountName, string password, LogiServiceTypeEnum serviceType = LogiServiceTypeEnum.Dundas)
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
            var response = await PostAsync<LogiLogOnDTO, LogiLogOnResultDataDTO>(logonOptions, LogiConstants.LOGI_LOG_ON_ROUTE, null, serviceType);
            if (response.StatusCode != HttpStatusCode.OK
                || response.Result == null)
                return string.Empty;
            sessionId = response.Result.SessionId;
            return sessionId;
        }

        /// <summary>
        /// Get session token post admin login
        /// </summary>
        /// <returns>token id</returns>
        public async Task<string> GetAdminLoginToken()
        {
            var result = this.GetLogiAdminCreds();
            string sessionId = string.Empty;
            var logonOptions = new LogiLogOnDTO
            {
                AccountName = result.userName,
                Password = result.password,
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
        public async Task<LogiAPIResponseDTO<TResult>> PostAsync<TInput, TResult>(TInput postData, string resourcePath, Dictionary<string, IEnumerable<string>> headers = null, LogiServiceTypeEnum serviceType = LogiServiceTypeEnum.Dundas)
        {
            LogiAPIResponseDTO<TResult> returnResult = new LogiAPIResponseDTO<TResult>();
            StringContent httpContent = GetHttpContent(postData, serviceType);
            if (headers != null)
            {
                AddHeaders(headers, _httpClient);
            }
            string url = GetAppBaseUrl(serviceType) + HttpUtility.UrlPathEncode(resourcePath);
            log.Information($"Calling Logi Post API, AbsolutePath : {url},  payload: {JsonConvert.SerializeObject(postData)}" );

            using (var response = await _httpClient.PostAsync(url, httpContent))
            {
                returnResult = ProcessResponse<TResult>(response);
            }

            CheckAndLogErrors(url, HttpMethod.Post.ToString(), returnResult, JsonConvert.SerializeObject(postData));
            return returnResult;
        }

        /// <summary>
        /// Get data from the specified http resource url
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="resourcePath">Resource path of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set.</param>
        /// <returns>Task of Generic type</returns>
        public async Task<LogiAPIResponseDTO<TResult>> GetAsync<TResult>(string resourcePath, Dictionary<string, IEnumerable<string>> headers, LogiServiceTypeEnum serviceType = LogiServiceTypeEnum.Dundas)
        {
            LogiAPIResponseDTO<TResult> returnResult = new LogiAPIResponseDTO<TResult>();
            HttpResponseMessage httpResponse = null;
            if (headers != null)
            {
                AddHeaders(headers, _httpClient);
            }
            string url = GetAppBaseUrl(serviceType) + HttpUtility.UrlPathEncode(resourcePath);
            log.Information($"Calling Logi Get API, AbsolutePath : {url}");

            using (httpResponse = await _httpClient.GetAsync(url))
            {
                returnResult = ProcessResponse<TResult>(httpResponse);
            }

            CheckAndLogErrors(url, HttpMethod.Get.ToString(), returnResult);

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
        public async Task<LogiAPIResponseDTO<TResult>> PutAsync<TInput, TResult>(TInput postData, string resourcePath, Dictionary<string, IEnumerable<string>> headers, LogiServiceTypeEnum serviceType = LogiServiceTypeEnum.Dundas)
        {
            LogiAPIResponseDTO<TResult> returnResult = new LogiAPIResponseDTO<TResult>();
            HttpResponseMessage httpResponse = null;
            StringContent httpContent = GetHttpContent(postData, serviceType);
            if (headers != null)
            {
                AddHeaders(headers, _httpClient);
            }
            string url = GetAppBaseUrl(serviceType) + HttpUtility.UrlPathEncode(resourcePath);
            log.Information($"Calling Logi Put API, AbsolutePath : {url}");

            using (httpResponse = await _httpClient.PutAsync(url, httpContent))
            {
                returnResult = ProcessResponse<TResult>(httpResponse);
            }

            CheckAndLogErrors(url, HttpMethod.Put.ToString(), returnResult, JsonConvert.SerializeObject(postData));

            return returnResult;
        }

        /// <summary>
        /// Deletes an existing http resource.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="resourcePath">resourcePath of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set.</param>
        /// <returns>Task of Generic type</returns>
        public async Task<LogiAPIResponseDTO<TResult>> DeleteAsync<TResult>(string resourcePath, Dictionary<string, IEnumerable<string>> headers, LogiServiceTypeEnum serviceType = LogiServiceTypeEnum.Dundas)
        {
            LogiAPIResponseDTO<TResult> returnResult = new LogiAPIResponseDTO<TResult>();
            HttpResponseMessage httpResponse = null;

            if (headers != null)
            {
                AddHeaders(headers, _httpClient);
            }
            string url = GetAppBaseUrl(serviceType) + HttpUtility.UrlPathEncode(resourcePath);
            log.Information($"Calling Logi Delete API, AbsolutePath : {url}");

            using (httpResponse = await _httpClient.DeleteAsync(url))
            {
                returnResult = ProcessResponse<TResult>(httpResponse);
            }

            CheckAndLogErrors(url, HttpMethod.Delete.ToString(),returnResult);
            return returnResult;

        }

      
        /// <summary>
        /// Short hand to get the auth header
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns>Dictionary<string, IEnumerable<string>></returns>
        public Dictionary<string, IEnumerable<string>> GetAuthHeader(string sessionId)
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
        private bool TryParseJson<Type>(string json, out Type result)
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
        private StringContent GetHttpContent(object postData, LogiServiceTypeEnum serviceType = LogiServiceTypeEnum.Dundas)
        {
            string json = JsonConvert.SerializeObject(postData);
            var httpContent = new StringContent(json, Encoding.UTF8,
                    LogiConstants.APPLICATION_TYPE_JSON);
            if (serviceType == LogiServiceTypeEnum.Composer)
            {
                httpContent = new StringContent(json, Encoding.UTF8,
                     LogiConstants.APPLICATION_TYPE_VND);

            }
            return httpContent;
        }

        /// <summary>
        /// Adds header to the http client object from a collection of input headers.
        /// </summary>
        /// <param name="headers">Contains the required http headers to be set</param>
        /// <param name="httpClient"></param>
        private void AddHeaders(Dictionary<string, IEnumerable<string>> headers, HttpClient httpClient)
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
        private LogiAPIResponseDTO<TResult> ProcessResponse<TResult>(HttpResponseMessage response)
        {
            LogiAPIResponseDTO<TResult> result = new LogiAPIResponseDTO<TResult>();

            result.StatusCode = response.StatusCode;
            var jsonStringRes = response.Content?.ReadAsStringAsync().Result;

            if (response.StatusCode != HttpStatusCode.OK && response.StatusCode != HttpStatusCode.Created && response.StatusCode != HttpStatusCode.NoContent)
            {
                LogiAPIErrorResponseDto error;
                if (jsonStringRes != null && TryParseJson(jsonStringRes, out error))
                {
                    result.Errors.Add(error);
                }
                else
                {
                    error = new LogiAPIErrorResponseDto();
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
                if (!string.IsNullOrEmpty(jsonStringRes))
                {
                    result.Result = JsonConvert.DeserializeObject<TResult>(jsonStringRes);
                }
                result.IsSuccess = true;
            }
            return result;
        }

        /// <summary>
        /// Check for Errors in the API  response and log errors
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="url"></param>
        /// <param name="httpMethod"></param>
        /// <param name="returnResult"></param>
        /// <param name="postData"></param>
        private void CheckAndLogErrors<TResult>(string url, string httpMethod, LogiAPIResponseDTO<TResult> returnResult, string postData = null)
        {
            if (!returnResult.IsSuccess)
            {
                string messageTemplate = $"Logi {httpMethod} API call failed, AbsolutePath: {url}";

                if (httpMethod == "POST" || httpMethod == "PUT")
                {
                    messageTemplate = messageTemplate + $", payload: {postData}";
                }

                messageTemplate += $", errors: {JsonConvert.SerializeObject(returnResult.Errors)}";

                log.Error(messageTemplate);
            }
        }
    }
}
