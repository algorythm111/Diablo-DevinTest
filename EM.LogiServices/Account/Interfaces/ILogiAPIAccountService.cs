using EM.DTO.Logi;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Account.Interfaces
{
    public interface ILogiApiAccountService
    {
        /// <summary>
        /// Get Logi Symphony account by its name 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="sessionId"></param>
        /// <returns>Response of Account data </returns>
        Task<LogiAPIResponseDTO<LogiAccountDataDTO>> GetAccountByName(string name, string sessionId);

        /// <summary>
        /// Creates a new Account in Logi Symphony corresponding to a user in EM 
        /// </summary>
        /// <param name="userDetail"></param>
        /// <param name="sessionId"></param>
        /// <returns>Response of Account data </returns>
        Task<LogiAPIResponseDTO<LogiAccountDataDTO>> CreateAccount(LogiUserDetailDTO userDetail, string sessionId);
        /// <summary>
        /// Update Custom Attribute for User
        /// </summary>
        /// <param name="logiAccountId"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="showParametersOnReports"></param>
        Task<bool> UpdateCustomAttribute(Guid logiAccountId, int companyId, int userId, int showParametersOnReports);
        /// <summary>
        /// Set Default Project to User
        /// </summary>
        /// <param name="logiUserId"></param>
        /// <param name="defaultProjectId"></param>
        /// <returns>bool</returns>
        Task<LogiAPIResponseDTO<bool>> SetDefaultProjectToUser(Guid logiUserId, Guid defaultProjectId);
        /// <summary>
        /// Get Default Project by name
        /// </summary>
        /// <returns>List<LogiProjectDataDto></returns>
        Task<LogiAPIResponseDTO<List<LogiProjectDataDto>>> GetAllProjects();

        /// <summary>
        /// Get Logi Composer By Name
        /// </summary>
        /// <param name="name"></param>
        /// <param name="adminToken"></param>
        Task<LogiAPIResponseDTO<ComposerByName>> GetLogiComposerByName(string name, string adminToken);
    }
}
