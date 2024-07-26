using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;
using System.Net;
using System.Threading;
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

        /// <summary>
        /// Returns all the grant attributes datatypes.
        /// </summary>
        /// <param name=""></param>
        Task<IList<GrantAttributeDataTypeResult>> GetGrantAttributeDataTypeAsync();

        /// <summary>
        /// Returns all the grant attributes list value by attributeid.
        /// </summary>
        /// <param name="attributeId"></param>
        /// <param name="companyId"></param>
        Task<IList<GrantAttributeListValueResult>> GetGrantAttributeListValueAsync(decimal attributeId, int companyId);

        /// <summary>
        /// Update display order of Grant Attribute
        /// </summary>
        /// <param name="newGrantAttributeDisplayOrders"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateAttributeDisplayOrderAsync(IList<GrantAttributeDisplayOrderToUpdate> newGrantAttributeDisplayOrders, int companyId, int userId, CancellationToken ct);

        /// <summary>
        /// Updates a grant attribute
        /// </summary>
        /// <param name="grantAttributeToUpdate"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateGrantAttributeAsync(GrantAttributeToUpdate grantAttributeToUpdate, int companyId, int userId);

        /// <summary>
        /// Deletes the grant attribute with given Id
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteGrantAttributeAsync(decimal Id, int companyId);

        /// <summary>
        /// Gets a grant attribute by Id
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<GrantAttributeResult> GetGrantAttributeByIdAsync(decimal Id, int companyId);
    }
}
