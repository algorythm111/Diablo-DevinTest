using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces
{
    /// <summary>
    /// Expose the contract for working with grant attribute database operation.
    /// </summary>
    public interface IGrantAttributeRepository
    {
        /// <summary>
        /// Create a new grant attribute.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="newGrantAttribute"></param>
        /// <returns></returns>
        Task<ISaveResult> CreateGrantAttributeAsync(int userId, int companyId, GrantAttributeToCreate newGrantAttribute);

        /// <summary>
        /// Returns all the grant attributes of a specified company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<GrantAttributeResult>> GetAllGrantAttributesAsync(int companyId);

        /// <summary>
        /// Returns all the grant attributes datatype.
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        Task<IList<GrantAttributeDataTypeResult>> GetGrantAttributeDataTypeAsync();

        /// <summary>
        /// Returns all the grant attributes list value by attributeid.
        /// </summary>
        /// <param name="attributeId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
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
    }
}
