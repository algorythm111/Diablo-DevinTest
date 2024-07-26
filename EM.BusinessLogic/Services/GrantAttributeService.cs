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
            var allGrants = await _grantAttributeRepo.GetAllGrantAttributesAsync(companyId);

            //Validating if grant attribute limit reached.
            if (allGrants.Count >= LimitReached)
                return ResultErrorFactory.GetErrorResult(LimitReachedMessage);

            //Validating if grant attribute name already exists.
            newGrantAttribute.Name = newGrantAttribute.Name.Trim();//Trimming name to maintain uniqueness.
            if (allGrants.Any(s => s.Name.Equals(newGrantAttribute.Name, StringComparison.OrdinalIgnoreCase)))
                return ResultErrorFactory.GetErrorResult(NameAlreadyExists);

            if (!string.IsNullOrWhiteSpace(newGrantAttribute.Description))
                newGrantAttribute.Description = newGrantAttribute.Description.Trim();//Trimming description to maintain uniqueness.
            var displayOrder = allGrants.Select(s => s.DisplayOrder).ToList();
            newGrantAttribute.DisplayOrder = displayOrder.Any() ? displayOrder.Max() + 1 : 1;

            var result = await _grantAttributeRepo.CreateGrantAttributeAsync(userId, companyId, newGrantAttribute);

            return result;
        }

        /// <inheritdoc cref="IGrantAttributeService.UpdateParticipantAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdateParticipantAttributeAsync(GrantAttributeToUpdate grantAttributeToUpdate, int companyId, int userId)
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
        public async Task<IList<GrantAttributeResult>> GetGrantAttributesAsync(int companyId)
        {
            var attributes = await _grantAttributeRepo.GetAllGrantAttributesAsync(companyId);
            return attributes;
        }

        /// <inheritdoc cref="IGrantAttributeService.GetGrantAttributeDataTypeAsync"/>
        [Transaction]
        public async Task<IList<GrantAttributeDataTypeResult>> GetGrantAttributeDataTypeAsync()
        {
            var lstDataType = await _grantAttributeRepo.GetGrantAttributeDataTypeAsync();
            return lstDataType;
        }

        /// <inheritdoc cref="IGrantAttributeService.GetGrantAttributeListValueAsync"/>
        [Transaction]
        public async Task<IList<GrantAttributeListValueResult>> GetGrantAttributeListValueAsync(decimal attributeId, int companyId)
        {
            var listValue = await _grantAttributeRepo.GetGrantAttributeListValueAsync(attributeId, companyId);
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
