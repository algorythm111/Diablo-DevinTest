using EM.DTO.Logi;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface ILogiUserRepository
    {
        /// <summary>
        /// Get Logi Account Id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>Guid</returns>
        Task<Guid> GetLogiAccountId(int userId);

        /// <summary>
        /// Get Logi Account Ids
        /// </summary>
        /// <param name="userIds"></param>
        /// <returns>Guids</returns>
        Task<IList<Guid>> GetLogiAccountIdAsync(IList<decimal> userIds);

        /// <summary>
        /// Get Name and Email of User
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>LogiUserDetailDTO</returns>
        LogiUserDetailDTO GetNameAndEmailOfUser(int userId);

        /// <summary>
        /// Update Logi User map table
        /// </summary>
        /// <param name="logiUser"></param>
        /// <param name="loggedInUserId"></param>
        /// <returns>bool</returns>
        bool UpdateLogiUserMapping(LogiUserMappingDto logiUser, int loggedInUserId);

        /// <summary>
        /// Get Logi Group Id and Composer Group Privilege flag
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="securityLevel"></param>
        /// <returns>LogiGroupComposerPrivilegesAddedDto</returns>
        Task<LogiGroupComposerPrivilegesAddedDto> GetLogiGroupIdAndPrivilegeFlag(int roleId, int securityLevel);
    }
}
