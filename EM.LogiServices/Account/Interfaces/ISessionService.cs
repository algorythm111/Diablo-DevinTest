using EM.DTO.LOGI;
using System.Threading.Tasks;

namespace EM.LogiServices.Account.Interfaces
{
    public interface ISessionService
    {
        /// <summary>
        /// Create LogOn Token
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogOnTokenResponseDto>> CreateLogOnToken(string name);
        /// <summary>
        /// Create a user session
        /// </summary>
        /// <param name="logOnToken"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogOnResultDataDto>> CreateUserSession(LogOnTokenRequest logOnToken);

        /// <summary>
        /// Get Admin Session
        /// </summary>
        /// <returns></returns>
        Task<string> GetAdminSession();

    }
}
