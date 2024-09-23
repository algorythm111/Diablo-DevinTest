
using EM.DTO.Logi;
using EM.DTO.Logi.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Common
{
    public interface ILogiAPICallHelper
    {
        /// <summary>
        /// Get the base url from the the settings
        /// </summary>
        /// <returns>string url </returns>
        string GetAppBaseUrl(LogiServiceTypeEnum serviceType = LogiServiceTypeEnum.Dundas);

        /// <summary>
        /// Get Logi Admin Credentials
        /// </summary>
        /// <returns>(string userName, string password)</returns>
        (string userName, string password) GetLogiAdminCreds();

        /// <summary>
        /// Get session token post admin login
        /// </summary>
        /// <param name="accountName"></param>
        /// <param name="password"></param>
        /// <returns>token id</returns>
        Task<string> GetAdminLoginToken(string accountName, string password, LogiServiceTypeEnum serviceType = LogiServiceTypeEnum.Dundas);


        /// <summary>
        /// Get session token post admin login
        /// </summary>
        /// <returns>token id</returns>
        Task<string> GetAdminLoginToken();

        /// <summary>
        /// Post a resource to a http server 
        /// </summary>
        /// <typeparam name="TInput">Generic return type.</typeparam>
        /// <typeparam name="TResult">Generic input data type.</typeparam>
        /// <param name="postData"></param>
        /// <param name="uri">Url of the http resource.</param>
        /// <param name="headers">Contains the required headers to be set.</param>
        /// <returns>Task of Generic type</returns>
        Task<LogiAPIResponseDTO<TResult>> PostAsync<TInput, TResult>(TInput postData, string resourcePath, Dictionary<string, IEnumerable<string>> headers = null, LogiServiceTypeEnum serviceType = LogiServiceTypeEnum.Dundas);

        /// <summary>
        /// Get data from the specified http resource url
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="resourcePath">Resource path of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set.</param>
        /// <param name="serviceType">Indicate service type.eg. Dundas or Composer</param>
        /// <returns>Task of Generic type</returns>
        Task<LogiAPIResponseDTO<TResult>> GetAsync<TResult>(string resourcePath, Dictionary<string, IEnumerable<string>> headers, LogiServiceTypeEnum serviceType = LogiServiceTypeEnum.Dundas);

        /// <summary>
        /// Updates an existing  http resource.
        /// </summary>
        /// <typeparam name="TInput"></typeparam>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="postData"></param>
        /// <param name="resourcePath">resource Path of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set</param>
        /// <returns>Task of Generic type</returns>
        Task<LogiAPIResponseDTO<TResult>> PutAsync<TInput, TResult>(TInput postData, string resourcePath, Dictionary<string, IEnumerable<string>> headers, LogiServiceTypeEnum serviceType = LogiServiceTypeEnum.Dundas);


        /// <summary>
        /// Deletes an existing http resource.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="resourcePath">resourcePath of the http resource.</param>
        /// <param name="headers">Contains the required http headers to be set.</param>
        /// <returns>Task of Generic type</returns>
        Task<LogiAPIResponseDTO<TResult>> DeleteAsync<TResult>(string resourcePath, Dictionary<string, IEnumerable<string>> headers, LogiServiceTypeEnum serviceType = LogiServiceTypeEnum.Dundas);

        /// <summary>
        /// Short hand to get the auth header
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns>Dictionary<string, IEnumerable<string>></returns>
        Dictionary<string, IEnumerable<string>> GetAuthHeader(string sessionId);

    }
}
