using AutoMapper;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using EM.DTO.ParticipantAttribute;
using Microsoft.Extensions.Logging;

namespace EM.BusinessLogic.Services
{
    /// <summary>
    /// Defining the contract for working with participant attribute business operation.
    /// </summary>
    public class ParticipantAttributeService : IParticipantAttributeService
    {
        private readonly IParticipantAttributeRepository _participantAttributeRepo;

        public ParticipantAttributeService(IParticipantAttributeRepository participantAttributeRepo)
        {
            _participantAttributeRepo = participantAttributeRepo;
        }

        /// <inheritdoc cref="IParticipantAttributeService.CreateParticipantAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> CreateParticipantAttributeAsync(ParticipantAttributeToCreate newParticipantAttribute, int companyId, int userId)
        {
            var participantAttributeCount = await _participantAttributeRepo.GetParticipantAttributeCountAsync(companyId);
            newParticipantAttribute.DisplayOrder = participantAttributeCount + 1;

            return await newParticipantAttribute.SaveAsync(_participantAttributeRepo, companyId, userId);
        }
        /// <inheritdoc cref="IParticipantAttributeService.GetParticipantAttributesAsync"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeGetDto>> GetParticipantAttributesAsync(int companyId)
        {
            var attributes = await _participantAttributeRepo.GetAllParticipantAttributesAsync(companyId);
            var participantAttributes = Mapper.Map<IList<ParticipantAttributeGetDto>>(attributes);
            return participantAttributes;
        }
    }
}
