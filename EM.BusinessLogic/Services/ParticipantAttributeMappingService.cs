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
        public async Task<IList<ParticipantAttributeMappingHistoryResult>> GetAllPaMappingForHistoryAsync(int companyId, int equityHolderId, decimal attributeId)
        {
            var result = await _participantAttributeMappingRepo.GetAllPaMappingForHistoryAsync(companyId, equityHolderId, attributeId);
            return result;
        }

        /// <inheritdoc cref="IParticipantAttributeMappingService.UpdatePaMappingHistoricalDataAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdatePaMappingHistoricalDataAsync(ParticipantAttributeMappingHistoryToUpdate historyToUpdate)
        {
            var result = await _participantAttributeMappingRepo.UpdatePaMappingHistoricalDataAsync(historyToUpdate);
            return result;
        }

        /// <inheritdoc cref="IParticipantAttributeMappingService.DeletePaMappingHistoryAsync"/>
        [Transaction]
        public async Task<ISaveResult> DeletePaMappingHistoryAsync(decimal historyId)
        {
            var result = await _participantAttributeMappingRepo.DeletePaMappingHistoryAsync(historyId);
            return result;
        }
    }
}
