using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Logi;
using System.Collections.Generic;
using System.Threading;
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
        /// <param name="ct"></param>
        /// <returns>IList<EmRoleResult></returns>
        Task<IList<EmRoleResult>> GetAllActiveStandardRoleAsync(CancellationToken ct);

        /// <summary>
        /// Fetch all logi group(s) which are already created.
        /// </summary>
        /// <param name="ct"></param>
        /// <returns>IList<LogiGroupResult></returns>
        Task<IList<LogiGroupResult>> GetAllLogiGroupAsync(CancellationToken ct);

        /// <summary>
        /// Persist logi group entity into database.
        /// </summary>
        /// <param name="logiGroups"></param>
        /// <param name="userId"></param>
        /// <param name="ct"></param>
        /// <returns>ISaveResult</returns>
        Task<ISaveResult> SaveLogiGroupsAsync(IEnumerable<LogiGroupDbOperation> logiGroups, int userId, CancellationToken ct);
    }
}
