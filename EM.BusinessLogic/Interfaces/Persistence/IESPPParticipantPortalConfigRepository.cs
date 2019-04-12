using EM.BusinessLogic.ESPP;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;


namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPParticipantPortalConfigRepository
    {
        ESPPParticipantPortalConfig GetEsppParticipantPortalConfig(int companyId);
        ISaveResult SaveEsppParticipantPortalConfig(int companyId, int userId, ESPPParticipantPortalConfig participantPortal);

    }
}
