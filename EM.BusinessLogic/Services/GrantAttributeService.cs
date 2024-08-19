using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    /// <summary>
    /// Defining the contract for working with grant attribute business operation.
    /// </summary>
    public class GrantAttributeService : IGrantAttributeService
    {
        private const string LimitReachedMessage = "Only 150 grant attributes can be defined.";
        private const string NameAlreadyExists = "Grant Attribute name already exists.";
        private const int LimitReached = 150;

        private readonly IGrantAttributeRepository _grantAttributeRepo;

        public GrantAttributeService(IGrantAttributeRepository grantAttributeRepo)
        {
            _grantAttributeRepo = grantAttributeRepo;
        }

        /// <inheritdoc cref="IGrantAttributeService.CreateGrantAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> CreateGrantAttributeAsync(GrantAttributeToCreate newGrantAttribute, int companyId, int userId)
        {
            return await _grantAttributeRepo.CreateGrantAttributeAsync(userId, companyId, newGrantAttribute);
        }

        /// <inheritdoc cref="IGrantAttributeService.UpdateGrantAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdateGrantAttributeAsync(GrantAttributeToUpdate grantAttributeToUpdate, int companyId, int userId)
        {
            var result = await _grantAttributeRepo.UpdateGrantAttributeAsync(userId, companyId, grantAttributeToUpdate);
            return result;
        }

        /// <inheritdoc cref="IGrantAttributeService.DeleteGrantAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> DeleteGrantAttributeAsync(decimal Id, int companyId)
        {
            return await _grantAttributeRepo.DeleteGrantAttributeAsync(Id, companyId);
        }

        /// <inheritdoc cref="IGrantAttributeService.GetGrantAttributesAsync"/>
        [Transaction]
        public async Task<GrantAttributeResult> GetGrantAttributeByIdAsync(decimal Id, int companyId)
        {
            var grantAttribute = await _grantAttributeRepo.GetGrantAttributeByIdAsync(Id, companyId);
            return grantAttribute;
        }

        /// <inheritdoc cref="IGrantAttributeService.GetGrantAttributesAsync"/>
        [Transaction]
        public async Task<IList<GrantAttributeResult>> GetGrantAttributesAsync(int companyId, CancellationToken ct)
        {
            var attributes = await _grantAttributeRepo.GetAllGrantAttributesAsync(companyId, ct);
            return attributes;
        }

        /// <inheritdoc cref="IGrantAttributeService.GetGrantAttributeDataTypeAsync"/>
        [Transaction]
        public async Task<IList<GrantAttributeDataTypeResult>> GetGrantAttributeDataTypeAsync(CancellationToken ct)
        {
            var lstDataType = await _grantAttributeRepo.GetGrantAttributeDataTypeAsync(ct);
            return lstDataType;
        }

        /// <inheritdoc cref="IGrantAttributeService.GetGrantAttributeListValueAsync"/>
        [Transaction]
        public async Task<IList<GrantAttributeListValueResult>> GetGrantAttributeListValueAsync(decimal attributeId, int companyId, CancellationToken ct)
        {
            var listValue = await _grantAttributeRepo.GetGrantAttributeListValueAsync(attributeId, companyId, ct);
            return listValue;
        }

        /// <inheritdoc cref="IGrantAttributeService.UpdateAttributeDisplayOrderAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdateAttributeDisplayOrderAsync(IList<GrantAttributeDisplayOrderToUpdate> newGrantAttributeDisplayOrders, int companyId, int userId, CancellationToken ct)
        {
            var result = await _grantAttributeRepo.UpdateAttributeDisplayOrderAsync(newGrantAttributeDisplayOrders, companyId, userId, ct);
            return result;
        }
    }
}
