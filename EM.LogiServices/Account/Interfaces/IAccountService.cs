using EM.DTO.LOGI;
using System.Threading.Tasks;

namespace EM.LogiServices.Account.Interfaces
{
    public interface IAccountService
    {
        /// <summary>
        /// Get Logi Symphony account by its name 
        /// </summary>
        /// <param name="Id"></param>
        /// <returns>Response of Account data </returns>
        Task<LogiAPIResponseDTO<AccountDataDTO>> GetAccountByName(string name, string sessionId);

        /// <summary>
        /// Creates a new Account in Logi Symphony corresponding to a user in EM 
        /// </summary>
        /// <param name="emailAddress"></param>
        /// <param name="userName"></param>
        /// <param name="seatKind"></param>
        /// <param name="password"></param>
        /// <returns>Response of Account data </returns>
        Task<LogiAPIResponseDTO<AccountDataDTO>> CreateAccount(string name, int userId, int companyId, string sessionId);

    }
}
