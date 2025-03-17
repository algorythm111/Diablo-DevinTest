using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.BulkAccountingUpdate.Override.GrantInfoOverride;
using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    /// <summary>
    /// Expose the contract for working with grant database operation.
    /// </summary>
    public interface IGrantRepository
    {
        /// <summary>
        /// Returns all the grantInfo details of the selected grants.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns></returns>
        Task<IList<BulkGrantInfo>> GetGrantInfo(long companyId, List<long> awardIds, List<long> optionIds);

        /// <summary>
        /// Updates a grant info for selected grants
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="bulkGrantInfoToUpdate"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateGrantInfoAsync(int companyId, BulkGrantInfoToUpdate bulkGrantInfoToUpdate, List<long> awardIds, List<long> optionIds, int userId);

    }
}
