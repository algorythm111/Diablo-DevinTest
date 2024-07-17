using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces
{
    public interface ILogiAccountService
    {
        /// <summary>
        /// Creates a logi account if not exist. Returns session id.
        /// </summary>
        /// <param name="loginId"></param>
        /// <param name="companyId"></param>
        /// <param name="roleId"></param>
        /// <param name="securityLevel"></param>
        /// <returns></returns>
        ISaveResult LogiAccountSession(string loginId, int companyId, int roleId, int securityLevel);
    }
}
