using EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride;
using EM.BusinessLogic.Interfaces.Results;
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
        /// Fetch all fair value override data for awards from database based on company, & awards And return to client.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <returns><list type="FairValueOverride"</returns>
        Task<IList<FairValueOverride>> GetFairValueOverridesForAwardsAsync(long companyId, long[] awardIds);

        /// <summary>
        /// Fetch all fair value override data for options from database based on company, & options And return to client.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="optionIds"></param>
        /// <returns><list type="FairValueOverride"</returns>
        Task<IList<FairValueOverride>> GetFairValueOverridesForOptionsAsync(long companyId, long[] optionIds);

        /// <summary>
        /// Deletes the selected fair value override(s)
        /// </summary>
        /// <param name="deleteFairValueOverrides"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteFairValueOverridesAsync(IList<FairValueOverrideDelete> deleteFairValueOverrides, long companyId);

        /// <summary>
        /// Adds new fair values override(s) in the database for grants based on a  particular company.
        /// </summary>
        /// <param name="fairValueOverrides"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> AddFairValueOverridesAsync(IList<FairValueOverrideAdd> fairValueOverrides, long companyId, long userId);

        /// <summary>
        /// Updates fair values override(s) in the database for grants based on a  particular company.
        /// </summary>
        /// <param name="fairValueOverrides"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateFairValueOverridesAsync(IList<FairValueOverrideUpdate> fairValueOverrides, long companyId, long userId);
    }
}
