using EM.BusinessLogic.ParticipantAttribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IParticipantAttributeMappingRepository
    {
        IList<ParticipantAttributeMappingResult> GetAllParticipantAttributesLabels(int companyId, int equityHolderId);

        /// <summary>
        /// Get participant attribute Mapping from Participant Attribute Id.
        /// </summary>
        /// <returns></returns>
        Task<IList<ParticipantAttributeMappingResult>> GetParticipantAttributeMappingByParticipantIdAsync(decimal participantAttributeId);
    }
}
