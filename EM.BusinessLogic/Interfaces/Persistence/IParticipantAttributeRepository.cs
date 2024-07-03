using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ParticipantAttribute;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    /// <summary>
    /// Expose the contract for working with participant attribute database operation.
    /// </summary>
    public interface IParticipantAttributeRepository
    {
        /// <summary>
        /// Create a new participant attribute.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="newParticipantAttribute"></param>
        /// <returns></returns>
        Task<ISaveResult> CreateParticipantAttributeAsync(int userId, int companyId, ParticipantAttributeToCreate newParticipantAttribute);

        /// <summary>
        /// Returns all the participant attributes of a specified company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<ParticipantAttributeResult>> GetAllParticipantAttributesAsync(int companyId);

        /// <summary>
        /// Get max display order of existing participant attributes for a company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        decimal GetMaxDisplayOrder(int companyId);

        /// <summary>
        /// Get count of existing participant attributes for a company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        int GetCount(int companyId);

        /// <summary>
        /// Returns weather the name is being used by other participants in same company.
        /// </summary>
        /// <param name="companyId"Company Id></param>
        /// <param name="excludeId">Except this id</param>
        /// <param name="name">Name that need to be checked</param>
        /// <returns></returns>
        bool IsNameTakenByOthers(int companyId, string name, decimal? excludeId);

        /// <summary>
        /// Returns the participant attributes of a specified company and Id.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ParticipantAttributeResult> GetParticipantAttributeByIdAsync(decimal id, decimal companyId);

        /// <summary>
        /// Update participant attribute.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="newParticipantAttribute"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateParticipantAttributeAsync(int userId, int companyId, ParticipantAttributeToUpdate newParticipantAttribute, bool defaultAsOfDate = false);


        /// <summary>
        /// Delete participant attribute.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteParticipantAttributeAsync(decimal id, decimal companyId);
        
        /// <summary>
        /// Update participant attribute display order
        /// </summary>
        /// <param name="newParticipantAttributeDisplayOrders"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdatePADisplayOrderAsync(IList<ParticipantAttributeDisplayOrderToUpdate> newParticipantAttributeDisplayOrders, int companyId, int userId);
    }
}
