using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Logi;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Logi
{
    /// <summary>
    /// Expose the contract for working with log-group repository database operation.
    /// </summary>
    public interface ILogiGroupRepository
    {
        /// <summary>
        /// Fetch all active & standard EM role(s) from database.
        /// </summary>
        /// <returns>IList<EmRoleResult></returns>
        Task<IList<EmRoleResult>> GetAllActiveStandardRoleAsync();

        /// <summary>
        /// Fetch all logi group(s) which are already created.
        /// </summary>
        /// <returns>IList<LogiGroupResult></returns>
        Task<IList<LogiGroupResult>> GetAllLogiGroupAsync();

        /// <summary>
        /// Persist logi group entity into database.
        /// </summary>
        /// <param name="logiGroups"></param>
        /// <param name="userId"></param>
        /// <returns>ISaveResult</returns>
        Task<ISaveResult> SaveLogiGroupsAsync(IEnumerable<LogiGroupDbOperation> logiGroups, int userId);
        /// <summary>
        /// Fetch Groups wrt Role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns>IList<LogiRoleGroupResult></returns>
        Task<IList<LogiRoleGroupResult>> GetRoleLogiGroups(decimal roleId);

        /// <summary>
        /// Add Logi Datasource mapping
        /// </summary>
        /// <param name="datasourceToCreate"></param>
        /// <returns></returns>
        Task<ISaveResult> AddUpdateDatasourceMapping(IEnumerable<LogiDatasourceMappingModel> datasourceToCreate);

        /// <summary>
        /// Update Composer Group Privileged Flag
        /// </summary>
        /// <param name="logiGroupId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateComposerGroupPrivilegeFlag(Guid logiGroupId);
    }
}
