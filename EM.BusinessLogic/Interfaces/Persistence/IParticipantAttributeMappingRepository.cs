using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ParticipantAttribute;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    /// <summary>
    /// Expose the contract for working with participant attribute mapping database operation.
    /// </summary>
    public interface IParticipantAttributeMappingRepository
    {
        /// <summary>
        /// Returns all the participant attribute labels of a specified company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        IList<ParticipantAttributeMappingResult> GetAllParticipantAttributesLabels(int companyId,
            int equityHolderId);

        /// <summary>
        /// Updating participant attribute mapping value of a specified company & participant.
        /// </summary>
        /// <param name="equityHolder"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        void UpdateParticipantAttribute(EquityHolder equityHolder, int userId, int companyId);
    }
}
