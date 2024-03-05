using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ParticipantAttribute;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Services
{
    /// <summary>
    /// Expose the contract for working with participant attribute business operation.
    /// </summary>
    public interface IEmsParticipantAttributeService
    {

        /// <summary>
        /// Validating & processing business operation for creating a new participant attribute.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="newParticipantAttribute"></param>
        /// <returns></returns>
        Task<ISaveResult> CreateParticipantAttributeAsync(ParticipantAttributeToCreate newParticipantAttribute, int companyId, int userId);
    }
}
