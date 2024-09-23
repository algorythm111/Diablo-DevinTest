
using EM.DTO.Logi;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Configuration;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace EM.LogiServices.Common
{
    public class LogiAPIUserSessionManagement : ILogiAPIUserSessionManagement
    {
        private const string ADMINTOKEN = "ADMIN_TOKEN";
        private readonly IMemoryCache _memoryCache;
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly TimeSpan _timeout = new TimeSpan(0, 50, 0);
        private string _key = "EF629118A2DE549FB390680E26D85AFA";// ConfigurationManager.AppSettings[LogiConstants.LOGI_SYM_KEY];
        private const string ISVALIDSESSION_ROUTE = "Session/IsValid/";
        private const string KEEPALIVE_ROUTE = "Session/KeepAlive/";
        private const string GETSESSION_ROUTE = "Session/GetSession/";
        private const string DELETESESSION_ROUTE = "Session/Current/";

        public string SetKey       { 
            set { _key = value; } 
        }
        

        public LogiAPIUserSessionManagement(IMemoryCache memoryCache, ILogiAPICallHelper logiAPICallHelper)
        {
            _memoryCache = memoryCache;
            _logiAPICallHelper = logiAPICallHelper;
        }

        /// <summary>
        /// Delete UserSession 
        /// /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<bool>> DeleteUserSessionAsync(string sessionId)
        {
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            return await this._logiAPICallHelper.GetAsync<bool>(DELETESESSION_ROUTE, headers);
        }

        /// <summary>
        /// Get Admin SessionToken
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetAdminSessionIdAsync()
        {
            string token = null;
            this._memoryCache.TryGetValue<string>(ADMINTOKEN, out var response); // Need to implement Global caching here later via DB cache approach
            if (!string.IsNullOrWhiteSpace(response))
            {
                token = SymmetricKeyEncryptDecrypt.DecryptString(_key, response);
                return token;
            }
            else
            {
                token = await this._logiAPICallHelper.GetAdminLoginToken();

                if (!string.IsNullOrWhiteSpace(token))
                {
                    var cipherText = SymmetricKeyEncryptDecrypt.EncryptString(_key, token);
                    this._memoryCache.Set(ADMINTOKEN, cipherText, _timeout);
                }

            }
            return token;
        }

        /// <summary>
        /// Get Session Detail which we need to read info live like valid until etc.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiSessionDataDTO>> GetSessionDetailAsync(string sessionId)
        {  
            var getSessionOptionsDto = new LogiGetSessionOptionsDTO() { SessionId = new Guid(sessionId) };
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            return await this._logiAPICallHelper.PostAsync<LogiGetSessionOptionsDTO, LogiSessionDataDTO>(getSessionOptionsDto, GETSESSION_ROUTE, headers);
        }

        /// <summary>
        /// Check if a given session id is valid or not
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<bool>> IsValidSessionAsync(string sessionId)
        {
            var sessionDto = new LogiIsSessionValidDTO() { OverrideSessionId = new Guid(sessionId) };
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            return await this._logiAPICallHelper.PostAsync<LogiIsSessionValidDTO, bool>(sessionDto, ISVALIDSESSION_ROUTE, headers);
        }

        /// <summary>
        /// Call Keep Alive to increase the session LIfe time
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<bool>> KeepAlive(string sessionId)
        {
            var keepAliveSessionOptionsDto = new LogiKeepAliveSessionOptionsDTO() { SessionId = new Guid(sessionId) };
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            return await this._logiAPICallHelper.PostAsync<LogiKeepAliveSessionOptionsDTO, bool>(keepAliveSessionOptionsDto, KEEPALIVE_ROUTE, headers);

        }

        public LogiServiceResponseDTO<string> CheckLogiSessionIdFromEMSessionValues()
        {
            var result = new LogiServiceResponseDTO<string>();
            if (HttpContext.Current.Items.Contains("LogiSessionId"))
            {
                var sessionVale = HttpContext.Current.Items["LogiSessionId"].ToString();
                result.Result = !string.IsNullOrWhiteSpace(sessionVale) ? sessionVale : "";
            }
           
            return result;
        }

    }
}
