using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    /// <summary>
    /// Expose the contract for working with service period override bulk update database operation..
    /// </summary>
    public interface IServicePeriodOverrideRepository
    {
        /// <summary>
        /// Create Service Override for selected grants
        /// </summary>
        /// <param name="servicePeriodOverride"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> CreateServiceOverridesAsync(IList<ServicePeriod> servicePeriodOverride, long userId, long companyId);

        /// <summary>
        /// Updates Service Override for selected grant(s)
        /// </summary>
        /// <param name="servicePeriodOverride"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateServiceOverridesAsync(IList<ServicePeriodUpdate> servicePeriodOverride, long userId, long companyId);

        /// <summary>
        /// Fetch all service-period override data from database based on company, awards, & options And return to client.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns><list type="ServicePeriod"</returns>
        Task<IList<ServicePeriodGet>> GetServicePeriodOverridesAsync(long companyId, long[] awardIds, long[] optionIds);

        /// <summary>
        /// Deletes the selected service period override(s)
        /// </summary>
        /// <param name="overrideIds"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteServicePeriodOverridesAsync(long[] overrideIds, long companyId);
    }
}
