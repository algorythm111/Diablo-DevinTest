using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.EquityHolderAttribute;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    /// <summary>
    /// Expose the contract for working with equity-holder attribute database operation.
    /// </summary>
    public interface IEquityHolderAttributeRepository
    {
        /// <summary>
        /// Create a new equity-holder attribute.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="newEquityHolderAttribute"></param>
        /// <returns></returns>
        Task<ISaveResult> CreateEquityHolderAttributeAsync(int userId, int companyId, EquityHolderAttributeToCreate newEquityHolderAttribute);

        /// <summary>
        /// Returns all the equity-holder attributes of a specified company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<EquityHolderAttributeResult>> GetAllEquityHolderAttributesAsync(int companyId);

        /// <summary>
        /// Returns the equity-holder attributes of a specified company and Id.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<EquityHolderAttributeResult> GetEquityHolderAttributeByIdAsync(decimal id, decimal companyId);

        /// <summary>
        /// Update equity-holder attribute.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="newEquityHolderAttribute"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateEquityHolderAttributeAsync(int userId, int companyId, EquityHolderAttributeToUpdate newEquityHolderAttribute);


        /// <summary>
        /// Delete equity-holder attribute.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteEquityHolderAttributeAsync(decimal id, decimal companyId);

        /// <summary>
        /// Update equity-holder attribute display order
        /// </summary>
        /// <param name="newEquityHolderAttributeDisplayOrders"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateEquityHolderAttributeDisplayOrderAsync(IList<EquityHolderAttributeDisplayOrderToUpdate> newEquityHolderAttributeDisplayOrders, int companyId, int userId);
        /// <summary>
        /// Get EQ Attribute name
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<EquityHolderAttributeNameResult>> GetParticipantAttributeNamesAsync(decimal companyId);
    }
}
