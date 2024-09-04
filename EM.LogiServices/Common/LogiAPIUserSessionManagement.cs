
using EM.DTO.Logi;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Configuration;
using System.Threading.Tasks;

namespace EM.LogiServices.Common
{
    public class LogiAPIUserSessionManagement : ILogiAPIUserSessionManagement
    {
        private const string ADMINTOKEN = "ADMIN_TOKEN";
        private readonly IMemoryCache _memoryCache;
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly TimeSpan _timeout = new TimeSpan(0, 50, 0);
        private readonly string _key;
        private const string ISVALIDSESSION_ROUTE = "Session/IsValid/";
        private const string KEEPALIVE_ROUTE = "Session/KeepAlive/";
        private const string GETSESSION_ROUTE = "Session/GetSession/";
        private const string DELETESESSION_ROUTE = "/Session/Current/";
        

        public LogiAPIUserSessionManagement(IMemoryCache memoryCache, ILogiAPICallHelper logiAPICallHelper)
        {
            _memoryCache = memoryCache;
            _logiAPICallHelper = logiAPICallHelper;
            _key = ConfigurationManager.AppSettings[LogiConstants.LOGI_SYM_KEY];
        }

        public async Task<LogiAPIResponseDTO<bool>> DeleteUserSessionAsync(string sessionId)
        {
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            return await this._logiAPICallHelper.GetAsync<bool>(DELETESESSION_ROUTE, headers);
        }

        public async Task<string> GetAdminSessionTokenAsync()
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

                if (string.IsNullOrWhiteSpace(token))
                {
                    var cipherText = SymmetricKeyEncryptDecrypt.EncryptString(_key, token);
                    this._memoryCache.Set(ADMINTOKEN, cipherText, _timeout);
                    return token;
                }

            }
            return token;
        }

        public async Task<LogiAPIResponseDTO<LogiSessionDataDTO>> GetSessionDetailAsync(string sessionId)
        {
            var getSessionOptionsDto = new LogiGetSessionOptionsDTO() { SessionId = new Guid(sessionId) };
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            return await this._logiAPICallHelper.PostAsync<LogiGetSessionOptionsDTO, LogiSessionDataDTO>(getSessionOptionsDto, GETSESSION_ROUTE, headers);
        }

        public async Task<LogiAPIResponseDTO<bool>> IsValidSessionAsync(string sessionId)
        {
            var sessionDto = new LogiIsSessionValidDTO() { OverrideSessionId = new Guid(sessionId) };
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            return await this._logiAPICallHelper.PostAsync<LogiIsSessionValidDTO, bool>(sessionDto, ISVALIDSESSION_ROUTE, headers);
        }

        public async Task<LogiAPIResponseDTO<bool>> KeepAlive(string sessionId)
        {
            var keepAliveSessionOptionsDto = new LogiKeepAliveSessionOptionsDTO() { SessionId = new Guid(sessionId) };
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            return await this._logiAPICallHelper.PostAsync<LogiKeepAliveSessionOptionsDTO, bool>(keepAliveSessionOptionsDto, KEEPALIVE_ROUTE, headers);

        }

        public Task<LogiAPIResponseDTO<string>> GetLogiCurrentSessionIdFromEMSessionValues()
        {
            throw new System.NotImplementedException();
        }
       
        public Task<LogiAPIResponseDTO<string>> SetLogiSessionIdWithEMSession()
        {
            throw new NotImplementedException();
        }
    }
}
