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
    public class EquityHolderAttributeMappingService : IEquityHolderAttributeMappingService
    {
        private readonly IEquityHolderAttributeMappingRepository _participantAttributeMappingRepo;

        public EquityHolderAttributeMappingService(IEquityHolderAttributeMappingRepository participantAttributeMappingRepo)
        {
            _participantAttributeMappingRepo = participantAttributeMappingRepo;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingService.GetAllPaMappingForHistoryAsync"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeHistoryResult>> GetAllPaMappingForHistoryAsync(int companyId, decimal equityHolderId, decimal attributeId)
        {
            var result = await _participantAttributeMappingRepo.GetAllPaMappingForHistoryAsync(companyId, equityHolderId, attributeId);
            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingService.UpdatePaMappingHistoricalDataAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdatePaMappingHistoricalDataAsync(int companyId, int userId, ParticipantAttributeHistoryToUpdate historyToUpdate)
        {
            var result = await _participantAttributeMappingRepo.UpdatePaMappingHistoricalDataAsync(userId, historyToUpdate, companyId);
            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingService.DeletePaMappingHistoryAsync"/>
        [Transaction]
        public async Task<ISaveResult> DeletePaMappingHistoryAsync(decimal mappingId, IList<ParticipantAttributeValueType> historyIds, int userId, int companyId)
        {
            var result = await _participantAttributeMappingRepo.DeletePaMappingHistoryAsync(mappingId, historyIds, userId, companyId);
            return result;
        }

        [Transaction]
        public async Task<IList<ParticipantAttributeAutoCompleteResult>> GetParticipantAttributeForAutocomplete(int companyId)
        {
            var result = await _participantAttributeMappingRepo.GetParticipantAttributeForAutocomplete(companyId);
            return result;
        }
    }
}
