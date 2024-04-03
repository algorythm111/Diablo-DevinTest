using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using FluentValidation;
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
        private const string LimitReachedMessage = "Only 150 participant attributes can be defined.";
        private const string NameAlreadyExists = "Participant Attribute name already exists.";
        private const int LimitReached = 150;

        private readonly IParticipantAttributeRepository _participantAttributeRepo;

        public ParticipantAttributeService(IParticipantAttributeRepository participantAttributeRepo)
        {
            _participantAttributeRepo = participantAttributeRepo;
        }

        /// <inheritdoc cref="IParticipantAttributeService.CreateParticipantAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> CreateParticipantAttributeAsync(ParticipantAttributeToCreate newParticipantAttribute, int companyId, int userId)
        {
            try
            {
                var allParticipants = await _participantAttributeRepo.GetAllParticipantAttributesAsync(companyId);

                //Validating if participant attribute limit reached.
                if (allParticipants.Count >= LimitReached)
                    throw new ValidationException(LimitReachedMessage);

                //Validating if participant attribute name already exists.
                newParticipantAttribute.Name = newParticipantAttribute.Name.Trim();//Trimming name to maintain uniqueness.
                if (allParticipants.Any(s => s.Name.Equals(newParticipantAttribute.Name, StringComparison.OrdinalIgnoreCase)))
                    throw new ValidationException(NameAlreadyExists);

                var displayOrder = allParticipants.Select(s => s.DisplayOrder).ToList();
                newParticipantAttribute.DisplayOrder = displayOrder.Any() ? displayOrder.Max() + 1 : 1;

                var result = await _participantAttributeRepo.CreateParticipantAttributeAsync(userId, companyId, newParticipantAttribute);

                return result;
            }
            catch (ValidationException ex)
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(new[] { ex.Message });
            }

        }

        [Transaction]
        public async Task<ISaveResult> UpdateParticipantAttributeAsync(ParticipantAttributeToUpdate newParticipantAttribute, int companyId, int userId)
        {
            try
            {
                var allParticipants = await _participantAttributeRepo.GetAllParticipantAttributesAsync(companyId);

                //Validating if participant attribute limit reached.
                if (allParticipants.Count >= LimitReached)
                    throw new ValidationException(LimitReachedMessage);

                //Validating if participant attribute name already exists.
                newParticipantAttribute.Name = newParticipantAttribute.Name.Trim();//Trimming name to maintain uniqueness.
                if (allParticipants.Any(s => s.Id != newParticipantAttribute.Id && s.Name.Equals(newParticipantAttribute.Name, StringComparison.OrdinalIgnoreCase)))
                    throw new ValidationException(NameAlreadyExists);

                var result = await _participantAttributeRepo.UpdateParticipantAttributeAsync(userId, companyId, newParticipantAttribute);

                return result;
            }
            catch (ValidationException ex)
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(new[] { ex.Message });
            }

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
        public async Task<ParticipantAttributeResult> GetParticipantAttributeByIdAsync(int id)
        {
            var attribute= await _participantAttributeRepo.GetParticipantAttributeByIdAsync(id);
            return attribute;
        }

        [Transaction]
        public async Task<ISaveResult> DeleteParticipantAttribute(int id)
        {
            var result = await _participantAttributeRepo.DeleteParticipantAttribute(id);
            return result;
        }

    }
}
