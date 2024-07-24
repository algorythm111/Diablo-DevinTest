using EM.DTO.LOGI;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces
{
    public interface ILogiAccountService
    {
        /// <summary>
        /// Creates a logi account if not exist. Returns session id.
        /// </summary>
        /// <param name="loginName"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <param name="securityLevel"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<string>> LogiAccountSession(string loginName, int userId, int companyId, int roleId, int securityLevel);
    }
}
