using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ParticipantAttribute;
using System.Collections.Generic;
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
        Task<IList<ParticipantAttributeMappingHistoryResult>> GetAllPaMappingForHistoryAsync(int companyId,
            int equityHolderId, decimal attributeId);

        /// <summary>
        /// Update historic data of PA Mapping.
        /// </summary>
        /// <param name="historyToUpdate"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdatePaMappingHistoricalDataAsync(ParticipantAttributeMappingHistoryToUpdate historyToUpdate);

        /// <summary>
        /// Delete historic data of PA Mapping.
        /// </summary>
        /// <param name="historyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeletePaMappingHistoryAsync(decimal historyId);
    }
}
