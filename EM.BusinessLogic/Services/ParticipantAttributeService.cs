using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    /// <summary>
    /// Defining the contract for working with participant attribute business operation.
    /// </summary>
    public class ParticipantAttributeService : IParticipantAttributeService
    {
        private const string NameAlreadyExists = "Participant Attribute name already exists.";
        private const string ParticipantExistInMapping = "The Participant Attribute cannot be deleted as it contains participant data.";
        private const string InvalidParticipantAttributeDefinition = "Invalid participant attribute definition.";


        private readonly IParticipantAttributeRepository _participantAttributeRepo;
        private readonly IParticipantAttributeMappingRepository _participantAttributeMappingRepo;

        public ParticipantAttributeService(IParticipantAttributeRepository participantAttributeRepo, IParticipantAttributeMappingRepository participantAttributeMappingRepo)
        {
            _participantAttributeRepo = participantAttributeRepo;
            _participantAttributeMappingRepo = participantAttributeMappingRepo;
        }

        /// <inheritdoc cref="IParticipantAttributeService.CreateParticipantAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> CreateParticipantAttributeAsync(ParticipantAttributeToCreate newParticipantAttribute, int companyId, int userId)
        {
            return await _participantAttributeRepo.CreateParticipantAttributeAsync(userId, companyId, newParticipantAttribute);
        }

        [Transaction]
        public async Task<ISaveResult> UpdateParticipantAttributeAsync(ParticipantAttributeToUpdate newParticipantAttribute, int companyId, int userId)
        {
            var result = await _participantAttributeRepo.UpdateParticipantAttributeAsync(userId, companyId, newParticipantAttribute);
            return result;
        }

        [Transaction]
        public async Task<ISaveResult> UpdatePADisplayOrderAsync(IList<ParticipantAttributeDisplayOrderToUpdate> participantAttributeDisplayOrderToUpdate, int companyId, int userId)
        {
            var result = await _participantAttributeRepo.UpdatePADisplayOrderAsync(participantAttributeDisplayOrderToUpdate, companyId, userId);

            return result;

        }

        /// <inheritdoc cref="IParticipantAttributeService.GetParticipantAttributesAsync"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeResult>> GetParticipantAttributesAsync(int companyId)
        {
            var attributes = await _participantAttributeRepo.GetAllParticipantAttributesAsync(companyId);
            return attributes;
        }

        /// <inheritdoc cref="IParticipantAttributeService.GetParticipantAttributeByIdAsync"/>
        [Transaction]
        public async Task<ParticipantAttributeResult> GetParticipantAttributeByIdAsync(decimal id, int companyId)
        {
            var attribute = await _participantAttributeRepo.GetParticipantAttributeByIdAsync(id, companyId);
            return attribute;
        }

        [Transaction]
        public async Task<ISaveResult> DeleteParticipantAttributeAsync(decimal id, int companyId)
        {
            var result = await _participantAttributeRepo.DeleteParticipantAttributeAsync(id, companyId);
            return result;
        }
    }
}
