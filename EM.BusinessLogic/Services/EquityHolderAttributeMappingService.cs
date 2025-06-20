using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.EquityHolderAttribute;
using Datadog.Trace.Annotations;
using System.Collections.Generic;
using System.Threading.Tasks;
using EM.BusinessLogic.Taxes;
using System;
using System.Linq;

namespace EM.BusinessLogic.Services
{
    /// <summary>
    /// Defining the contract for working with participant attribute business operation.
    /// </summary>
    public class EquityHolderAttributeMappingService : IEquityHolderAttributeMappingService
    {
        private readonly IEquityHolderAttributeMappingRepository _equityHolderAttributeMappingRepo;
        private readonly IAccountingRepository _accountingRepository;
        private readonly IEquityHolderRepository _equityHolderRepository;

        public EquityHolderAttributeMappingService(IEquityHolderAttributeMappingRepository equityHolderAttributeMappingRepo, IAccountingRepository accountingRepository, IEquityHolderRepository equityHolderRepository)
        {
            _equityHolderAttributeMappingRepo = equityHolderAttributeMappingRepo;
            _accountingRepository = accountingRepository;
            _equityHolderRepository = equityHolderRepository;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingService.GetAllEquityHolderAttributeMappingForHistoryAsync"/>
        [Trace]
        public async Task<IList<EquityHolderAttributeHistoryResult>> GetAllEquityHolderAttributeMappingForHistoryAsync(int companyId, decimal equityHolderId, decimal attributeId)
        {
            var result = await _equityHolderAttributeMappingRepo.GetAllEquityHolderAttributeMappingForHistoryAsync(companyId, equityHolderId, attributeId);
            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingService.UpdateEquityHolderAttributeMappingHistoricalDataAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateEquityHolderAttributeMappingHistoricalDataAsync(int companyId, int userId, EquityHolderAttributeHistoryToUpdate historyToUpdate)
        {
            var result = await _equityHolderAttributeMappingRepo.UpdateEquityHolderAttributeMappingHistoricalDataAsync(userId, historyToUpdate, companyId);
            if (result.Successful && historyToUpdate.Histories.Count() > 0)
            {
                SetEntityCode(historyToUpdate.Histories.FirstOrDefault().MappingId, companyId, userId);
            }
            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingService.DeleteEquityHolderAttributeMappingHistoryAsync"/>
        [Trace]
        public async Task<ISaveResult> DeleteEquityHolderAttributeMappingHistoryAsync(decimal mappingId, IList<EquityHolderAttributeValueType> historyIds, int userId, int companyId)
        {
            var result = await _equityHolderAttributeMappingRepo.DeleteEquityHolderAttributeMappingHistoryAsync(mappingId, historyIds, userId, companyId);
            if (result.Successful)
            {
                SetEntityCode(mappingId, companyId, userId);
            }
            return result;
        }

        [Trace]
        public async Task<IList<EquityHolderAttributeAutoCompleteResult>> GetEquityHolderAttributeForAutocomplete(int companyId)
        {
            var result = await _equityHolderAttributeMappingRepo.GetEquityHolderAttributeForAutocomplete(companyId);
            return result;
        }
                
        /// <inheritdoc cref="IParticipantAttributeMappingService.GetParticipantAttributeValuesByIdAsync"/>
        [Trace]
        public async Task<IList<EquityHolderAttributeEquityHolderMappingResult>> GetEquityHolderAttributeValuesByIdAsync(decimal equityholderAttributeId, decimal companyId)
        {
            var attributes = await _equityHolderAttributeMappingRepo.GetEquityHolderAttributeValuesByIdAsync(equityholderAttributeId, companyId);
            return attributes;
        }

        [Trace]
        private void SetEntityCode(decimal mappingId, int companyId, int userId)
        {

            if(_accountingRepository == null || _equityHolderRepository == null) return;

            var driver = _accountingRepository.GetTaxRateDriver(companyId);
            var taxRateDriverAttributeId = driver?.TaxRateDriver;
            if (!taxRateDriverAttributeId.HasValue) return;

            decimal equityHolderId = _equityHolderAttributeMappingRepo.GetEquityHolderIdFromMappingId(mappingId);

            // Delete Existing Entities
            _equityHolderRepository.DeleteTaxEntities((int)equityHolderId);

            // Get all Tax Driver EquityHolder attributes
            var taxRateDriverAttributeValues = _equityHolderRepository.GetTaxDriverEquityHolderAttributeValues(companyId, equityHolderId, taxRateDriverAttributeId.Value);

            // Create Tax entities if not present
            foreach (var attr in taxRateDriverAttributeValues)
            {

                if (string.IsNullOrWhiteSpace(attr.Value)) continue;

                var taxEntity = _accountingRepository.GetTaxEntityByCode(companyId, attr.Value);
                var taxEntityId = -1;
                if (taxEntity == null)
                {
                    var taxEntityToAdd = new TaxEntity()
                    {
                        TaxEntityCode = attr.Value,
                        TaxEntityDescription = driver?.TaxRateDriverName,
                        CorporateDefault = false,
                        companyId = companyId,
                        LastModUserId = userId
                    };

                    taxEntityId = _accountingRepository.SaveTaxEntity(taxEntityToAdd, companyId, true).CreatedIds.FirstOrDefault();
                }
                else
                {
                    taxEntityId = taxEntity.Id;
                }

                if (taxEntityId > 0)
                {
                   _equityHolderRepository.UpdateTaxEntity((int)equityHolderId, (DateTime)attr.AsOfDate, taxEntityId, userId);
                }
            }

        }
    }
}
