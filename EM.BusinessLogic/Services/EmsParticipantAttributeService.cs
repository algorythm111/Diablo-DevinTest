using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using NewRelic.Api.Agent;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    /// <summary>
    /// Defining the contract for working with participant attribute business operation.
    /// </summary>
    public class EmsParticipantAttributeService : IEmsParticipantAttributeService
    {
        private readonly IEmsParticipantAttributeRepository _participantAttributeRepo;

        public EmsParticipantAttributeService(IEmsParticipantAttributeRepository participantAttributeRepo)
        {
            _participantAttributeRepo = participantAttributeRepo;
        }

        /// <inheritdoc cref="IEmsParticipantAttributeRepository.CreateParticipantAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> CreateParticipantAttributeAsync(ParticipantAttributeToCreate newParticipantAttribute, int companyId, int userId)
        {
            var result = await newParticipantAttribute.SaveAsync(_participantAttributeRepo, companyId, userId);
            return result;
        }
    }
}
