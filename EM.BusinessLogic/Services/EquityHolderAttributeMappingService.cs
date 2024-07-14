using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.EquityHolderAttribute;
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
        private readonly IEquityHolderAttributeMappingRepository _equityHolderAttributeMappingRepo;

        public EquityHolderAttributeMappingService(IEquityHolderAttributeMappingRepository equityHolderAttributeMappingRepo)
        {
            _equityHolderAttributeMappingRepo = equityHolderAttributeMappingRepo;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingService.GetAllEquityHolderAttributeMappingForHistoryAsync"/>
        [Transaction]
        public async Task<IList<EquityHolderAttributeHistoryResult>> GetAllEquityHolderAttributeMappingForHistoryAsync(int companyId, decimal equityHolderId, decimal attributeId)
        {
            var result = await _equityHolderAttributeMappingRepo.GetAllEquityHolderAttributeMappingForHistoryAsync(companyId, equityHolderId, attributeId);
            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingService.UpdateEquityHolderAttributeMappingHistoricalDataAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdateEquityHolderAttributeMappingHistoricalDataAsync(int companyId, int userId, EquityHolderAttributeHistoryToUpdate historyToUpdate)
        {
            var result = await _equityHolderAttributeMappingRepo.UpdateEquityHolderAttributeMappingHistoricalDataAsync(userId, historyToUpdate, companyId);
            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingService.DeleteEquityHolderAttributeMappingHistoryAsync"/>
        [Transaction]
        public async Task<ISaveResult> DeleteEquityHolderAttributeMappingHistoryAsync(decimal mappingId, IList<EquityHolderAttributeValueType> historyIds, int userId, int companyId)
        {
            var result = await _equityHolderAttributeMappingRepo.DeleteEquityHolderAttributeMappingHistoryAsync(mappingId, historyIds, userId, companyId);
            return result;
        }

        [Transaction]
        public async Task<IList<EquityHolderAttributeAutoCompleteResult>> GetEquityHolderAttributeForAutocomplete(int companyId)
        {
            var result = await _equityHolderAttributeMappingRepo.GetEquityHolderAttributeForAutocomplete(companyId);
            return result;
        }
                
        /// <inheritdoc cref="IParticipantAttributeMappingService.GetParticipantAttributeValuesByIdAsync"/>
        [Transaction]
        public async Task<IList<EquityHolderAttributeEquityHolderMappingResult>> GetEquityHolderAttributeValuesByIdAsync(decimal equityholderAttributeId, decimal companyId)
        {
            var attributes = await _equityHolderAttributeMappingRepo.GetEquityHolderAttributeValuesByIdAsync(equityholderAttributeId, companyId);
            return attributes;
        }
    }
}
