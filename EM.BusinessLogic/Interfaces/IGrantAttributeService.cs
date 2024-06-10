using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces
{
    /// <summary>
    /// Expose the contract for working with grant attribute business operation.
    /// </summary>
    public interface IGrantAttributeService
    {
        /// <summary>
        /// Validating & processing business operation for creating a new grant attribute.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="newGrantAttribute"></param>
        /// <returns></returns>
        Task<ISaveResult> CreateGrantAttributeAsync(GrantAttributeToCreate newGrantAttribute, int companyId, int userId);

        /// <summary>
        /// Returns all the grant attributes of a specified company.
        /// </summary>
        /// <param name="companyId"></param>
        Task<IList<GrantAttributeResult>> GetGrantAttributesAsync(int companyId);
    }
}
