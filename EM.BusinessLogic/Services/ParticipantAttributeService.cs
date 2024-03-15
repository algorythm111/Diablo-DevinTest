using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using FluentValidation;
using NewRelic.Api.Agent;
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
        private const string NameAlreadyExists = "Participant attribute name already exists.";
        private const string DefaultSource = "USER";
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
                if (allParticipants.Select(s => s.Name).Contains(newParticipantAttribute.Name))
                    throw new ValidationException(NameAlreadyExists);

                var displayOrder = allParticipants.Select(s => s.DisplayOrder).ToList();
                newParticipantAttribute.DisplayOrder = displayOrder.Any() ? displayOrder.Max() + 1 : 1;
                newParticipantAttribute.Source = DefaultSource;

                var result = await newParticipantAttribute.SaveAsync(_participantAttributeRepo, companyId, userId);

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

    }
}
