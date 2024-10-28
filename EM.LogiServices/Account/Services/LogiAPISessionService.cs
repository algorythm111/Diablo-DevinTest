using EM.DTO.Logi;
using EM.LogiServices.Account.Interfaces;
using EM.LogiServices.Common;
using System;
using System.Threading.Tasks;
using System.Web;


namespace EM.LogiServices.Account.Services
{
    public class LogiApiSessionService : ILogiApiSessionService
    {
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly ILogiAPIUserSessionManagement _logiAPIUserSessionManagement;
        private const string LOGI_GET_SESSIONTOKEN = "LogOn/GetSessionToken/";
        private const string LOGI_GET_DATADISCOVERYTOKEN = "Session/DataDiscoveryToken/";

        public LogiApiSessionService(ILogiAPICallHelper logiAPICallHelper, ILogiAPIUserSessionManagement logiAPIUserSessionManagement)
        {
            this._logiAPICallHelper = logiAPICallHelper;
            _logiAPIUserSessionManagement = logiAPIUserSessionManagement;
        }

        /// <summary>
        /// Create Log on Token
        /// </summary>
        /// <param name="name"></param>
        /// <returns><Response<LogOnTokenResponseDto></returns>
        public async Task<LogiAPIResponseDTO<LogiLogOnTokenResponseDTO>> CreateLogOnToken(string name)
        {
            var admin = _logiAPICallHelper.GetLogiAdminCreds();
            var logOn = new LogiLogOnTokenDTO
            {
                EffectiveAccountName = name,
                AccountName = admin.userName,
                Password = admin.password,
                isWindowsLogOn = false,
            };
            return await _logiAPICallHelper.PostAsync<LogiLogOnTokenDTO, LogiLogOnTokenResponseDTO>(logOn, LogiConstants.LOGI_LOG_ON_TOKEN);
        }

        /// <summary>
        /// Create a user session
        /// </summary>
        /// <param name="value"></param>
        /// <returns>LogiAPIResponseDTO<LogOnResultDataDto></returns>
        public async Task<LogiAPIResponseDTO<LogiLogOnResultDataDTO>> CreateUserSession(LogOnTokenRequest logOnToken)
        {
            var logiSessionIdExists = HttpContext.Current.Items.Contains("LogiSessionId") && HttpContext.Current.Items["LogiSessionId"] != null &&
                !string.IsNullOrWhiteSpace(HttpContext.Current.Items["LogiSessionId"].ToString());

            if (logiSessionIdExists)
            {
                var existingLogiSessionID = HttpContext.Current.Items["LogiSessionId"].ToString();
                var response = await _logiAPIUserSessionManagement.IsValidSessionAsync(existingLogiSessionID);
                if (response.Result)
                {
                    return new LogiAPIResponseDTO<LogiLogOnResultDataDTO>()
                    {
                        Result = new LogiLogOnResultDataDTO()
                        {
                            SessionId = existingLogiSessionID
                        },
                        IsSuccess = true
                    };
                }
            }
            var session = await _logiAPICallHelper.PostAsync<LogOnTokenRequest, LogiLogOnResultDataDTO>(logOnToken, LogiConstants.LOGI_LOG_ON_ROUTE);
            return session;
        }

        /// <summary>
        /// Get Admin Session
        /// </summary>
        /// <returns>session id</returns>
        public async Task<string> GetAdminSession()
        {
            var adminCreds = _logiAPICallHelper.GetLogiAdminCreds();
            var userame = adminCreds.userName;
            var password = adminCreds.password;
            var adminSession = await _logiAPICallHelper.GetAdminLoginToken(userame, password);
            return adminSession;
        }

        /// <summary>
        ///  Creates a logi account if not exist. Returns session token.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns>session token</returns>
        public async Task<LogiAPIResponseDTO<string>> GetSessionToken(LogiSessionTokenOptionsDto sessionTokenOption)
        {
            var headers = _logiAPICallHelper.GetAuthHeader(sessionTokenOption.SessionId);
            var response = await _logiAPICallHelper.PostAsync<LogiSessionTokenOptionsDto, string>(sessionTokenOption, LOGI_GET_SESSIONTOKEN, headers);
            return response;
        }

        /// <summary>
        ///  Gets a data discovery token.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns>data discovery token</returns>
        public async Task<LogiAPIResponseDTO<string>> GetDataDiscoveryToken(string sessionId)
        {
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            var response = await _logiAPICallHelper.GetAsync<string>(LOGI_GET_DATADISCOVERYTOKEN, headers);
            return response;
        }
    }
}
