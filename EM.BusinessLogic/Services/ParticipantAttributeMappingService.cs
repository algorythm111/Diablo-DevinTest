using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    /// <summary>
    /// Defining the contract for working with participant attribute business operation.
    /// </summary>
    public class ParticipantAttributeMappingService : IParticipantAttributeMappingService
    {
        private readonly IParticipantAttributeMappingRepository _participantAttributeMappingRepo;

        public ParticipantAttributeMappingService(IParticipantAttributeMappingRepository participantAttributeMappingRepo)
        {
            _participantAttributeMappingRepo = participantAttributeMappingRepo;
        }

        /// <inheritdoc cref="IParticipantAttributeMappingService.GetAllPaMappingForHistoryAsync"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeHistoryResult>> GetAllPaMappingForHistoryAsync(int companyId, decimal equityHolderId, decimal attributeId)
        {
            var result = await _participantAttributeMappingRepo.GetAllPaMappingForHistoryAsync(companyId, equityHolderId, attributeId);
            return result;
        }

        /// <inheritdoc cref="IParticipantAttributeMappingService.UpdatePaMappingHistoricalDataAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdatePaMappingHistoricalDataAsync(int companyId, int userId, ParticipantAttributeHistoryToUpdate historyToUpdate)
        {
            var result = await _participantAttributeMappingRepo.UpdatePaMappingHistoricalDataAsync(userId, historyToUpdate);
            return result;
        }

        /// <inheritdoc cref="IParticipantAttributeMappingService.DeletePaMappingHistoryAsync"/>
        [Transaction]
        public async Task<ISaveResult> DeletePaMappingHistoryAsync(decimal mappingId, IEnumerable<decimal> historyIds, int userId)
        {
            var result = await _participantAttributeMappingRepo.DeletePaMappingHistoryAsync(mappingId, historyIds, userId);
            return result;
        }

        /// <inheritdoc cref="IParticipantAttributeMappingService.GetParticipantAttributeValuesByIdAsync"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeParticipantMappingResult>> GetParticipantAttributeValuesByIdAsync(decimal participantAttributeId, decimal companyId)
        {
            var attributes = await _participantAttributeMappingRepo.GetParticipantAttributeValuesByIdAsync(participantAttributeId, companyId);
            return attributes;
        }
    }
}
