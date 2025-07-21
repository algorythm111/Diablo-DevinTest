using EM.BusinessLogic.Transactions;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces
{
    /// <summary>
    /// Expose the contract for working with Custom Attribute Filter Repository.
    /// </summary>
    public interface ICustomAttributeFilterRepository
    {
        /// <summary>
        /// Retrieves a list of award IDs that match the specified custom attribute filters for a given company.
        /// </summary>
        /// <param name="grantAttributes"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<List<long>> GetAwardsForCustomAttribute(List<CustomAttributeFilter> grantAttributes, long companyId);

        /// <summary>
        /// Retrieves a list of equity holders' values filtered by specified participant attributes for a given company.
        /// </summary>
        /// <param name="participantAttributeFilters">A list of filters to apply to participant attributes. Each filter specifies criteria that must be met by the
        /// equity holders.</param>
        /// <param name="companyId">The unique identifier of the company for which to retrieve equity holders.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of decimal values
        /// representing the filtered equity holders.</returns>
        Task<List<decimal>> GetFilteredEquityHolders(List<CustomAttributeFilter> participantAttributeFilters, long companyId);
    }
}
