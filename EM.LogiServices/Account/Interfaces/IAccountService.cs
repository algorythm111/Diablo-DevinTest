using EM.DTO.LOGI;
using System.Threading.Tasks;

namespace EM.LogiServices.Account.Interfaces
{
    public interface IAccountService
    {
        /// <summary>
        /// Get Logi Symphony account by its name 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="sessionId"></param>
        /// <returns>Response of Account data </returns>
        Task<LogiAPIResponseDTO<AccountDataDTO>> GetAccountByName(string name, string sessionId);

        /// <summary>
        /// Creates a new Account in Logi Symphony corresponding to a user in EM 
        /// </summary>
        /// <param name="userDetail"></param>
        /// <param name="sessionId"></param>
        /// <returns>Response of Account data </returns>
        Task<LogiAPIResponseDTO<AccountDataDTO>> CreateAccount(UserDetailDTO userDetail, string sessionId);

    }
}
