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
        private const string LimitReachedMessage = "Max 150 Participant Attributes definition limit reached.";
        private const string NameAlreadyExists = "Participant Attribute name already exists.";
        private const string ParticipantExistInMapping = "The Participant Attribute cannot be deleted as it contains participant data.";
        private const string InvalidParticipantAttributeDefinition = "Invalid participant attribute definition.";
        private const string ParticipantTrackToUntrack = "The Participant Attribute cannot be updated to untracked as it contains participant tracked data.";
        private const int LimitReached = 150;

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
            var count = _participantAttributeRepo.GetCount(companyId);

            //Validating if participant attribute limit reached.
            if (count >= LimitReached)
                return ResultErrorFactory.GetErrorResult(LimitReachedMessage);

            //Validating if participant attribute name already exists.
            newParticipantAttribute.Name = newParticipantAttribute.Name.Trim();//Trimming name to maintain uniqueness.
            if (_participantAttributeRepo.IsNameTakenByOthers(companyId, newParticipantAttribute.Name, null))
                return ResultErrorFactory.GetErrorResult(NameAlreadyExists);

            var maxDisplayOrder = _participantAttributeRepo.GetMaxDisplayOrder(companyId);
            newParticipantAttribute.DisplayOrder = maxDisplayOrder + 1;

            var result = await _participantAttributeRepo.CreateParticipantAttributeAsync(userId, companyId, newParticipantAttribute);

            return result;
        }

        [Transaction]
        public async Task<ISaveResult> UpdateParticipantAttributeAsync(ParticipantAttributeToUpdate newParticipantAttribute, int companyId, int userId)
        {
            var defaultAsOfDate = false;
            var oldParticipantAttribute = await _participantAttributeRepo.GetParticipantAttributeByIdAsync(newParticipantAttribute.Id, companyId);
            if (oldParticipantAttribute is null)
                return ResultErrorFactory.GetErrorResult(InvalidParticipantAttributeDefinition);

            var paMapping = await _participantAttributeMappingRepo.GetParticipantAttributeMappingByParticipantIdAsync(newParticipantAttribute.Id, companyId);
            switch (oldParticipantAttribute.IsTracked)
            {
                case true when !newParticipantAttribute.IsTracked && paMapping.Any(x => x.AsOfDate.HasValue):
                    return ResultErrorFactory.GetErrorResult(ParticipantTrackToUntrack);
                case false when newParticipantAttribute.IsTracked && !paMapping.Any(x => x.AsOfDate.HasValue):
                    defaultAsOfDate = true;
                    break;
            }

            //Validating if participant attribute name already exists.
            newParticipantAttribute.Name = newParticipantAttribute.Name.Trim();//Trimming name to maintain uniqueness.
            if (_participantAttributeRepo.IsNameTakenByOthers(companyId, newParticipantAttribute.Name, newParticipantAttribute.Id))
                return ResultErrorFactory.GetErrorResult(NameAlreadyExists);

            var result = await _participantAttributeRepo.UpdateParticipantAttributeAsync(userId, companyId, newParticipantAttribute, defaultAsOfDate);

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
            var attribute = await _participantAttributeRepo.GetParticipantAttributeByIdAsync(id,companyId);
            return attribute;
        }

        [Transaction]
        public async Task<ISaveResult> DeleteParticipantAttributeAsync(decimal id,int companyId)
        {
            var paMapping = await _participantAttributeMappingRepo.GetParticipantAttributeMappingByParticipantIdAsync(id, companyId);
            if (paMapping.Any())
                return ResultErrorFactory.GetErrorResult(ParticipantExistInMapping);

            var result = await _participantAttributeRepo.DeleteParticipantAttributeAsync(id, companyId);
            return result;
        }
    }
}
