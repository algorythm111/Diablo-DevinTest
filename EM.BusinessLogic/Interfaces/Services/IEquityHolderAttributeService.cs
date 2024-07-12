using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.EquityHolderAttribute;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Services
{
    /// <summary>
    /// Expose the contract for working with participant attribute business operation.
    /// </summary>
    public interface IEquityHolderAttributeService
    {

        /// <summary>
        /// Validating & processing business operation for creating a new EquityHolder attribute.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="newEquityHolderAttribute"></param>
        /// <returns></returns>
        Task<ISaveResult> CreateEquityHolderAttributeAsync(EquityHolderAttributeToCreate newEquityHolderAttribute, int companyId, int userId);

        /// <summary>
        /// Returns all the EquityHolder attributes of a specified company.
        /// </summary>
        /// <param name="companyId"></param>
        Task<IList<EquityHolderAttributeResult>> GetEquityHolderAttributesAsync(int companyId);

        /// <summary>
        /// Returns the EquityHolder attributes of a specified id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="companyId"></param>
        Task<EquityHolderAttributeResult> GetEquityHolderAttributeByIdAsync(decimal id, int companyId);

        /// <summary>
        /// Validating & processing business operation for updating EquityHolder attribute.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="newEquityHolderAttribute"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateEquityHolderAttributeAsync(EquityHolderAttributeToUpdate newEquityHolderAttribute, int companyId, int userId);

        /// <summary>
        /// Validating & processing business operation for Deleting EquityHolder attribute.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteEquityHolderAttributeAsync(decimal id, int companyId);

        /// <summary>
        /// Processing business operations for update EquityHolder attribute display order
        /// </summary>
        /// <param name="equityHolderAttributeDisplayOrderToUpdate"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateEquityHolderAttributeDisplayOrderAsync(IList<EquityHolderAttributeDisplayOrderToUpdate> equityHolderAttributeDisplayOrderToUpdate, int companyId, int userId);
        Task<IList<EquityHolderAttributeNameGetDto>> GetParticipantAttributeNamesAsync(decimal companyId);
    }
}
