using EM.DTO.Logi;
using System.Threading.Tasks;

namespace EM.LogiServices.Account.Interfaces
{
    public interface ILogiApiSessionService
    {
        /// <summary>
        /// Create LogOn Token
        /// </summary>
        /// <param name="name"></param>
        /// <returns>LogiAPIResponseDTO<LogOnTokenResponseDto></returns>
        Task<LogiAPIResponseDTO<LogiLogOnTokenResponseDTO>> CreateLogOnToken(string name);
        /// <summary>
        /// Create a user session
        /// </summary>
        /// <param name="logOnToken"></param>
        /// <returns>LogiAPIResponseDTO<LogOnResultDataDto></returns>
        Task<LogiAPIResponseDTO<LogiLogOnResultDataDTO>> CreateUserSession(LogOnTokenRequest logOnToken);

        /// <summary>
        /// Get Admin Session
        /// </summary>
        /// <returns>session id</returns>
        Task<string> GetAdminSession();

        /// <summary>
        ///  Gets a session token.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns>session token</returns>
        Task<LogiAPIResponseDTO<string>> GetSessionToken(LogiSessionTokenOptionsDto sessionTokenOption);

        /// <summary>
        ///  Gets a data discovery token.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns>data discovery token</returns>
        Task<LogiAPIResponseDTO<string>> GetDataDiscoveryToken(string sessionId);
    }
}
