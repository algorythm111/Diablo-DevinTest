using EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    /// <summary>
    /// Expose the contract for working with fair value override bulk update database operation..
    /// </summary>
    public interface IFairValueOverrideRepository
    {
        /// <summary>
        /// Fetch all fair value override data from database based on company, awards, & options And return to client.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns><list type="FairValueOverride"</returns>
        Task<IList<FairValueOverride>> GetFairValueOverridesAsync(long companyId, long[] awardIds, long[] optionIds);
    }
}
