using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
        /// Updates forfeiture rate override to the grant in the database based on forfeitureRateOverrides,userId and companyId
        /// </summary>
        /// <param name="updateForfeitureRateOverrides"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateForfeitureRateOverridesAsync(IList<ForfeitureRateOverrideUpdate> forfeitureRateOverrides, long userId, long companyId);


        /// <summary>
        /// Updates forfeiture rate override to the grant in the database based on forfeitureRateOverrides,userId and companyId
        /// </summary>
        /// <param name="createForfeitureRateOverrides"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> CreateForfeitureRateOverridesAsync(IList<ForfeitureRateOverrideCreate> forfeitureRateOverrides, long userId, long companyId);

        /// <summary>
        /// Delete forfeiture-rate override(s) for a company.
        /// </summary>
        /// <param name="overrideIds"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteForfeitureRateOverridesAsync(long[] overrideIds, long companyId);
    }
}
