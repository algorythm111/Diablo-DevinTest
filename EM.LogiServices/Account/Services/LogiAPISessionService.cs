using EM.DTO.Logi;
using EM.LogiServices.Account.Interfaces;
using EM.LogiServices.Common;
using System.Threading.Tasks;


namespace EM.LogiServices.Account.Services
{
    public class LogiApiSessionService : ILogiApiSessionService
    {
        private ILogiAPICallHelper _logiAPICallHelper;

        public LogiApiSessionService(ILogiAPICallHelper logiAPICallHelper)
        {
            this._logiAPICallHelper = logiAPICallHelper;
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
    }
}
