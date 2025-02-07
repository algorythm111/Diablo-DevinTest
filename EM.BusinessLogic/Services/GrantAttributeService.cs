using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using Datadog.Trace.Annotations;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.DTO.GrantAttribute;

namespace EM.BusinessLogic.Services
{
    /// <summary>
    /// Defining the contract for working with grant attribute business operation.
    /// </summary>
    public class GrantAttributeService : IGrantAttributeService
    {
        private readonly IGrantAttributeRepository _grantAttributeRepo;
        private readonly IGrantAttributeMappingRepository _grantAttributeMappingRepo;

        public GrantAttributeService(IGrantAttributeRepository grantAttributeRepo, IGrantAttributeMappingRepository grantAttributeMappingRepo)
        {
            _grantAttributeRepo = grantAttributeRepo;
            _grantAttributeMappingRepo = grantAttributeMappingRepo;
        }

        /// <inheritdoc cref="IGrantAttributeService.CreateGrantAttributeAsync"/>
        [Trace]
        public async Task<ISaveResult> CreateGrantAttributeAsync(GrantAttributeToCreate newGrantAttribute, int companyId, int userId)
        {
            return await _grantAttributeRepo.CreateGrantAttributeAsync(userId, companyId, newGrantAttribute);
        }

        /// <inheritdoc cref="IGrantAttributeService.UpdateGrantAttributeAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateGrantAttributeAsync(GrantAttributeToUpdate grantAttributeToUpdate, int companyId, int userId)
        {
            var result = await _grantAttributeRepo.UpdateGrantAttributeAsync(userId, companyId, grantAttributeToUpdate);
            return result;
        }

        /// <inheritdoc cref="IGrantAttributeService.DeleteGrantAttributeAsync"/>
        [Trace]
        public async Task<ISaveResult> DeleteGrantAttributeAsync(decimal Id, int companyId)
        {
            return await _grantAttributeRepo.DeleteGrantAttributeAsync(Id, companyId);
        }

        /// <inheritdoc cref="IGrantAttributeService.GetGrantAttributesAsync"/>
        [Trace]
        public async Task<GrantAttributeResult> GetGrantAttributeByIdAsync(decimal Id, int companyId)
        {
            var grantAttribute = await _grantAttributeRepo.GetGrantAttributeByIdAsync(Id, companyId);
            return grantAttribute;
        }

        /// <inheritdoc cref="IGrantAttributeService.GetGrantAttributesAsync"/>
        [Trace]
        public async Task<IList<GrantAttributeResult>> GetGrantAttributesAsync(int companyId, CancellationToken ct)
        {
            var attributes = await _grantAttributeRepo.GetAllGrantAttributesAsync(companyId, ct);
            return attributes;
        }

        /// <inheritdoc cref="IGrantAttributeService.GetGrantAttributeListValueAsync"/>
        [Trace]
        public async Task<IList<GrantAttributeListValueResult>> GetGrantAttributeListValueAsync(decimal attributeId, int companyId, CancellationToken ct)
        {
            var listValue = await _grantAttributeRepo.GetGrantAttributeListValueAsync(attributeId, companyId, ct);
            return listValue;
        }

        /// <inheritdoc cref="IGrantAttributeService.UpdateAttributeDisplayOrderAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateAttributeDisplayOrderAsync(IList<GrantAttributeDisplayOrderToUpdate> newGrantAttributeDisplayOrders, int companyId, int userId, CancellationToken ct)
        {
            var result = await _grantAttributeRepo.UpdateAttributeDisplayOrderAsync(newGrantAttributeDisplayOrders, companyId, userId, ct);
            return result;
        }

        /// <inheritdoc cref="IGrantAttributeService.GetGrantAttributeForAutocomplete"/>
        [Trace]
        public async Task<IList<GrantAttributeAutoCompleteResult>> GetGrantAttributeForAutocomplete(int companyId)
        {
            var result = await _grantAttributeRepo.GetGrantAttributeForAutocomplete(companyId);
            return result;
        }

        /// <inheritdoc cref="IGrantAttributeService.GetGrantAttributeNamesAsync"/>
        [Trace]
        public async Task<IList<GrantAttributeNameResult>> GetGrantAttributeNamesAsync(long companyId)
        {
            var result = await _grantAttributeRepo.GetGrantAttributeNamesAsync(companyId);
            return result;
        }

        /// <inheritdoc cref="IGrantAttributeService.GetGrantAttributeValuesByIdAsync"/>
        [Trace]
        public async Task<IList<GrantAttributeValuesMappingResult>> GetGrantAttributeValuesByIdAsync(decimal grantAttributeId, decimal companyId)
        {
            var attributes = await _grantAttributeMappingRepo.GetGrantAttributeValuesByIdAsync(grantAttributeId, companyId);
            return attributes;
        }
    }
}
