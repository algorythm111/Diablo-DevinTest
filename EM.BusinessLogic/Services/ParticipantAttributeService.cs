using AutoMapper;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.ParticipantAttribute;
using FluentValidation;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    /// <summary>
    /// Defining the contract for working with participant attribute business operation.
    /// </summary>
    public class ParticipantAttributeService : IParticipantAttributeService
    {
        private const string ParticipantAttributeLimitReachedMessage = "Only 150 participant attributes can be defined.";
        private const string ParticipantAttributeExists = "Participant attribute is already exists.";
        private const int ParticipantAttributeLimitReached = 150;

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
                await SetCodeAndDisplayOrderAsync(companyId, newParticipantAttribute);

                var result = await newParticipantAttribute.SaveAsync(_participantAttributeRepo, companyId, userId);
                if (result.Successful)
                {
                    result.Messages = new string[] { newParticipantAttribute.Code };
                }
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
        public async Task<IList<ParticipantAttributeGetDto>> GetParticipantAttributesAsync(int companyId)
        {
            var attributes = await _participantAttributeRepo.GetAllParticipantAttributesAsync(companyId);
            var participantAttributes = Mapper.Map<IList<ParticipantAttributeGetDto>>(attributes);
            return participantAttributes;
        }

        [Trace]
        private async Task SetCodeAndDisplayOrderAsync(int companyId, ParticipantAttributeToCreate participantAttributeToCreate)
        {
            //Validating if participant attribute limit reached.
            var participantAttributeCount = await _participantAttributeRepo.GetParticipantAttributeCountAsync(companyId);
            if (participantAttributeCount == ParticipantAttributeLimitReached)
                throw new ValidationException(ParticipantAttributeLimitReachedMessage);

            var nextCounter = participantAttributeCount + 1;
            var code = GenerateParticipantAttributeCode(nextCounter);

            //Validating if already participant attribute is created.
            var participantAttribute = await _participantAttributeRepo.GetParticipantAttributeByCodeAsync(companyId, code);
            if (participantAttribute != null)
                throw new ValidationException(ParticipantAttributeExists);

            participantAttributeToCreate.Code = code;
            participantAttributeToCreate.DisplayOrder = nextCounter;
        }


        /// <summary>
        /// Generate the Participant Attribute Code & return back to client.
        /// </summary>
        /// <param name="paCount"></param>
        /// <returns></returns>
        [Trace]
        private static string GenerateParticipantAttributeCode(int paCount)
        {
            var sb = new StringBuilder(2);
            sb.Append("PA_");
            sb.Append(paCount.ToString("D3"));

            return sb.ToString();
        }
    }
}
