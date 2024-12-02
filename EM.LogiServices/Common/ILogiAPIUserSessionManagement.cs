
using EM.DTO.Logi;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Common
{
    public interface ILogiAPIUserSessionManagement
    {
        /// <summary>
        /// Get Admin SessionId Async
        /// </summary>
        /// <returns></returns>
        Task<string> GetAdminSessionIdAsync();

        /// <summary>
        /// Delete UserSessionAsync
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<bool>> DeleteUserSessionAsync(string accountId);

        /// <summary>
        /// Get Session Detail Async
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiSessionDataDTO>> GetSessionDetailAsync(string sessionId);

        /// <summary>
        /// Check if the given session is valid or not
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<bool>> IsValidSessionAsync(string sessionId);

        /// <summary>
        /// Keep Alive a given session
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<bool>> KeepAlive(string sessionId);

        /// <summary>
        /// Check if the user session exists in the EM session values and return the Logi session if found.
        /// </summary>
        /// <returns></returns>
        LogiServiceResponseDTO<string> CheckLogiSessionIdFromEMSessionValues();

        /// <summary>
        /// Generate a header key value pair for Admin Session Token
        /// </summary>
        /// <returns></returns>
        Task<Dictionary<string, IEnumerable<string>>> GenerateHeaderWithAdminToken();

        /// <summary>
        /// Get the Composer/Visual Data Discovery Token
        /// </summary>
        /// <returns></returns>
        Task<Dictionary<string, IEnumerable<string>>> GetDataDiscoveryToken();
    }
}
