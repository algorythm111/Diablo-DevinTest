using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IForfeitureRateOverrideRepository
    {
        /// <summary>
        /// Fetch all Grant Forfeiture Rate override data from database based on company, awards, & options And return to client.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns><list type="ForfeitureRateOverride"</returns>
        Task<IList<ForfeitureRateOverride>> GetForfeitureRateOverrideAsync(long companyId, long[] awardIds, long[] optionIds);

        /// <summary>
        /// Delete forfeiture-rate override(s) for a company.
        /// </summary>
        /// <param name="overrideIds"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteForfeitureRateOverridesAsync(long[] overrideIds, long companyId);
    }
}
