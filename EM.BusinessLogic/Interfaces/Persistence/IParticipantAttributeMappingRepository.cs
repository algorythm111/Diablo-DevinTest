using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ParticipantAttribute;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    /// <summary>
    /// Expose the contract for working with participant attribute mapping database operation.
    /// </summary>
    public interface IParticipantAttributeMappingRepository
    {
        /// <summary>
        /// Returns all the participant attribute labels of a specified company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        IList<ParticipantAttributeMappingResult> GetAllParticipantAttributesLabels(int companyId,
            int equityHolderId);

        /// <summary>
        /// Updating participant attribute mapping value of a specified company & participant.
        /// </summary>
        /// <param name="equityHolder"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        void UpdateParticipantAttribute(EquityHolder equityHolder, int userId, int companyId);

        /// <summary>
        /// Get participant attribute Mapping from Participant Attribute Id.
        /// </summary>
        /// <returns></returns>
        Task<IList<ParticipantAttributeMappingResult>> GetParticipantAttributeMappingByParticipantIdAsync(decimal participantAttributeId);

        /// <summary>
        /// Get PA Mapping value including historical values.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="equityHolderId"></param>
        /// <param name="attributeId"></param>
        /// <returns></returns>
        Task<IList<ParticipantAttributeHistoryResult>> GetAllPaMappingForHistoryAsync(int companyId, decimal equityHolderId, decimal attributeId);

        /// <summary>
        /// Update historic data of PA Mapping.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="historyToUpdate"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdatePaMappingHistoricalDataAsync(int userId, ParticipantAttributeHistoryToUpdate historyToUpdate);

        /// <summary>
        /// Delete historic data of PA Mapping.
        /// </summary>
        /// <param name="historyIds"></param>
        /// <param name="mappingId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeletePaMappingHistoryAsync(decimal mappingId, IList<ParticipantAttributeValueType> historyIds, int userId);

        /// <summary>
        /// Get participant attribute Mapping from Participant Attribute Id for autocomplete.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<ParticipantAttributeAutoCompleteResult>> GetParticipantAttributeForAutocomplete(int companyId);
        /// <summary>
        /// Returns all the participant attribute mapping values of a specified participant attribute and company.
        /// </summary>
        /// <param name="participantAttributeId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<ParticipantAttributeParticipantMappingResult>> GetParticipantAttributeValuesByIdAsync(decimal participantAttributeId, decimal companyId);
    }
}
