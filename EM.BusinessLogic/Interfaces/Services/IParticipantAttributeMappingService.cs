using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ParticipantAttribute;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Services
{
    /// <summary>
    /// Expose the contract for working with participant attribute mapping business operation.
    /// </summary>
    public interface IParticipantAttributeMappingService
    {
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
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdatePaMappingHistoricalDataAsync(int companyId, int userId, ParticipantAttributeHistoryToUpdate historyToUpdate);

        /// <summary>
        /// Delete historic data of PA Mapping.
        /// </summary>
        /// <param name="mappingId"></param>
        /// <param name="historyIds"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeletePaMappingHistoryAsync(decimal mappingId, IList<ParticipantAttributeValueType> historyIds, int userId);

        /// <summary>
        /// Get Participant attribute for the autocomplete
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<ParticipantAttributeAutoCompleteResult>> GetParticipantAttributeForAutocomplete(int companyId);
        /// <summary>
        /// Returns all the participant attribute mapping values of a specified participant attribute and company.
        /// </summary>
        /// <param name="participantAttributeId"></param>
        /// <param name="companyId"></param>
        Task<IList<ParticipantAttributeParticipantMappingResult>> GetParticipantAttributeValuesByIdAsync(decimal participantAttributeId, decimal companyId);
    }
}
