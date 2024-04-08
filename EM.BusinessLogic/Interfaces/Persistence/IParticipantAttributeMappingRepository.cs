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
        Task<IList<ParticipantAttributeMappingResult>> GetParticipantAttributeByParticipantIdAsync(decimal participantAttributeId);
    }
}
