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
    }
}
