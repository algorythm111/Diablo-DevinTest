
using EM.DTO.Logi;
using System.Threading.Tasks;

namespace EM.LogiServices.Common
{
    public interface ILogiAPIUserSessionManagement
    {
        Task<string> GetAdminSessionTokenAsync();

        Task<LogiAPIResponseDTO<bool>> DeleteUserSessionAsync(string accountId);

        Task<LogiAPIResponseDTO<LogiSessionDataDTO>> GetSessionDetailAsync(string sessionId);

        Task<LogiAPIResponseDTO<bool>> IsValidSessionAsync(string sessionId);

        Task<LogiAPIResponseDTO<bool>> KeepAlive(string sessionId);

        Task<LogiAPIResponseDTO<string>> GetLogiCurrentSessionIdFromEMSessionValues();

        Task<LogiAPIResponseDTO<string>> SetLogiSessionIdWithEMSession();


    }
}
