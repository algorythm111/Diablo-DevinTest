using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ParticipantAttribute;
using System.Collections.Generic;
using System.Threading.Tasks;

using CodeAndDisplayOrder = EM.BusinessLogic.ParticipantAttribute.ParticipantAttributeCodeDisplayOrderResult;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    /// <summary>
    /// Expose the contract for working with participant attribute database operation.
    /// </summary>
    public interface IParticipantAttributeRepository
    {

        /// <summary>
        /// Create a new participant attribute.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="newParticipantAttribute"></param>
        /// <returns></returns>
        Task<ISaveResult> CreateParticipantAttributeAsync(int userId, int companyId, ParticipantAttributeToCreate newParticipantAttribute);

        /// <summary>
        /// Fetch & return the participant attribute count of specified company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<int> GetParticipantAttributeCountAsync(int companyId);

        /// <summary>
        /// Fetch & return the participant attribute of specified company & code.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        Task<ParticipantAttributeResult> GetParticipantAttributeByCodeAsync(int companyId, string code);

        /// <summary>
        /// Fetch & return all the participant attribute's Codes & DisplayOrder of specified company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<CodeAndDisplayOrder>> GetAllCodeAndDisplayOrderAsync(int companyId);
        /// <summary>
        /// Returns all the participant attributes of a specified company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<ParticipantAttributeResult>> GetAllParticipantAttributesAsync(int companyId);
    }
}
