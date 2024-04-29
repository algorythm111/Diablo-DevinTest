using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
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
        public async Task<ISaveResult> DeletePaMappingHistoryAsync(decimal mappingId, NameValueCollection historyIdsFromRoute, int userId)
        {
            var keys = historyIdsFromRoute.AllKeys
                                                            .SelectMany(historyIdsFromRoute.GetValues, (k, v) => v);

            var historyIds = keys.Select(s => new { Success = decimal.TryParse(s, out var value), HistoryId = value })
                                                    .Where(c => c.Success)
                                                    .Select(s => s.HistoryId)
                                                    .ToArray();
            var result = await _participantAttributeMappingRepo.DeletePaMappingHistoryAsync(mappingId, historyIds, userId);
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
