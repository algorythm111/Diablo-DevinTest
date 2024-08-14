using EM.DTO.Logi;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface ILogiAccountService
    {
        /// <summary>
        /// Creates a logi account if not exist. Returns session id.
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<string>> AccountSession(LogiAccountDto account);
    }
}
