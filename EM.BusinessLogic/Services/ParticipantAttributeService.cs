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
using System.Linq;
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
            if (participantAttributeCount >= ParticipantAttributeLimitReached)
                throw new ValidationException(ParticipantAttributeLimitReachedMessage);

            var results = await _participantAttributeRepo.GetAllCodeAndDisplayOrderAsync(companyId);
            var displayOrder = results.Select(s => s.DisplayOrder).Max() + 1;
            var allCodes = results.Select(s => s.Code).ToList();

            var code = GenerateParticipantAttributeCode(participantAttributeCount + 1, allCodes);

            participantAttributeToCreate.Code = code;
            participantAttributeToCreate.DisplayOrder = displayOrder;
        }


        /// <summary>
        /// Generate the Participant Attribute Code & return back to client.
        /// </summary>
        /// <param name="paCount"></param>
        ///  <param name="allCodes"></param>
        ///  <returns></returns>
        [Trace]
        private static string GenerateParticipantAttributeCode(int paCount, ICollection<string> allCodes)
        {
            while (true)
            {
                var sb = new StringBuilder(2);
                sb.Append("PA_");
                sb.Append(paCount.ToString("D3"));

                var newCode = sb.ToString();

                // Returning the newCode if it's already not in use.
                if (!allCodes.Contains(newCode))
                    return newCode;

                //In case of PA limit reached & some random PA is being deleted.
                //So, starting the PA Code from PA_001 & after validating returning the un-used PA Code.
                if (paCount == ParticipantAttributeLimitReached)
                    paCount = 0;

                paCount++;
            }
        }
    }
}
