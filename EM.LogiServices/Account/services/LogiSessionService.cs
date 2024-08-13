using EM.DTO.LOGI;
using EM.LogiServices.Account.Interfaces;
using EM.LogiServices.Common;
using System.Threading.Tasks;


namespace EM.LogiServices.Account.Services
{
    public class LogiSessionService : ILogiSessionService
    {
        /// <summary>
        /// Create Log on Token
        /// </summary>
        /// <param name="name"></param>
        /// <returns><Response<LogOnTokenResponseDto></returns>
        public async Task<LogiAPIResponseDTO<LogiLogOnTokenResponseDTO>> CreateLogOnToken(string name)
        {
            var admin = LogiAPICallHelper.GetLogiAdminCreds();
            var logOn = new LogiLogOnTokenDTO
            {
                EffectiveAccountName = name,
                AccountName = admin[0],
                Password = admin[1],
                isWindowsLogOn = false,
            };
            return await LogiAPICallHelper.PostAsync<LogiLogOnTokenDTO, LogiLogOnTokenResponseDTO>(logOn, LogiConstants.LOGI_LOG_ON_TOKEN);
        }

        /// <summary>
        /// Create a user session
        /// </summary>
        /// <param name="value"></param>
        /// <returns>LogiAPIResponseDTO<LogOnResultDataDto></returns>
        public async Task<LogiAPIResponseDTO<LogiLogOnResultDataDTO>> CreateUserSession(LogOnTokenRequest logOnToken)
        {
            var session = await LogiAPICallHelper.PostAsync<LogOnTokenRequest, LogiLogOnResultDataDTO>(logOnToken, LogiConstants.LOGI_LOG_ON_ROUTE);
            return session;
        }

        /// <summary>
        /// Get Admin Session
        /// </summary>
        /// <returns>session id</returns>
        public async Task<string> GetAdminSession()
        {
            var adminCreds = LogiAPICallHelper.GetLogiAdminCreds();
            var userame = adminCreds[0];
            var password = adminCreds[1];
            var adminSession = await LogiAPICallHelper.GetAdminLoginToken(userame, password);
            return adminSession;
        }
    }
}
