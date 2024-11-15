using EM.DTO.Logi;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface ILogiAccountService
    {
        /// <summary>
        /// Creates a logi account if not exist. Returns session id.
        /// </summary>
        /// <param name="account"></param>
        Task<LogiAPIResponseDTO<string>> AccountSession(LogiAccountDto account);
        /// <summary>
        /// Creates a logi account if not exist. Returns session token.
        /// </summary>
        /// <param name="account"></param>
        Task<LogiAPIResponseDTO<IDictionary<string, string>>> AccountSessionToken(LogiAccountDto account, string logiSessionId = null);
        /// <summary>
        /// Creates a logi account if not exist. Returns a data discovery trusted access token for the current user session.
        /// </summary>
        /// <returns>data discovery token</returns>
        Task<LogiAPIResponseDTO<IDictionary<string, string>>> DataDiscoveryToken(LogiAccountDto account, string dataDiscoverySessionId = null);
        /// <summary>
        /// Get Default Project Details
        /// </summary>
        /// <returns>LogiProjectDataDto</returns>
        Task<LogiProjectDataDto> GetDefaultProject();
    }
}
