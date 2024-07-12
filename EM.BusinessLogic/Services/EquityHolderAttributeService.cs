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
    public class EquityHolderAttributeService : IEquityHolderAttributeService
    {
        private const string NameAlreadyExists = "Participant Attribute name already exists.";
        private const string EquityHolderExistInMapping = "The Participant Attribute cannot be deleted as it contains participant data.";
        private const string InvalidEquityHolderAttributeDefinition = "Invalid participant attribute definition.";


        private readonly IEquityHolderAttributeRepository _equityHolderAttributeRepo;
        private readonly IEquityHolderAttributeMappingRepository _equityHolderAttributeMappingRepo;

        public EquityHolderAttributeService(IEquityHolderAttributeRepository equityHolderAttributeRepo, IEquityHolderAttributeMappingRepository equityHolderAttributeMappingRepo)
        {
            _equityHolderAttributeRepo = equityHolderAttributeRepo;
            _equityHolderAttributeMappingRepo = equityHolderAttributeMappingRepo;
        }

        /// <inheritdoc cref="IEquityHolderAttributeService.CreateEquityHolderAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> CreateEquityHolderAttributeAsync(EquityHolderAttributeToCreate newEquityHolderAttribute, int companyId, int userId)
        {
            return await _equityHolderAttributeRepo.CreateEquityHolderAttributeAsync(userId, companyId, newEquityHolderAttribute);
        }

        [Transaction]
        public async Task<ISaveResult> UpdateEquityHolderAttributeAsync(EquityHolderAttributeToUpdate newEquityHolderAttribute, int companyId, int userId)
        {
            var result = await _equityHolderAttributeRepo.UpdateEquityHolderAttributeAsync(userId, companyId, newEquityHolderAttribute);
            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeService.UpdateEquityHolderAttributeDisplayOrderAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdateEquityHolderAttributeDisplayOrderAsync(IList<EquityHolderAttributeDisplayOrderToUpdate> equityHolderAttributeDisplayOrderToUpdate, int companyId, int userId)
        {
            var result = await _equityHolderAttributeRepo.UpdateEquityHolderAttributeDisplayOrderAsync(equityHolderAttributeDisplayOrderToUpdate, companyId, userId);

            return result;

        }

        /// <inheritdoc cref="IEquityHolderAttributeService.GetEquityHolderAttributesAsync"/>
        [Transaction]
        public async Task<IList<EquityHolderAttributeResult>> GetEquityHolderAttributesAsync(int companyId)
        {
            var attributes = await _equityHolderAttributeRepo.GetAllEquityHolderAttributesAsync(companyId);
            return attributes;
        }

        /// <inheritdoc cref="IEquityHolderAttributeService.GetEquityHolderAttributeByIdAsync"/>
        [Transaction]
        public async Task<EquityHolderAttributeResult> GetEquityHolderAttributeByIdAsync(decimal id, int companyId)
        {
            var attribute = await _equityHolderAttributeRepo.GetEquityHolderAttributeByIdAsync(id, companyId);
            return attribute;
        }

        [Transaction]
        public async Task<ISaveResult> DeleteEquityHolderAttributeAsync(decimal id, int companyId)
        {
            var result = await _equityHolderAttributeRepo.DeleteEquityHolderAttributeAsync(id, companyId);
            return result;
        }

        [Transaction]
        public async Task<IList<EquityHolderAttributeNameGetDto>> GetParticipantAttributeNamesAsync(decimal companyId)
        {
            var attributes = await _equityHolderAttributeRepo.GetParticipantAttributeNamesAsync(companyId);
            return attributes;
        }
    }
}
