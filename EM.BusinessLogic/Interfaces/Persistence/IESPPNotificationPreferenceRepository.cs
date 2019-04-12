using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPNotificationPreferenceRepository
    {
        ESPPNotificationPreference GetESPPNotificationPreferences(int companyId, int userId, int roleId);
        ISaveResult SaveESPPNotificationPreferences(ESPPNotificationPreference esppNotificationPreference, int companyId, int userId, int roleId);
    }
}